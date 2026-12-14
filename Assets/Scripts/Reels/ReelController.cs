using System.Collections;
using Jackpot.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Jackpot.Reels
{
    public sealed class ReelController : MonoBehaviour
    {
        [SerializeField] private Image[] cells;
        [SerializeField] private Image winningFrame;
        [SerializeField] private float symbolPitch = 84f;
        private Sprite[] sprites;
        public bool IsSpinning { get; private set; }
        public SymbolId CurrentSymbol { get; private set; }
        public float CenterOffset => cells[2].rectTransform.anchoredPosition.y;
        public void Configure(Image[] images, Image frame) { cells = images; winningFrame = frame; }
        public void Initialize(Sprite[] symbolSprites, SymbolId initial)
        { sprites = symbolSprites; Show(initial); Highlight(false); }
        public void Show(SymbolId symbol)
        {
            CurrentSymbol = symbol;
            for (int i=0;i<cells.Length;i++)
            {
                cells[i].sprite = sprites[((int)symbol+i-2+8)%4];
                cells[i].rectTransform.anchoredPosition = new Vector2(0,(i-2)*symbolPitch);
                cells[i].color = i == 2 ? Color.white : new Color(1,1,1,0.45f);
            }
        }
        public IEnumerator SpinTo(SymbolId target, float duration, int reelIndex)
        {
            IsSpinning = true; Highlight(false);
            int steps = 24+reelIndex*4;
            var strip = new int[steps+5];
            for (int i=0;i<strip.Length;i++) strip[i] = ((int)CurrentSymbol+i-2+8)%4;
            // Presentation only. Final cells are pinned to the already-resolved outcome.
            for (int i=0;i<5;i++) strip[steps+i] = ((int)target+i-2+8)%4;
            float elapsed = 0;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed/duration);
                float eased = t*t*t*(t*(t*6-15)+10); // Quintic smoothstep: zero velocity at both ends.
                float travel = steps*eased;
                int whole = Mathf.Min(Mathf.FloorToInt(travel),steps);
                float fraction = travel-whole;
                for (int i=0;i<cells.Length;i++)
                {
                    cells[i].sprite = sprites[strip[whole+i]];
                    cells[i].rectTransform.anchoredPosition = new Vector2(0,(i-2-fraction)*symbolPitch);
                    cells[i].color = Color.white;
                }
                yield return null;
            }
            Show(target); // Exact coordinates avoid accumulated floating-point drift.
            IsSpinning = false;
        }
        public void Highlight(bool enabled) { if (winningFrame) winningFrame.enabled = enabled; }
    }
}
