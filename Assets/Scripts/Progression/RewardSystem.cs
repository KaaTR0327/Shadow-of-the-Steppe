using System;

namespace Steppe
{
    [Flags]
    public enum Achievement
    {
        None=0, FirstVictory=1, ThreeHits=2, PerfectGuard=4, Survivor=8,
        BossSlayer=16, EternalSky=32, SixWarriors=64
    }

    public struct MatchReward
    {
        public int Gold, Experience;
        public bool FirstClear, Recruited;
        public Achievement Earned;
    }

    public static class RewardSystem
    {
        public static MatchReward Complete(PlayerProgress p,GameState run,BattleManager match)
        {
            if (run.Rewarded || run.Training || match.Training || match.Round.State!=Phase.Result)
                return default;

            run.MarkRewarded();
            if (run.Local) { p.localMatches++; return default; }
            bool won=match.Round.Winner>0;
            if (won) p.wins++; else p.losses++;
            p.damage+=match.TotalDamage;
            p.perfectBlocks+=match.Parries;
            p.bestCombo=Math.Max(p.bestCombo,match.MaxCombo);
            if (won && run.Mode==Mode.Survival) p.bestWave=Math.Max(p.bestWave,run.Wave+1);
            bool boss=won && run.Right==6 && run.Level==Difficulty.Boss;
            if (boss) p.bossWins++;

            var reward=new MatchReward();
            if (won && run.Mode==Mode.Story && run.Chapter==p.chapters && p.chapters<StoryManager.Count)
            {
                reward.FirstClear=true;
                int recruit=StoryManager.Chapters[p.chapters].Recruit;
                if (recruit>=0 && !p.Unlocked(recruit))
                {
                    reward.Recruited=true;
                    p.characters|=1<<recruit;
                }
                p.chapters++;
            }
            reward.Gold=won ? 30+(boss ? 30 : 0)+(reward.FirstClear ? 40 : 0) : 0;
            reward.Experience=won ? 50+(reward.FirstClear ? 50 : 0) : 10;
            p.coins+=reward.Gold;
            p.experience+=reward.Experience;
            p.level+=p.experience/PlayerProgress.ExperiencePerLevel;
            p.experience%=PlayerProgress.ExperiencePerLevel;
            reward.Earned=UpdateAchievements(p);
            return reward;
        }

        public static Achievement UpdateAchievements(PlayerProgress p)
        {
            var before=p.achievements;
            if (p.wins>0) p.achievements|=Achievement.FirstVictory;
            if (p.bestCombo>=3) p.achievements|=Achievement.ThreeHits;
            if (p.perfectBlocks>0) p.achievements|=Achievement.PerfectGuard;
            if (p.bestWave>=3) p.achievements|=Achievement.Survivor;
            if (p.bossWins>0) p.achievements|=Achievement.BossSlayer;
            if (p.chapters==StoryManager.Count) p.achievements|=Achievement.EternalSky;
            if (p.characters==63) p.achievements|=Achievement.SixWarriors;
            return p.achievements & ~before;
        }
    }
}
