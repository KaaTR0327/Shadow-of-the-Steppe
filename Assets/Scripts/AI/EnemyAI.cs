using System;

namespace Steppe
{
    public enum Difficulty { Easy, Normal, Hard, Boss }
    public enum AIState { Idle, Approach, Retreat, Attack, Block, Dodge, Jump, CounterAttack, SpecialAttack, UltimateAttack, Stunned, Dead }

    public sealed class EnemyAI
    {
        readonly Random random;
        readonly Difficulty level;
        int think, chain;
        public AIState State { get; private set; }
        public int Stage { get; private set; }
        public EnemyAI(Difficulty level=Difficulty.Normal,int seed=0)
        {
            this.level=level;
            random=seed==0 ? new Random() : new Random(seed);
        }

        public Command Decide(FighterController self,FighterController target,CombatRules rules=null)
        {
            if (self.Health.Current==0 || self.Stun>0)
            {
                State=self.Health.Current==0 ? AIState.Dead : AIState.Stunned;
                think=0;
                return default;
            }
            Stage=level!=Difficulty.Boss ? 0 : self.Health.Fraction>.6f ? 1 : self.Health.Fraction>.28f ? 2 : 3;
            float gap=Math.Abs(target.X-self.X);
            bool skilled=level>=Difficulty.Hard;
            if (State==AIState.Approach && gap<145) think=0;
            if (--think>0)
                return new Command { Axis=State==AIState.Approach ? self.Facing : State==AIState.Retreat ? -self.Facing : 0,
                    Guard=State==AIState.Block };
            if (self.Action!=Move.None && (!self.Connected || level==Difficulty.Easy)) return default;
            think=level==Difficulty.Easy ? random.Next(28,45) : level==Difficulty.Normal ? random.Next(13,23) :
                Math.Max(4,random.Next(8,15)-Stage*2);
            float reach=(rules?.light.reach ?? 163)*self.Stats.reach+24;
            int roll=random.Next(100);
            bool threat=target.Action!=Move.None && target.Frame<target.Strike.start+target.Strike.active
                && gap<target.Strike.reach+80;
            Command result=default;
            if (skilled && self.Counter>0 && gap<reach)
            { State=AIState.CounterAttack; result.Attack=Move.Heavy; }
            else if (threat && roll<(skilled ? 54 : level==Difficulty.Normal ? 27 : 7))
            { State=AIState.Block; result.Guard=true; }
            else if (skilled && threat && roll<66 && self.Energy.Current>=(rules?.dashCost ?? 10))
            { State=AIState.Dodge; result.Axis=-self.Facing; result.Dash=true; }
            else if (level!=Difficulty.Easy && self.UltimateReady && gap<335 && roll<75)
            { State=AIState.UltimateAttack; result.Attack=Move.Ultimate; }
            else if (level!=Difficulty.Easy && self.Energy.Current>=(rules?.specialCost ?? 30)
                && gap<246 && roll<16+Stage*7)
            { State=AIState.SpecialAttack; result.Attack=Move.Special; }
            else if (gap>reach)
            {
                result.Axis=self.Facing;
                if (skilled && gap<320 && roll>91) { State=AIState.Jump; result.Jump=true; }
                else State=AIState.Approach;
            }
            else if (roll>92 && level!=Difficulty.Easy)
            { State=AIState.Retreat; result.Axis=-self.Facing; }
            else if (roll<7) State=AIState.Idle;
            else
            {
                State=AIState.Attack;
                chain=self.Combo.Hits%3;
                result.Attack=level==Difficulty.Easy ? (roll<68 ? Move.Light : Move.Heavy) :
                    chain==2 || (skilled && chain==0 && roll>60) ? Move.Heavy : Move.Light;
            }
            return result;
        }
    }
}
