using System.Collections;
using System.Reflection;
using Jackpot.Core;
using Jackpot.Gameplay;
using Jackpot.Reels;
using Jackpot.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Jackpot.Tests
{
    public class SlotSceneTests
    {
        private sealed class FixedRandom : IRandomSource
        {
            private readonly int symbol;
            public FixedRandom(int symbol) { this.symbol=symbol; }
            public int Next(int maximum) => symbol;
        }
        private SlotMachineManager manager;
        private SlotView view;
        [UnitySetUp] public IEnumerator LoadGame()
        {
            yield return SceneManager.LoadSceneAsync("MainGame"); yield return null;
            manager=Object.FindAnyObjectByType<SlotMachineManager>();
            view=Object.FindAnyObjectByType<SlotView>();
            Assert.NotNull(manager); Assert.NotNull(view);
        }
        [UnityTest] public IEnumerator SceneStartsAndResetCanBeCancelled()
        {
            Assert.AreEqual(1000,manager.Session.Wallet.Balance);
            Assert.AreEqual(10,manager.SelectedBet); Assert.IsFalse(view.lowerBetButton.interactable);
            view.resetButton.onClick.Invoke(); Assert.IsTrue(view.resetDialog.activeSelf);
            manager.RequestSpin(); Assert.IsFalse(manager.IsBusy);
            view.cancelResetButton.onClick.Invoke(); Assert.IsFalse(view.resetDialog.activeSelf);
            yield return null;
        }
        [UnityTest] public IEnumerator AllSymbolsLandExactlyAndPayWithLockedControls()
        {
            for(int symbol=0;symbol<4;symbol++)
            {
                manager.ResetSession();
                // A deterministic domain session exercises real scene animation and UI for every payout.
                typeof(SlotMachineManager).GetField("session",BindingFlags.Instance|BindingFlags.NonPublic)
                    .SetValue(manager,new SlotSession(1000,new FixedRandom(symbol),new PayoutTable()));
                manager.RequestSpin();
                Assert.IsTrue(manager.IsBusy);Assert.IsFalse(view.spinButton.interactable);
                manager.RequestSpin(); manager.ChangeBet(1); manager.ResetSession();
                Assert.AreEqual(990,manager.Session.Wallet.Balance); Assert.AreEqual(10,manager.SelectedBet);
                Assert.IsFalse(view.resetButton.interactable);
                Vector3 basePosition=view.lever.position;
                yield return new WaitForSecondsRealtime(.3f);
                Assert.Less(Vector3.Distance(basePosition,view.lever.position),.001f,"Lever base must remain fixed.");
                Assert.AreEqual(Vector3.one,view.lever.localScale,"Lever must rotate, not stretch.");
                Assert.Greater(Quaternion.Angle(Quaternion.identity,view.lever.localRotation),1f);
                float deadline=Time.realtimeSinceStartup+8;
                while(manager.IsBusy && Time.realtimeSinceStartup<deadline) yield return null;
                Assert.IsFalse(manager.IsBusy,"Spin failed to settle in 8 seconds.");
                Assert.AreEqual(990+10*new PayoutTable().Multiplier((SymbolId)symbol),manager.Session.Wallet.Balance);
                foreach(var reel in Object.FindObjectsByType<ReelController>())
                { Assert.AreEqual((SymbolId)symbol,reel.CurrentSymbol);Assert.AreEqual(0,reel.CenterOffset,.001f); }
                Assert.Less(Quaternion.Angle(Quaternion.identity,view.lever.localRotation),.001f);
                Assert.AreEqual(1,manager.Session.Spins);Assert.AreEqual(1,manager.Session.Wins);
                Assert.IsTrue(view.spinButton.interactable);
                if (symbol == (int)SymbolId.Cherry)
                {
                    Assert.AreEqual("FREE SPIN", view.spinLabel.text);
                    Assert.IsFalse(view.higherBetButton.interactable);
                    manager.ChangeBet(1);
                    Assert.AreEqual(10, manager.SelectedBet);
                    manager.RequestSpin();
                    Assert.AreEqual(1030, manager.Session.Wallet.Balance);
                    yield return new WaitUntil(() => !manager.IsBusy);
                    Assert.AreEqual(2, manager.Session.FreeSpins);
                    Assert.AreEqual(1070, manager.Session.Wallet.Balance);
                    manager.ResetSession();
                    Assert.AreEqual(0, manager.Session.FreeSpins);
                }
            }
            LogAssert.NoUnexpectedReceived();
        }
#if UNITY_EDITOR
        [UnityTest] public IEnumerator EditorPreviewStartsAPlayableCherryRound()
        {
            manager.PreviewCherryBonus();
            yield return new WaitUntil(() => !manager.IsBusy);
            Assert.AreEqual(3, manager.Session.FreeSpins);
            Assert.AreEqual(1030, manager.Session.Wallet.Balance);
            Assert.AreEqual("FREE SPIN", view.spinLabel.text);
            foreach (int expected in new[] {1030,1080,1120})
            {
                manager.RequestSpin();
                yield return new WaitUntil(() => !manager.IsBusy);
                Assert.AreEqual(expected, manager.Session.Wallet.Balance);
            }
            Assert.AreEqual(0, manager.Session.FreeSpins);
            Assert.AreEqual("SPIN", view.spinLabel.text);
        }

        [UnityTest] public IEnumerator DemoScenariosUseTheNormalSettlementPath()
        {
            var cases = new[] {SlotMachineManager.Demo.Jackpot, SlotMachineManager.Demo.Bells,
                SlotMachineManager.Demo.Bars, SlotMachineManager.Demo.Mixed, SlotMachineManager.Demo.LastBet};
            int[] balances = {1110,1040,1050,990,0};
            for (int i=0; i<cases.Length; i++)
            {
                manager.RunDemo(cases[i]);
                yield return new WaitUntil(() => !manager.IsBusy);
                Assert.AreEqual(balances[i], manager.Session.Wallet.Balance);
            }
            Assert.IsFalse(view.spinButton.interactable);
            manager.RunDemo(SlotMachineManager.Demo.LowCredits);
            Assert.IsFalse(view.spinButton.interactable);
            manager.ChangeBet(-3);
            Assert.IsTrue(view.spinButton.interactable);
            manager.ResetSession();
            Assert.AreEqual(1000, manager.Session.Wallet.Balance);
        }
#endif
        [UnityTest] public IEnumerator BetBoundsMuteAndResetRemainConsistent()
        {
            for(int i=0;i<10;i++) manager.ChangeBet(1);
            Assert.AreEqual(100,manager.SelectedBet); Assert.IsFalse(view.higherBetButton.interactable);
            view.soundButton.onClick.Invoke();Assert.AreEqual("SOUND OFF",view.soundLabel.text);Assert.IsTrue(Object.FindAnyObjectByType<AudioSource>().mute);
            view.soundButton.onClick.Invoke();Assert.AreEqual("SOUND ON",view.soundLabel.text);Assert.IsFalse(Object.FindAnyObjectByType<AudioSource>().mute);
            view.resetButton.onClick.Invoke();view.confirmResetButton.onClick.Invoke();
            Assert.AreEqual(10,manager.SelectedBet);Assert.AreEqual(1000,manager.Session.Wallet.Balance);
            Assert.IsFalse(view.resetDialog.activeSelf); yield return null;
        }
    }
}
