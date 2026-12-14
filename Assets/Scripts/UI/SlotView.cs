using Jackpot.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Jackpot.UI
{
    public sealed class SlotView : MonoBehaviour
    {
        public Text balanceText, betText, lastWinText, messageText, detailText, statsText, spinLabel, soundLabel;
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
            spinButton.interactable=!busy && session.Wallet.Balance>=bet;
            lowerBetButton.interactable=!busy && canLower;
            higherBetButton.interactable=!busy && canRaise;
            resetButton.interactable=!busy;
            spinLabel.text=busy ? "SPINNING..." : "SPIN";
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
