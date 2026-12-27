using System;

namespace Steppe
{
    [Serializable]
    public sealed class PlayerProgress
    {
        public const int Version=1, ExperiencePerLevel=100;
        public int version, level, experience, coins, chapters;
        public int characters, skins, weapon, armor;
        public int wins, losses, localMatches, damage, bestCombo, perfectBlocks, bestWave, bossWins;
        public Achievement achievements;
        public GameSettings settings;

        public static PlayerProgress Create(int[] defaultKeys) => new PlayerProgress {
            version=Version, level=1, characters=3,
            settings=new GameSettings { bindings=(int[])defaultKeys.Clone() }
        };

        public bool Unlocked(int fighter) => fighter>=0 && fighter<6 && (characters & (1<<fighter))!=0;
        public bool CanChoose(Mode mode,int fighter) => fighter>=0 && fighter<6 &&
            (mode==Mode.Local || mode==Mode.Training || Unlocked(fighter));

        public bool Valid => version==Version && level>0 && experience>=0 && experience<ExperiencePerLevel
            && coins>=0 && chapters>=0 && chapters<=StoryManager.Count
            && characters>=3 && characters<64 && (characters & 3)==3
            && ShopManager.ValidLoadout(this) && settings!=null && settings.Valid
            && wins>=0 && losses>=0 && localMatches>=0 && damage>=0 && bestCombo>=0
            && perfectBlocks>=0 && bestWave>=0 && bossWins>=0;
    }
}
