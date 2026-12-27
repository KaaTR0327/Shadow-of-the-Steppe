using System;

namespace Steppe
{
    public sealed class HealthSystem
    {
        public int Max { get; }
        public int Current { get; private set; }
        public float Fraction => (float)Current / Max;
        public HealthSystem(int hp) => Max = Current = Math.Max(1, hp);
        public int Lose(int damage)
        {
            int actual = Math.Min(Current, Math.Max(0, damage));
            Current -= actual;
            return actual;
        }
        public void Heal(int hp) => Current = Math.Min(Max, Current + Math.Max(0, hp));
    }
}
