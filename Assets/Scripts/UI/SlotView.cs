using Jackpot.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Jackpot.UI
{
    public sealed class SlotView : MonoBehaviour
    {
        public Text balanceText, betText, lastWinText, messageText, detailText, statsText, spinLabel, soundLabel;
        public Text bonusTitle, bonusDetail;
        public Image[] bonusLights;
        public Text[] payoutTexts;
        public Button spinButton, lowerBetButton, higherBetButton, soundButton, resetButton, confirmResetButton, cancelResetButton;
        public GameObject resetDialog;
        public CanvasGroup celebration;
        public Text celebrationText;
        public RectTransform lever;
        public void Render(SlotSession session,int bet,bool busy,bool canLower,bool canRaise)
        {
            balanceText.text=session.Wallet.Balance.ToString("N0");
            betText.text=bet.ToString();
            statsText.text=$"{session.Spins:00} SPINS    /    {session.Wins:00} WINS";
            bool bonus = session.FreeSpins > 0;
            bonusTitle.text = bonus ? $"FREE SPINS   {session.FreeSpins} / 3" : "CHERRY BONUS";
            bonusDetail.text = bonus ? $"Bet locked at {session.BonusBet} credits" : "3 cherries on a paid spin earn 3 free spins.";
            for (int i = 0; i < bonusLights.Length; i++)
                bonusLights[i].color = i < session.FreeSpins ? new Color(1f,.84f,.36f) : new Color(1f,1f,1f,.24f);
            spinButton.interactable = !busy && (bonus || session.Wallet.Balance >= bet);
            lowerBetButton.interactable=!busy && !bonus && canLower;
            higherBetButton.interactable=!busy && !bonus && canRaise;
            resetButton.interactable=!busy;
            spinLabel.text=busy ? "SPINNING..." : bonus ? "FREE SPIN" : "SPIN";
        }
        public void Message(string title,string detail,bool win=false)
        {
            messageText.text=title; detailText.text=detail;
            messageText.color=win ? new Color(1f,0.81f,0.39f) : new Color(0.91f,0.9f,1f);
        }
        public void SetPayoutTable(PayoutTable table)
        {
            for(int i=0;i<4;i++) payoutTexts[i].text=$"{table.Multiplier((SymbolId)i)}x";
        }
    }
}
