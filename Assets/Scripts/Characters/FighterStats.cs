using System;

namespace Steppe
{
    [Serializable]
    public sealed class FighterStats
    {
        public string id, mongolian;
        public int health, speed, attack;
        public float reach = 1f;

        public FighterStats(string id, string name, int hp, int speed, int attack, float reach = 1)
        {
            this.id = id;
            mongolian = name;
            health = hp;
            this.speed = speed;
            this.attack = attack;
            this.reach = reach;
        }

        public bool Valid => !string.IsNullOrWhiteSpace(id) && !string.IsNullOrWhiteSpace(mongolian)
            && health > 0 && speed > 0 && attack > 0 && reach > 0;

        public static FighterStats[] Defaults() => new[] {
            new FighterStats("Temur","Төмөр",100,7,8),
            new FighterStats("Boroo","Бороо",90,10,7,.91f),
            new FighterStats("Khangai","Хангай",140,4,10,.94f),
            new FighterStats("Suld","Сүлд",110,6,8,1.26f),
            new FighterStats("Gal","Гал",100,8,9),
            new FighterStats("Tsas","Цас",95,8,7,.92f),
            new FighterStats("KharSuld","Хар Сүлд",145,7,10,1.1f)
        };
    }
}
