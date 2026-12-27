using System;

namespace Steppe
{
    public sealed class FighterController
    {
        public readonly FighterStats Stats;
        public readonly HealthSystem Health;
        public readonly EnergySystem Energy;
        public const int UltimateThreshold=10;
        public int UltimateHits { get; private set; }
        public bool UltimateReady => UltimateHits==UltimateThreshold;
        public int ComboStep { get; private set; }
        public readonly int Facing;
        public float X, Y, Vy, Push;
        public float PreviousX { get; private set; }
        public float PreviousY { get; private set; }
        public int Stun, Frame, Walking;
        public bool Guarding, Low, Connected;
        public Move Action;
        public AttackData Strike;
        public bool Active => Action != Move.None && Frame >= Strike.start && Frame < Strike.start + Strike.active;
        public Box Hurtbox => new Box(X-36,X+36,Y,Y+(Low ? 112 : 196));
        public Box Hitbox => new Box(X,X+Facing*Strike.reach,Y+Strike.bottom,Y+Strike.top);

        public FighterController(FighterStats stats, int side, CombatRules rules, int carriedHits=0)
        {
            Stats = stats;
            Facing = side;
            PreviousX = X = 640-265*side;
            Health = new HealthSystem(stats.health);
            Energy = new EnergySystem(rules.maxEnergy);
            Energy.Gain(30);
            UltimateHits=Math.Max(0,Math.Min(UltimateThreshold,carriedHits));
        }

        internal void ChargeUltimate()
        {
            if (!UltimateReady) UltimateHits++;
        }

        bool CanStart(Move move,CombatRules rules) =>
            move==Move.Ultimate ? UltimateReady : Energy.Current>=rules.Cost(move);

        public readonly ComboSystem Combo = new ComboSystem();
        readonly InputBuffer buffer = new InputBuffer();
        public int GuardAge, Counter, Invincible, Dash, Slow, Frozen, SwingId;
        int parryLock, dashAxis, dashWindow, dashLock;
        public int DashDirection=>dashAxis;
        public bool Perfect, Air, DashAttack, Riposte;
        public bool Casting => Action == Move.Special || Action == Move.Ultimate;

        internal void RememberPosition()
        {
            PreviousX=X;
            PreviousY=Y;
        }

        public void Step(Command input, CombatRules rules)
        {
            RememberPosition();
            Combo.Tick();
            Energy.Gain(rules.regeneration/60);
            // A buffered follow-up must survive the longer heavy / special startup.
            int cancelFrame=Strike.start+Strike.active+3;
            buffer.Push(input.Attack,Action==Move.None || Action==Move.Ultimate ? 0 : cancelFrame-Frame);
            if (Counter>0) Counter--;
            if (Stun>0) Stun--;
            if (Invincible>0) Invincible--;
            if (Slow>0) Slow--;
            if (Frozen>0) Frozen--;
            if (parryLock>0) parryLock--;
            if (dashLock>0) dashLock--;
            if (dashWindow>0) dashWindow--;
            if (Action!=Move.None && ++Frame >= Strike.Duration) Action=Move.None;
            // Cancel the last recovery frames only after a confirmed hit.
            if (Action!=Move.None && Connected && buffer.Next!=Move.None && CanStart(buffer.Next,rules) &&
                Frame>=cancelFrame && Action!=Move.Ultimate) Action=Move.None;

            X += Push;
            Push *= .81f;
            Walking = 0;
            bool free = Stun==0 && Action==Move.None && Dash==0;
            Guarding = free && input.Guard && Y==0;
            GuardAge = Guarding ? GuardAge+1 : 0;
            if (GuardAge==1)
            {
                Perfect = parryLock==0;
                parryLock = 24;
            }
            Perfect &= Guarding && GuardAge<=rules.perfectFrames;
            Low = Y==0 && (Action==Move.Kick || (free && input.Crouch));
            if (free && !Guarding && Frozen==0 && input.Dash && dashLock==0 && Y==0 && Energy.Spend(rules.dashCost))
            {
                Dash = 9;
                Invincible = 6;
                dashLock = 28;
                dashWindow = 21;
                dashAxis = input.Axis==0 ? Facing : input.Axis;
            }
            if (Dash>0)
            {
                X += dashAxis*15;
                Dash--;
            }
            else if (free && !Guarding)
            {
                if (!Low && Frozen==0)
                {
                    Walking = input.Axis;
                    X += Walking * (2.6f+Stats.speed*.46f) * (Slow>0 ? .46f : 1);
                    if (input.Jump && Y==0) Vy = 11.6f;
                }
                Move next = buffer.Next;
                if (next!=Move.None)
                {
                    buffer.Pop();
                    if (CanStart(next,rules) && Energy.Spend(rules.Cost(next)))
                    {
                        if (next==Move.Ultimate) UltimateHits=0;
                        ComboStep=Combo.Hits%3;
                        Action = Low && next==Move.Heavy ? Move.Kick : next;
                        if (Action==Move.Kick) Low=Y==0;
                        Strike = rules.Get(Action);
                        if (Action!=Move.Kick) Strike.reach *= Stats.reach;
                        DashAttack = dashWindow>0;
                        Air = Y>0 || Vy>0;
                        Riposte = Counter>0;
                        Counter = dashWindow = Frame = 0;
                        Connected = false;
                        SwingId++;
                        if (Air) Strike.bottom = -64;
                        if (Low && Action==Move.Light) { Strike.top=98; Strike.bottom=28; }
                        if (Riposte) Strike.start = 3;
                        if (DashAttack) Strike.reach += 25;
                        if (Casting) AbilitySystem.Start(this);
                    }
                }
            }
            Vy -= .44f;
            Y = Math.Max(0,Y+Vy);
            if (Y==0) Vy=0;
        }
    }
}
