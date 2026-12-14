using System;

namespace Jackpot.Core
{
    public sealed class PayoutTable
    {
        public const int SymbolCount = 4;
        private readonly int[] multipliers;
        public PayoutTable(int seven = 25, int cherry = 6, int bell = 10, int bar = 15)
        {
            multipliers = new[] { seven, cherry, bell, bar };
            foreach (int value in multipliers)
                if (value <= 0) throw new ArgumentOutOfRangeException(nameof(seven), "Payouts must be positive.");
        }
        public int Multiplier(SymbolId symbol)
        {
            if ((int)symbol < 0 || (int)symbol >= SymbolCount) throw new ArgumentOutOfRangeException(nameof(symbol));
            return multipliers[(int)symbol];
        }
        public SpinResult Evaluate(SymbolId left, SymbolId center, SymbolId right, int bet)
        {
            if (bet <= 0) throw new ArgumentOutOfRangeException(nameof(bet));
            Multiplier(left); Multiplier(center); Multiplier(right);
            int payout = left == center && center == right ? checked(bet * Multiplier(left)) : 0;
            return new SpinResult(left, center, right, bet, payout);
        }
    }
}
