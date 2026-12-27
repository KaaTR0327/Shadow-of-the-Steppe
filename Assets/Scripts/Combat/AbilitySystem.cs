namespace Steppe
{
    public static class AbilitySystem
    {
        public static readonly string[] Skills={"Eternal Sky","Storm Slash","Earthquake","Sky Strike","Fire Tornado","Frozen Wind","Eclipse"};
        public static readonly string[] Ultimates={"Heaven's Gate","Monsoon","Rift","Starfall","Solar Crown","White Silence","Nightfall"};
        public static readonly string[] SkillsMn={"Мөнх тэнгэр","Шуурган зүсэлт","Газар хөдлөлт","Тэнгэрийн жад","Галт хуй","Хөлдүү салхи","Хиртэлт"};
        public static readonly string[] UltimatesMn={"Тэнгэрийн үүд","Аадар","Ангал","Оддын бороо","Нарны титэм","Цагаан нам гүм","Хар шөнө"};

        public static void Start(FighterController f)
        {
            bool ultimate=f.Action==Move.Ultimate;
            switch(f.Stats.id)
            {
                case "Temur": f.Invincible=ultimate ? 19 : 10; break;
                case "Boroo": f.Strike.start/=2; break;
                case "Khangai": f.Strike.reach+=55; f.Strike.top=ultimate ? 190 : 90; break;
                case "Suld": f.Strike.reach+=ultimate ? 180 : 82; break;
                case "Gal": f.Strike.active+=ultimate ? 15 : 8; break;
                case "Tsas": f.Strike.top+=80; break;
                case "KharSuld": f.Strike.start=System.Math.Max(1,f.Strike.start-(f.Health.Fraction<.3f ? 7 : 3)); break;
            }
        }

        public static void Impact(FighterController a,FighterController b,Move move)
        {
            if (move==Move.Ultimate)
            {
                // Finishers have their own payoff. Each strike still resolves only once.
                switch(a.Stats.id)
                {
                    case "Temur": a.Invincible=64; b.Vy=9; break;
                    case "Boroo": a.Energy.Gain(a.Energy.Max); a.Strike.recovery=6; break;
                    case "Khangai": b.Stun=68; b.Push=0; break;
                    case "Suld": b.Push=-a.Facing*29; b.Vy=8; break;
                    case "Gal": b.Vy=13; b.Push=0; a.Strike.recovery=9; break;
                    case "Tsas": b.Frozen=99; b.Push=0; b.Vy=0; break;
                    case "KharSuld": b.Energy.Spend(b.Energy.Current); break;
                }
                return;
            }
            switch(a.Stats.id)
            {
                case "Temur": b.Vy=5; break;
                case "Boroo": a.Energy.Gain(10); break;
                case "Khangai": b.Stun=35; break;
                case "Suld": b.Push=a.Facing*21; break;
                case "Gal": b.Vy=7; b.Push=0; break;
                case "Tsas": b.Slow=150; break;
                case "KharSuld": b.Energy.Spend(System.Math.Min(b.Energy.Current,15)); break;
            }
        }
    }
}
