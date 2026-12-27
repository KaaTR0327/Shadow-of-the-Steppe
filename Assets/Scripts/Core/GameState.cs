namespace Steppe
{
    public enum Mode { Duel, Local, Training, Survival, Story, Boss }

    public sealed class GameState
    {
        public Mode Mode;
        public int Left, Right=1, Arena, Wave, Chapter;
        public Difficulty Level=Difficulty.Normal;
        public int HealthCarry;
        int firstOpponent, firstArena;
        Difficulty firstLevel;
        public bool ShowEnding;
        public bool Rewarded { get; private set; }
        public void BeginMatch() => Rewarded=false;
        public void MarkRewarded() => Rewarded=true;
        public bool Local => Mode==Mode.Local;
        public bool Training => Mode==Mode.Training;
        public string Stage => Training ? "Training" : "Battle";
        public void NextWave(int hp)
        {
            if (Wave==0) { firstOpponent=Right; firstArena=Arena; firstLevel=Level; }
            Wave++;
            Right=(Right+1)%6;
            Arena=(Arena+1)%5;
            HealthCarry=System.Math.Max(1,hp)+12;
            if (Wave>=3 && Level<Difficulty.Hard) Level=Difficulty.Hard;
        }
        public void RestartSurvival()
        {
            if (Wave>0) { Right=firstOpponent; Arena=firstArena; Level=firstLevel; }
            Wave=HealthCarry=0;
        }
    }
}
