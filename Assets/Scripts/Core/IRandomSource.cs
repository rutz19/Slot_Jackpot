namespace Jackpot.Core
{
    /// <summary>Injectable entropy source: production randomness, deterministic tests.</summary>
    public interface IRandomSource { int Next(int exclusiveMaximum); }
}
