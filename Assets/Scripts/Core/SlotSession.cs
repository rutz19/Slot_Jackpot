using System;

namespace Jackpot.Core
{
    /// <summary>Transaction boundary: reserve a bet once, then settle that result once.</summary>
    public sealed class SlotSession
    {
        private readonly IRandomSource random;
        private readonly PayoutTable payouts;
        private SpinResult pending;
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
            if (IsSpinning || Wallet.Balance < bet) return false;
            // Resolve all outcomes before charging: an invalid entropy source cannot lose credits.
            var candidate = payouts.Evaluate((SymbolId)random.Next(4), (SymbolId)random.Next(4),
                (SymbolId)random.Next(4), bet);
            if (!Wallet.TrySpend(bet)) return false;
            pending = candidate;
            result = candidate;
            return true;
        }
        public SpinResult SettleSpin()
        {
            if (pending == null) throw new InvalidOperationException("No spin is pending.");
            SpinResult result = pending;
            Wallet.Credit(result.Payout);
            pending = null;
            Spins++;
            if (result.IsWin) Wins++;
            TotalPayout = checked(TotalPayout + result.Payout);
            return result;
        }
    }
}
