using System;

namespace Steppe
{
    public static class DamageSystem
    {
        public static int Calculate(int damage, int strength, float reduction) =>
            Math.Max(0, (int)Math.Round(damage * strength / 8f * (1 - reduction), MidpointRounding.AwayFromZero));
    }
}
