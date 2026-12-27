namespace Steppe
{
    public enum Phase { Countdown, Fighting, Finish, Result }

    public sealed class RoundManager
    {
        public int Seconds => (Remaining + 59) / 60;
        public int Remaining = 3600, Wait = 150;
        public int LeftWins, RightWins, Winner;
        // The score already includes the round being shown on the finish screen.
        public int Number => LeftWins + RightWins + (Winner==0 ? 1 : 0);
        public Phase State = Phase.Countdown;

        public bool Advance()
        {
            if (State == Phase.Fighting || State == Phase.Result || --Wait > 0) return false;
            if (State == Phase.Countdown) State = Phase.Fighting;
            else if (LeftWins >= 2 || RightWins >= 2) State = Phase.Result;
            else
            {
                State = Phase.Countdown;
                Wait = 150;
                Remaining = 3600;
                Winner = 0;
                return true;
            }
            return false;
        }

        public void Check(HealthSystem a, HealthSystem b)
        {
            if (State != Phase.Fighting) return;
            if (--Remaining > 0 && a.Current > 0 && b.Current > 0) return;
            // Use fractions so an untouched heavy fighter does not win a draw by default.
            Winner = (a.Current*b.Max).CompareTo(b.Current*a.Max);
            if (Winner > 0) LeftWins++;
            if (Winner < 0) RightWins++;
            State = Phase.Finish;
            Wait = 130;
        }
    }
}
