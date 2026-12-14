using System;

namespace Jackpot.Core
{
    /// <summary>Transaction boundary: reserve a bet once, then settle that result once.</summary>
    public sealed class SlotSession
    {
        private readonly IRandomSource random;
        private readonly PayoutTable payouts;
        private SpinResult pending;
        private bool pendingIsFree;
        public const int CherryAward = 3;
        public int FreeSpins { get; private set; }
        public int BonusBet { get; private set; }
        public bool AwardedBonus { get; private set; }
        public CreditWallet Wallet { get; }
        public bool IsSpinning => pending != null;
        public int Spins { get; private set; }
        public int Wins { get; private set; }
        public int TotalPayout { get; private set; }
        public SlotSession(int credits, IRandomSource random, PayoutTable payouts)
        {
            Wallet = new CreditWallet(credits);
            this.random = random ?? throw new ArgumentNullException(nameof(random));
            this.payouts = payouts ?? throw new ArgumentNullException(nameof(payouts));
        }
        public bool TryBeginSpin(int bet, out SpinResult result)
        {
            result = null;
            if (bet <= 0) throw new ArgumentOutOfRangeException(nameof(bet));
            bool free = FreeSpins > 0;
            if (IsSpinning || (free ? bet != BonusBet : Wallet.Balance < bet)) return false;
            // Resolve all outcomes before charging: an invalid entropy source cannot lose credits.
            var left = (SymbolId)random.Next(PayoutTable.SymbolCount);
            var center = (SymbolId)random.Next(PayoutTable.SymbolCount);
            var right = (SymbolId)random.Next(PayoutTable.SymbolCount);
            // One of 15 equally likely tickets selects a triple of the first symbol.
            // The other 14 keep the independent draw. Hit rate = 1/15 + 14/15 * 1/16.
            if (random.Next(15) == 14) center = right = left;
            var candidate = payouts.Evaluate(left, center, right, bet);
            // Consume a turn only after the outcome has been validated.
            if (free) FreeSpins--;
            else if (!Wallet.TrySpend(bet)) return false;
            pendingIsFree = free;
            AwardedBonus = false;
            pending = candidate;
            result = candidate;
            return true;
        }
        public SpinResult SettleSpin()
        {
            if (pending == null) throw new InvalidOperationException("No spin is pending.");
            SpinResult result = pending;
            Wallet.Credit(result.Payout);
            // A cherry win on a free turn pays normally without extending the round.
            AwardedBonus = !pendingIsFree && result.IsWin && result.Left == SymbolId.Cherry;
            if (AwardedBonus)
            {
                BonusBet = result.Bet;
                FreeSpins = CherryAward;
            }
            else if (FreeSpins == 0) BonusBet = 0;
            pending = null;
            Spins++;
            if (result.IsWin) Wins++;
            TotalPayout = checked(TotalPayout + result.Payout);
            return result;
        }
    }
}
