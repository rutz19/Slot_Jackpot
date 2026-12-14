using System.Collections;
using Jackpot.Audio;
using Jackpot.Core;
using Jackpot.Reels;
using Jackpot.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Jackpot.Gameplay
{
    /// <summary>Coordinates input, the domain session and presentation; never calculates odds.</summary>
    public sealed class SlotMachineManager : MonoBehaviour
    {
        [SerializeField] private SlotConfiguration configuration;
        [SerializeField] private ReelController[] reels;
        [SerializeField] private SlotView view;
        [SerializeField] private SlotAudio audioPlayer;
        private SlotSession session;
        private int betIndex;
        private bool busy;
        private Coroutine celebrationRoutine;
        public SlotSession Session => session;
        public bool IsBusy => busy;
        public int SelectedBet => configuration.bets[betIndex];
        public void Configure(SlotConfiguration config, ReelController[] reelViews, SlotView slotView, SlotAudio audio)
        { configuration=config; reels=reelViews; view=slotView; audioPlayer=audio; }
        private void Start()
        {
            Application.targetFrameRate=60;
            configuration.Validate();
            view.spinButton.onClick.AddListener(RequestSpin);
            view.lowerBetButton.onClick.AddListener(() => ChangeBet(-1));
            view.higherBetButton.onClick.AddListener(() => ChangeBet(1));
            view.soundButton.onClick.AddListener(ToggleSound);
            view.resetButton.onClick.AddListener(() => { audioPlayer.Click(); OpenReset(true); });
            view.cancelResetButton.onClick.AddListener(() => { audioPlayer.Click(); OpenReset(false); });
            view.confirmResetButton.onClick.AddListener(() => { audioPlayer.Click(); ResetSession(); });
            view.SetPayoutTable(configuration.CreatePayoutTable());
            ResetSession();
        }
#if UNITY_EDITOR
        public enum Demo { Jackpot, CherryRound, Bells, Bars, Mixed, LowCredits, LastBet }

        // Feed three symbol IDs and a keep-line ticket for each scripted turn.
        private sealed class PreviewRandom : IRandomSource
        {
            private readonly int[] draws;
            private int cursor;
            private readonly SystemRandomSource normal = new SystemRandomSource();
            public PreviewRandom(params int[] draws) { this.draws = draws; }
            public int Next(int maximum) => cursor < draws.Length ? draws[cursor++] : normal.Next(maximum);
        }

        public void PreviewCherryBonus() => RunDemo(Demo.CherryRound);

        public void RunDemo(Demo demo)
        {
            if (!Application.isPlaying || busy || session == null) return;
            ResetSession();
            int credits = configuration.startingCredits;
            PreviewRandom random;
            switch (demo)
            {
                case Demo.Jackpot: random = new PreviewRandom(0,0,0,0); break;
                case Demo.CherryRound:
                    random = new PreviewRandom(1,1,1,0, 0,1,2,0, 2,2,2,0, 1,1,1,0);
                    break;
                case Demo.Bells: random = new PreviewRandom(2,2,2,0); break;
                case Demo.Bars: random = new PreviewRandom(3,3,3,0); break;
                case Demo.LowCredits:
                    credits = configuration.bets[0];
                    betIndex = configuration.bets.Length - 1;
                    random = new PreviewRandom();
                    break;
                case Demo.LastBet:
                    credits = configuration.bets[0];
                    random = new PreviewRandom(0,1,2,0);
                    break;
                default: random = new PreviewRandom(1,1,2,0); break;
            }
            session = new SlotSession(credits, random, configuration.CreatePayoutTable());
            if (demo == Demo.LowCredits)
            {
                ShowBalanceHelp();
                Render();
                return;
            }
            RequestSpin();
        }
#endif
        private void Update()
        {
            // UI keyboard navigation remains native. Clear selection after shortcuts to avoid double submit.
            if (Input.GetKeyDown(KeyCode.Space) && !view.resetDialog.activeSelf)
            { EventSystem.current?.SetSelectedGameObject(null); RequestSpin(); }
            if (Input.GetKeyDown(KeyCode.Escape)) OpenReset(false);
        }
        public void RequestSpin()
        {
            if (busy || view.resetDialog.activeSelf) return;
            if (!session.TryBeginSpin(SelectedBet,out SpinResult result))
            { ShowBalanceHelp(); return; }
            busy=true;
            ClearCelebration();
            view.lastWinText.text="0";
            if (session.BonusBet > 0) view.Message("FREE SPIN", "No credits deducted.");
            else view.Message("GOOD LUCK", "Watch the center line.");
            Render(); audioPlayer.Spin();
            StartCoroutine(AnimateSpin(result));
        }
        private IEnumerator AnimateSpin(SpinResult result)
        {
            for (int i=0;i<reels.Length;i++) StartCoroutine(AnimateReel(i,result.At(i)));
            yield return null; // Allow every nested reel coroutine to enter its spinning state.
            float leverTime=0;
            while (AnyReelSpinning())
            {
                leverTime+=Time.unscaledDeltaTime;
                view.lever.localRotation=Quaternion.Euler(0,0,22f*Mathf.Sin(Mathf.Clamp01(leverTime/0.8f)*Mathf.PI));
                yield return null;
            }
            view.lever.localRotation=Quaternion.identity;
            session.SettleSpin(); busy=false;
            view.lastWinText.text=result.Payout.ToString("N0");
            if(result.IsWin)
            {
                foreach(var reel in reels) reel.Highlight(true);
                if (session.AwardedBonus)
                    view.Message("CHERRY BONUS!", $"+{result.Payout:N0} credits and 3 free spins at {result.Bet} credits", true);
                else view.Message(result.IsJackpot ? "JACKPOT!" : "THREE OF A KIND",$"+{result.Payout:N0} credits  /  {result.Payout/result.Bet}x your bet",true);
                audioPlayer.Win(result.IsJackpot);
                celebrationRoutine=StartCoroutine(Celebrate(result));
            }
            else if (session.FreeSpins > 0) view.Message("NO MATCH", "Press FREE SPIN to continue the bonus.");
            else if(session.Wallet.Balance<SelectedBet) ShowBalanceHelp();
            else view.Message("NO MATCH THIS TIME", "Three matching center symbols pay. Every spin is independent.");
            Render();
        }
        private IEnumerator AnimateReel(int index,SymbolId target)
        {
            yield return reels[index].SpinTo(target,configuration.spinDuration+index*configuration.reelStopInterval,index);
            audioPlayer.StopReel();
        }
        private bool AnyReelSpinning()
        {
            foreach(var reel in reels) if(reel.IsSpinning) return true;
            return false;
        }
        private IEnumerator Celebrate(SpinResult result)
        {
            view.celebrationText.text=session.AwardedBonus ? "3 FREE SPINS!" : result.IsJackpot ? $"JACKPOT   +{result.Payout:N0}" : $"YOU WIN   +{result.Payout:N0}";
            float elapsed=0;
            while(elapsed<2.4f)
            {
                elapsed+=Time.unscaledDeltaTime;
                view.celebration.alpha=Mathf.Min(elapsed*5,(2.4f-elapsed)*2);
                view.celebration.transform.localScale=Vector3.one*(1+0.025f*Mathf.Sin(elapsed*10));
                yield return null;
            }
            view.celebration.alpha=0; celebrationRoutine=null;
        }
        public void ChangeBet(int delta)
        {
            if(busy || view.resetDialog.activeSelf) return;
            if (session.FreeSpins > 0) return;
            betIndex=Mathf.Clamp(betIndex+delta,0,configuration.bets.Length-1);
            audioPlayer.Click();
            if(session.Wallet.Balance<SelectedBet) ShowBalanceHelp();
            else view.Message("READY TO SPIN", "Match all three symbols on the center line.");
            Render();
        }
        private void ShowBalanceHelp()
        {
            bool canAffordMinimum=session.Wallet.Balance>=configuration.bets[0];
            view.Message("NOT ENOUGH CREDITS",canAffordMinimum ? "Choose a lower bet to keep playing." : "Select NEW SESSION to refill your practice credits.");
        }
        private void ToggleSound() { audioPlayer.ToggleMute(); view.soundLabel.text=audioPlayer.Muted ? "SOUND OFF" : "SOUND ON"; audioPlayer.Click(); }
        private void OpenReset(bool open)
        {
            if(busy && open) return;
            view.resetDialog.SetActive(open);
            EventSystem.current?.SetSelectedGameObject(open ? view.cancelResetButton.gameObject : null);
        }
        public void ResetSession()
        {
            if(busy) return;
            session=new SlotSession(configuration.startingCredits,new SystemRandomSource(),configuration.CreatePayoutTable());
            betIndex=0; ClearCelebration();
            for(int i=0;i<reels.Length;i++) reels[i].Initialize(configuration.symbols,(SymbolId)(i+1));
            view.lastWinText.text="0"; OpenReset(false);
            view.Message("READY TO SPIN", "Match all three symbols on the center line."); Render();
        }
        private void ClearCelebration()
        {
            if(celebrationRoutine!=null) StopCoroutine(celebrationRoutine);
            celebrationRoutine=null; view.celebration.alpha=0;
            foreach(var reel in reels) reel.Highlight(false);
        }
        private void Render()
        {
            view.Render(session,SelectedBet,busy,betIndex>0,betIndex<configuration.bets.Length-1);
            WebAccessibility.Announce($"{view.messageText.text}. Credits: {session.Wallet.Balance:N0}. Bet: {SelectedBet}. Last win: {view.lastWinText.text}. {view.detailText.text} Free spins remaining: {session.FreeSpins}.");
        }
    }
}
