using System;
using Jackpot.Core;
using NUnit.Framework;

namespace Jackpot.Tests
{
    public class SlotRulesTests
    {
        private sealed class FixedRandom : IRandomSource
        {
            private readonly int[] values;
            private int index;
            public FixedRandom(params int[] values) { this.values = values; }
            public int Next(int maximum) => values[index++ % values.Length];
        }
        [Test] public void All64CombinationsHaveExactlyFourWins()
        {
            var table = new PayoutTable(); int wins = 0, total = 0;
            for (int a = 0; a < 4; a++) for (int b = 0; b < 4; b++) for (int c = 0; c < 4; c++)
            {
                var result = table.Evaluate((SymbolId)a, (SymbolId)b, (SymbolId)c, 10);
                Assert.AreEqual(a == b && b == c, result.IsWin);
                if (result.IsWin) wins++;
                total += result.Payout;
            }
            Assert.AreEqual(4, wins);
            Assert.AreEqual(270, total);
        }
        [TestCase(SymbolId.Seven,12)] [TestCase(SymbolId.Cherry,4)]
        [TestCase(SymbolId.Bell,5)] [TestCase(SymbolId.Bar,6)]
        public void EveryPayoutUsesTheBet(SymbolId symbol, int multiplier)
        {
            Assert.AreEqual(50 * multiplier, new PayoutTable().Evaluate(symbol,symbol,symbol,50).Payout);
        }
        [Test] public void BetIsChargedOnceAndPayoutSettledOnce()
        {
            var session = new SlotSession(100, new FixedRandom(0), new PayoutTable());
            Assert.IsTrue(session.TryBeginSpin(10, out var result));
            Assert.AreEqual(90, session.Wallet.Balance);
            Assert.IsFalse(session.TryBeginSpin(10, out _));
            Assert.AreEqual(90, session.Wallet.Balance);
            Assert.IsTrue(result.IsJackpot);
            session.SettleSpin();
            Assert.AreEqual(210, session.Wallet.Balance);
            Assert.AreEqual(1, session.Wins);
            Assert.Throws<InvalidOperationException>(() => session.SettleSpin());
            Assert.AreEqual(210, session.Wallet.Balance);
        }
        [Test] public void CherryRoundLocksStakeAndEndsAfterThreeFreeWins()
        {
            var game = new SlotSession(25, new FixedRandom(1), new PayoutTable());
            Assert.IsTrue(game.TryBeginSpin(25, out _));
            game.SettleSpin();
            Assert.IsTrue(game.AwardedBonus);
            for (int remaining = 3; remaining > 0; remaining--)
            {
                Assert.AreEqual(remaining, game.FreeSpins);
                Assert.IsFalse(game.TryBeginSpin(100, out _));
                int balance = game.Wallet.Balance;
                Assert.IsTrue(game.TryBeginSpin(25, out _));
                Assert.IsFalse(game.TryBeginSpin(25, out _));
                Assert.AreEqual(balance, game.Wallet.Balance);
                game.SettleSpin();
                Assert.IsFalse(game.AwardedBonus);
                Assert.AreEqual(balance + 100, game.Wallet.Balance);
            }
            Assert.AreEqual(0, game.FreeSpins);
            Assert.IsTrue(game.TryBeginSpin(10, out _));
            Assert.AreEqual(390, game.Wallet.Balance);
        }

        [Test] public void ACherryPairNeverTriggersFreeSpins()
        {
            var game = new SlotSession(10, new FixedRandom(1,1,2), new PayoutTable());
            game.TryBeginSpin(10, out _);
            game.SettleSpin();
            Assert.AreEqual(0, game.FreeSpins);
            Assert.IsFalse(game.TryBeginSpin(10, out _));
        }

        [Test] public void InsufficientFundsDoNotStartOrDeduct()
        {
            var session = new SlotSession(9, new FixedRandom(1), new PayoutTable());
            Assert.IsFalse(session.TryBeginSpin(10, out _));
            Assert.AreEqual(9, session.Wallet.Balance);
            Assert.IsFalse(session.IsSpinning);
        }
        [Test] public void ExactBalanceCanSpinAndLossCanReachZero()
        {
            var session = new SlotSession(10, new FixedRandom(0,1,2), new PayoutTable());
            Assert.IsTrue(session.TryBeginSpin(10, out _)); session.SettleSpin();
            Assert.AreEqual(0, session.Wallet.Balance);
            Assert.AreEqual(1, session.Spins); Assert.AreEqual(0, session.Wins);
        }
        [Test] public void InvalidValuesAreRejected()
        {
            var wallet = new CreditWallet(10);
            Assert.Throws<ArgumentOutOfRangeException>(() => wallet.TrySpend(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => wallet.Credit(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new PayoutTable().Evaluate((SymbolId)4,0,0,10));
            Assert.Throws<ArgumentOutOfRangeException>(() => new SlotSession(10,new FixedRandom(0),new PayoutTable()).TryBeginSpin(-1,out _));
            Assert.AreEqual(10,wallet.Balance);
        }
        [Test] public void All960TicketsYieldThirtyWinsPerSymbol()
        {
            var wins = new int[4];
            int gross = 0;
            for (int a=0; a<4; a++)
            for (int b=0; b<4; b++)
            for (int c=0; c<4; c++)
            for (int ticket=0; ticket<15; ticket++)
            {
                var game = new SlotSession(1, new FixedRandom(a,b,c,ticket), new PayoutTable());
                Assert.IsTrue(game.TryBeginSpin(1, out var outcome));
                game.SettleSpin();
                Assert.AreEqual(outcome.IsWin && a==1, game.AwardedBonus);
                if (outcome.IsWin) wins[(int)outcome.Left]++;
                gross += outcome.Payout;
            }
            CollectionAssert.AreEqual(new[] {30,30,30,30}, wins);
            Assert.AreEqual(810, gross);
        }

        [Test] public void SeededGeneratorIsRepeatableAndInRange()
        {
            var a = new SystemRandomSource(1701); var b = new SystemRandomSource(1701);
            for (int i=0;i<10000;i++) { int value = a.Next(4); Assert.That(value,Is.InRange(0,3)); Assert.AreEqual(value,b.Next(4)); }
        }
        [Test] public void DeterministicMillionDrawSampleHasReasonableUniformDistribution()
        {
            var random = new SystemRandomSource(314159); var counts = new int[4];
            for (int i=0;i<1000000;i++) counts[random.Next(4)]++;
            foreach (int count in counts) Assert.That(count,Is.InRange(247000,253000));
        }
    }
}
