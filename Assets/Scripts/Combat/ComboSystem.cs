namespace Steppe
{
    public enum Technique { None, TripleSlash, SwordFinisher, PowerCombo, AirAttack, LowKick, DashStrike, SpecialCombo, Counter, SteppeStorm }

    public sealed class ComboSystem
    {
        Move first, last;
        int window;
        public int Hits { get; private set; }
        public int Total { get; private set; }
        public Technique Name { get; private set; }

        public void Tick()
        {
            if (window > 0 && --window == 0) Clear();
        }
        public void Clear()
        {
            Hits = Total = window = 0;
            Name = Technique.None;
            first = last = Move.None;
        }

        public Technique Detect(Move move, bool air, bool dash, bool counter)
        {
            if (counter) return Technique.Counter;
            if (move == Move.Kick) return Technique.LowKick;
            if (move == Move.Light && air) return Technique.AirAttack;
            if (move == Move.Light && dash) return Technique.DashStrike;
            if (move == Move.Light && last == Move.Special) return Technique.SpecialCombo;
            if (first==Move.Light && last==Move.Heavy && move==Move.Special) return Technique.SteppeStorm;
            if (last == Move.Light && first == Move.Light)
            {
                if (move == Move.Light) return Technique.TripleSlash;
                if (move == Move.Heavy) return Technique.SwordFinisher;
            }
            if (first == Move.Heavy && last == Move.Light && move == Move.Heavy) return Technique.PowerCombo;
            return Technique.None;
        }
        public void Land(Move move,int amount,Technique name)
        {
            first = last;
            last = move;
            window = 62;
            Total += amount;
            Hits++;
            Name = name;
        }
    }
}
