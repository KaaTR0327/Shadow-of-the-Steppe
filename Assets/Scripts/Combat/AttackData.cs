using System;

namespace Steppe
{
    public enum Move { None, Light, Heavy, Kick, Special, Ultimate }

    [Serializable]
    public struct AttackData
    {
        public int damage, start, active, recovery;
        public float reach, bottom, top;
        public int Duration => start + active + recovery;
        public AttackData(int damage, int start, int active, int recovery, float reach, float bottom, float top)
        {
            this.damage = damage;
            this.start = start;
            this.active = active;
            this.recovery = recovery;
            this.reach = reach;
            this.bottom = bottom;
            this.top = top;
        }
    }

    [Serializable]
    public sealed class CombatRules
    {
        public float damageReduction = .8f, maxEnergy = 100, regeneration = 6;
        public int perfectFrames = 6;
        public float specialCost = 30, dashCost = 10;
        public AttackData special = new AttackData(25,12,9,23,278,12,212);
        public AttackData ultimate = new AttackData(40,20,12,31,392,0,260);
        public AttackData light = new AttackData(8,5,5,11,163,79,156);
        public AttackData heavy = new AttackData(15,13,6,18,184,42,186);
        public AttackData kick = new AttackData(12,7,6,14,137,8,60);

        public float Cost(Move move) => move == Move.Special ? specialCost : 0;
        public AttackData Get(Move move)
        {
            switch (move)
            {
                case Move.Heavy: return heavy;
                case Move.Special: return special;
                case Move.Ultimate: return ultimate;
                case Move.Kick: return kick;
                default: return light;
            }
        }
    }
}
