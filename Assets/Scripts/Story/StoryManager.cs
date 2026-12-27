namespace Steppe
{
    public sealed class Chapter
    {
        public readonly int Rival, Recruit, Arena;
        public readonly Difficulty Level;
        readonly string[] mn, en;

        // Each page contains the chapter title, the introduction, two lines of dialogue and the aftermath.
        public Chapter(int rival,int recruit,int arena,Difficulty level,string[] mongolian,string[] english)
        {
            Rival=rival; Recruit=recruit; Arena=arena; Level=level;
            mn=mongolian; en=english;
        }
        public string Line(bool mongolian,int index) => (mongolian ? mn : en)[index];
    }

    public static class StoryManager
    {
        public static readonly Chapter[] Chapters={
            new Chapter(1,2,0,Difficulty.Easy,new[]{
                "Унасан дайчин",
                "Үүр цайхад ганцхан Төмөр сүүдэргүй сэрэв. Хуучин анд Бороо нь түүний илдийг газарт хатгаад замыг нь хаалаа.",
                "Сүүдэр чинь урд шөнө хар тугийн дор мордсон. Чи өөрөө мөн бол миний хоёр ирийг тогтоо.",
                "Зүүн гарынхаа шархыг мартсан уу, анд минь? Би чамайг тэр л гараас чинь татаж босгосон.",
                "Бороо илдээ буулгав. Алхчин Хангай тэдний дууг сонсоод говь руу хөтлөх мөрийг заалаа."
            },new[]{
                "The Fallen Warrior",
                "At dawn, Temur alone woke without a shadow. His old friend Boroo planted a sword in the earth across his path.",
                "Your shadow rode beneath a black banner last night. If you are Temur, stop my twin blades.",
                "Remember the scar on your left hand? That was the hand I took when I pulled you to your feet.",
                "Boroo lowered the blades. Khangai, keeper of the hammer, heard them and pointed out a trail south."
            }),
            new Chapter(4,4,1,Difficulty.Normal,new[]{
                "Дүрэлзсэн говь",
                "Элсэн дороос хонх дуугарах бүрд нэг худаг ширгэнэ. Гал улайссан илдээрээ сүүлчийн худгийг манаж байв.",
                "Хар Сүлд надад нэг л болзол тавьсан. Чамайг энд зогсоовол манайхныг устай үлдээнэ гэсэн.",
                "Тэр хонхны доор ус бий. Намайг давбал би буцъя. Дийлдвэл Хангайд газар цохих зай гарга.",
                "Хангайн алх хонхыг хагалахад ус оргилов. Гал ирээ дүрж хөргөөд мөсөн дээрх тамгыг заалаа."
            },new[]{
                "The Burning Desert",
                "With each toll of a buried bell, another well ran dry. Gal stood over the last one with a burning sword.",
                "Khar Suld offered me a bargain. Stop you here and my people keep their water.",
                "There is water under the bell. Beat me and I leave. Lose and you give Khangai room to swing.",
                "The hammer split the bell. Water surged up. Gal cooled the blade and showed them a seal in the ice."
            }),
            new Chapter(5,5,2,Difficulty.Normal,new[]{
                "Мөсөн хаант улс",
                "Хөвсгөлийн мөсөн дор тэнгэрийн зургаан од хоригджээ. Мөсөн ирт Цас тэднийг нойрноос нь сэрээхээс айна.",
                "Чиний дүрстэй хүн оддыг хөлдөөсөн. Дахиад нэг алхвал би чамайг ч бас хөлдөөнө.",
                "Миний тусгалыг хар даа. Сүүдэр минь нуурын ёроолоос биднийг ширтэж байна.",
                "Хоёр ир зөрөхөд мөс тунгалагшив. Цас ёроолд буй хар морьтныг таниад нийслэл хүртэл замчиллаа."
            },new[]{
                "The Frozen Kingdom",
                "Six stars lay trapped under Lake Khuvsgul. Tsas, keeper of the ice blades, dared not wake them.",
                "Someone wearing your face froze the stars. Take one more step and you will join them.",
                "Look at my reflection. My shadow is watching us from the bottom of the lake.",
                "As their blades crossed, the ice cleared. Tsas saw the black rider below and led them to the capital."
            }),
            new Chapter(3,3,3,Difficulty.Hard,new[]{
                "Эртний нийслэл",
                "Хархорумын хаалганд жадчин Сүлд ганцаар үлджээ. Жадных нь үзүүрт нуураас алга болсон зургаа дахь од гэрэлтэнэ.",
                "Тэнгэрийн хүчийг ганцаар атгах гэж ирсэн хүн бүр энд өвдөг сөхөрсөн.",
                "Бид зургаулаа ирлээ. Жадаа өргө, Сүлд ээ. Чамтай тулалдахад зургаа дахь од хаашаа хөдлөхийг харъя.",
                "Од жаднаас салж зургаан дайчны дунд тогтов. Хаалга нээгдэхэд цаана нь Төмрийн сүүдэр хүлээж байлаа."
            },new[]{
                "The Ancient Capital",
                "At Karakorum's gate only the spearman Suld remained. The sixth star glimmered on the tip of his spear.",
                "All who came to claim the sky's power for themselves have fallen here.",
                "There are six of us now. Raise your spear, Suld. Let us see where the star goes when we cross blades.",
                "The star left the spear and hovered between the six. The gate opened. Temur's shadow was waiting."
            }),
            new Chapter(6,-1,4,Difficulty.Boss,new[]{
                "Мөнхийн сүүдэр",
                "Мөнх хөх тэнгэрийн зааг дээр эртний харанхуй Төмрийн сүүдрээр бие хийжээ. Хар Сүлд илдээ сугалав.",
                "Би чиний орхисон айдас. Намайг илдээрээ хэрчих бүрд би улам олон болно.",
                "Тэгвэл өнөөдөр чамайг орхихгүй. Үүр цайхад миний хөл дор хамт буцна.",
                "Хар Сүлдийн туг унав. Сүүдэр Төмрийн хөлд эргэж ирэхэд зургаан од нэгэн зэрэг аслаа."
            },new[]{
                "The Eternal Shadow",
                "At the edge of the Eternal Blue Sky, an ancient darkness wore Temur's shadow as a body. Khar Suld drew his sword.",
                "I am the fear you left behind. Each time you split me with your sword, there will be more of me.",
                "Then I will leave you here no longer. At sunrise you will come home at my feet.",
                "The black banner fell. As the shadow returned to Temur's feet, all six stars caught fire at once."
            })
        };
        public static int Count => Chapters.Length;
        public static bool Open(PlayerProgress p,int index) => index>=0 && index<Count && index<=p.chapters;

        public static bool Prepare(PlayerProgress p,GameState run,int index)
        {
            if (!Open(p,index)) return false;
            var chapter=Chapters[index];
            run.Mode=Mode.Story;
            run.Left=0;
            run.Right=chapter.Rival;
            run.Level=chapter.Level;
            run.Arena=chapter.Arena;
            run.Chapter=index;
            run.ShowEnding=false;
            return true;
        }
    }
}
