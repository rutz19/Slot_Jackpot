using System;

namespace Jackpot.Core
{
    public sealed class SpinResult
    {
        public SymbolId Left { get; }
        public SymbolId Center { get; }
        public SymbolId Right { get; }
        public int Bet { get; }
        public int Payout { get; }
        public bool IsWin => Payout > 0;
        public bool IsJackpot => IsWin && Left == SymbolId.Seven;
        public SpinResult(SymbolId left, SymbolId center, SymbolId right, int bet, int payout)
        { Left = left; Center = center; Right = right; Bet = bet; Payout = payout; }
        public SymbolId At(int index)
        {
            switch (index) { case 0: return Left; case 1: return Center; case 2: return Right;
                default: throw new ArgumentOutOfRangeException(nameof(index)); }
        }
    }
}
