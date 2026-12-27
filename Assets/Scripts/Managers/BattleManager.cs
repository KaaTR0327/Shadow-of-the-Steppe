using System;

namespace Steppe
{
    public sealed class BattleManager
    {
        public readonly RoundManager Round = new RoundManager();
        public readonly CombatRules Rules;
        public FighterController A, B;
        public BattleManager(FighterStats left, FighterStats right, CombatRules rules)
        {
            Rules = rules;
            Reset(left,right);
        }

        void Reset(FighterStats a, FighterStats b)
        {
            A = new FighterController(a,1,Rules,A?.UltimateHits ?? 0);
            B = new FighterController(b,-1,Rules,B?.UltimateHits ?? 0);
        }

        public bool Training;
        public void StartTraining()
        {
            Training=true;
            A.Energy.Gain(Rules.maxEnergy);
        }
        public int TotalDamage, MaxCombo, Parries;
        public int Stop { get; private set; }
        public event Action<FighterController,int,bool,bool,bool> Impact;
        public void Tick(Command left, Command right)
        {
            if (Stop>0)
            {
                // Both ends of the render interval must stay on the impact point.
                A.RememberPosition();
                B.RememberPosition();
                Stop--;
                return;
            }
            if (Round.State != Phase.Fighting)
            {
                if (Round.Advance()) Reset(A.Stats, B.Stats);
                return;
            }
            A.Step(left,Rules);
            B.Step(right,Rules);
            float overlap = Math.Max(0, 86 - (B.X - A.X));
            A.X = Math.Max(65, Math.Min(1129, A.X-overlap/2));
            B.X = Math.Min(1215, Math.Max(A.X+86, B.X+overlap/2));

            // Snapshot both contacts before applying stun to allow a simultaneous KO.
            bool hitA = Touches(A,B), hitB = Touches(B,A);
            Move attackA=A.Action, attackB=B.Action;
            if (hitA) Hit(A,B,attackA);
            if (hitB) Hit(B,A,attackB);
            if (Training)
            {
                A.Energy.Gain(Rules.maxEnergy);
                if (B.Health.Current==0 || A.Combo.Hits==0) B.Health.Heal(B.Health.Max);
                A.Health.Heal(A.Health.Max);
            }
            else Round.Check(A.Health,B.Health);
        }

        static bool Touches(FighterController a, FighterController b) =>
            b.Invincible==0 && a.Active && !a.Connected && a.Hitbox.Touches(b.Hurtbox);

        void Hit(FighterController a, FighterController b, Move move)
        {
            a.Connected = true;
            bool guard=b.Guarding, perfect=b.Perfect;
            var tech=a.Combo.Detect(move,a.Air,a.DashAttack,a.Riposte);
            bool critical = !guard && (tech==Technique.Counter || tech==Technique.PowerCombo ||
                tech==Technique.TripleSlash || tech==Technique.SwordFinisher || tech==Technique.SteppeStorm);
            int damage=DamageSystem.Calculate(a.Strike.damage,a.Stats.attack,
                perfect ? 1 : guard ? Rules.damageReduction : critical ? -.25f : 0);
            damage=b.Health.Lose(damage);
            if (perfect)
            {
                b.Counter=23;
                b.Energy.Gain(12);
                a.Stun=18;
                a.Action=Move.None;
                a.Push=-a.Facing*5;
            }
            else if (guard) b.Push=a.Facing*2;
            else
            {
                a.Combo.Land(move,damage,tech);
                if (damage>0 && move!=Move.Ultimate) a.ChargeUltimate();
                b.Combo.Clear();
                b.Stun=move==Move.Light ? 13 : 19;
                b.Action=Move.None;
                b.Dash=0;
                b.Push=a.Facing*(critical ? 15 : move==Move.Light ? 3 : 6);
                if (move==Move.Special || move==Move.Ultimate) AbilitySystem.Impact(a,b,move);
                a.Energy.Gain(5);
                b.Energy.Gain(4);
            }
            if (a==A) { TotalDamage+=damage; MaxCombo=Math.Max(MaxCombo,a.Combo.Hits); }
            if (b==A && perfect) Parries++;
            Stop=Math.Max(Stop,move==Move.Ultimate ? 9 : critical || perfect ? 6 : 3);
            Impact?.Invoke(b,damage,guard,perfect,critical);
        }
    }
}
