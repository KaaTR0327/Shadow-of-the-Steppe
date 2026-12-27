using System;

namespace Steppe
{
    public sealed class EnergySystem
    {
        public float Max { get; }
        public float Current { get; private set; }
        public EnergySystem(float max) => Max = Math.Max(1, max);
        public void Gain(float value) => Current = Math.Min(Max, Current + Math.Max(0, value));
        public bool Spend(float cost)
        {
            if (cost < 0 || Current < cost) return false;
            Current -= cost;
            return true;
        }
    }
}
