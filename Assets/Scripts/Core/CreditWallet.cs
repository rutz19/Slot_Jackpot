using System;

namespace Jackpot.Core
{
    /// <summary>Owns credit arithmetic; a failed spend never changes the balance.</summary>
    public sealed class CreditWallet
    {
        public int Balance { get; private set; }
        public CreditWallet(int startingCredits)
        {
            if (startingCredits < 0) throw new ArgumentOutOfRangeException(nameof(startingCredits));
            Balance = startingCredits;
        }
        public bool TrySpend(int amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (amount > Balance) return false;
            Balance -= amount;
            return true;
        }
        public void Credit(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            Balance = checked(Balance + amount);
        }
    }
}
