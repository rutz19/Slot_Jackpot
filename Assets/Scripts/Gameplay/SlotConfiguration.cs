using Jackpot.Core;
using UnityEngine;

namespace Jackpot.Gameplay
{
    [CreateAssetMenu(menuName = "Jackpot/Slot Configuration")]
    public sealed class SlotConfiguration : ScriptableObject
    {
        [Min(1)] public int startingCredits = 1000;
        public int[] bets = { 10, 25, 50, 100 };
        [Tooltip("Order: Seven, Cherry, Bell, Bar. Equal outcome probability for every symbol.")]
        public Sprite[] symbols = new Sprite[4];
        [Min(1)] public int sevenMultiplier = 25;
        [Min(1)] public int cherryMultiplier = 6;
        [Min(1)] public int bellMultiplier = 10;
        [Min(1)] public int barMultiplier = 15;
        [Min(0.5f)] public float spinDuration = 2.1f;
        [Min(0.05f)] public float reelStopInterval = 0.35f;
        public PayoutTable CreatePayoutTable() => new PayoutTable(sevenMultiplier,cherryMultiplier,bellMultiplier,barMultiplier);
        public void Validate()
        {
            if (startingCredits < 1 || bets == null || bets.Length == 0 || symbols == null || symbols.Length != 4)
                throw new System.InvalidOperationException("Invalid slot configuration.");
            for (int i=0;i<bets.Length;i++)
                if (bets[i]<=0 || (i>0 && bets[i]<=bets[i-1]))
                    throw new System.InvalidOperationException("Bets must be positive and strictly increasing.");
            foreach (var sprite in symbols) if (!sprite) throw new System.InvalidOperationException("Missing symbol sprite.");
            if (spinDuration < 0.5f || reelStopInterval < 0.05f)
                throw new System.InvalidOperationException("Invalid reel timing.");
            CreatePayoutTable();
        }
    }
}
