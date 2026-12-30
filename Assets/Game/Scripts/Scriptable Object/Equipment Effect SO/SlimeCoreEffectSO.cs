using UnityEngine;

[CreateAssetMenu(menuName = "Equipment Effects/Slime Core")]
public class SlimeCoreEffectSO : EquipmentEffectSO
{
    [Min(0)] public float baseHpPercentPerSecond = 0.1f;

    // Fractional healing belongs to the wearer, never to a shared asset.
    public sealed class Regeneration
    {
        private float elapsed;
        private double remainder;

        public int Tick(float deltaTime, int baseHp, int maxHp, int currentHp, float percentPerSecond)
        {
            if (percentPerSecond <= 0 || currentHp <= 0 || currentHp >= maxHp)
            {
                elapsed = 0;
                remainder = 0;
                return 0;
            }

            elapsed += deltaTime;
            int seconds = Mathf.FloorToInt(elapsed);
            if (seconds == 0) return 0;
            elapsed -= seconds;
            remainder += baseHp * (double)percentPerSecond * seconds / 100.0;
            int amount = Mathf.Min((int)remainder, maxHp - currentHp);
            remainder -= amount;
            return amount;
        }
    }
}
