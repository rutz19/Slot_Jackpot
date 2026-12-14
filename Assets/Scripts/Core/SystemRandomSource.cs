using System;

namespace Jackpot.Core
{
    /// <summary>One PRNG per session. Never reseed per spin or use animation as entropy.</summary>
    public sealed class SystemRandomSource : IRandomSource
    {
        private readonly Random random;
        public SystemRandomSource() { random = new Random(); }
        public SystemRandomSource(int seed) { random = new Random(seed); }
        public int Next(int exclusiveMaximum) => random.Next(exclusiveMaximum);
    }
}
