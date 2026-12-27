using System;
using UnityEngine;
using TMPro;
using static Steppe.CanvasKit;

namespace Steppe
{
    public sealed partial class GameManager
    {
        float rowY;
        static readonly string[] Areas={"Mongolian Steppe","Gobi Desert","Frozen Khuvsgul","Ancient Karakorum","Eternal Blue Sky"};
        static readonly string[] AreasMn={"Монголын тал","Говь","Хөвсгөлийн мөс","Хархорум","Мөнх хөх тэнгэр"};
        void Page(string title,bool home=false)
        {
            preview=null;
            if(previewObject) Destroy(previewObject);
            if(panel) Destroy(panel.gameObject);
            panel=Rect(root,"Menu",640,360,1280,720);
            Art(panel,"Ink",254,360,520,720,Alpha(Ink,.93f));
            if(gameObject.scene.name!="ArenaSelection" && match==null)
                Art(panel,"Caption shade",897,659,766,122,Alpha(Ink,.79f));
            Art(panel,"Thread",512,360,1,720,Alpha(Gold,.77f));
            var khee=Resources.Load<Texture2D>("Art/Khee");
            Art(panel,"Khee",257,43,410,21,Gold,khee);
            var heading=Text(panel,title,254,114,486,home ? 46 : 33,Paper);
            heading.enableAutoSizing=true;
            heading.fontSizeMin=22;
            heading.fontSizeMax=home ? 46 : 33;
            if(home) Text(panel,"S H A D O W   O F   T H E   S T E P P E",255,162,450,17,Gold);
            Art(panel,"Rule",257,186,401,1,Alpha(Gold,.46f));
            Art(panel,"Khee",257,638,410,21,Gold,khee);
            Text(panel,T("↑  ↓   СОНГОХ       ENTER   НЭЭХ       ESC   БУЦАХ","↑  ↓   SELECT       ENTER   OPEN       ESC   BACK"),
                257,679,490,13,Paper);
            menu=new MenuList(panel,sound){Back=ExitMatch};
            rowY=home ? 226 : 257;
            if (saveWarning) saveWarning.transform.SetAsLastSibling();
        }
        void Row(string title,Action action)
        {
            menu.Row(title,278,rowY,action);
            rowY+=49;
        }

        void Home()
        {
            arena.Select(0);
            Page("ТАЛЫН СҮҮДЭР",true);
            Preview(0,true);
            ProfileStrip();
            Row(T("Тоглох","Play"),PlayModes);
            Row(T("Түүхэн горим","Story mode"),()=>Load("Story"));
            Row(T("Хоёр тоглогч","Local multiplayer"),()=>Choose(Mode.Local));
            Row(T("Дасгал","Training"),()=>Choose(Mode.Training));
            Row(T("Дүрүүд","Characters"),()=>SelectFighter(false,true));
            Row(T("Дэлгүүр","Shop"),()=>Load("Shop"));
            Row(T("Тохиргоо","Settings"),()=>SettingsPage());
            Row(T("Гарах","Exit"),Quit);
            menu.Back=Quit;
            menu.Focus(0);
        }
        void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying=false;
#else
            Application.Quit();
#endif
        }
        void PlayModes()
        {
            Page(T("ТОГЛОХ","PLAY"));
            Preview(1);
            Row(T("Компьютертой тулалдах","Player vs AI"),()=>Choose(Mode.Duel));
            Row(T("Тэсэж үлдэх","Survival"),()=>Choose(Mode.Survival));
            Row(T("Хар Сүлдтэй тулалдах","Boss battle"),()=>Choose(Mode.Boss));
            Row(T("Буцах","Back"),Home);
            menu.Back=Home;
            menu.Focus(0);
        }
        void Choose(Mode mode)
        {
            run=new GameState{Mode=mode};
            if(mode==Mode.Boss) { run.Level=Difficulty.Boss; run.Right=6; run.Arena=4; }
            Load("CharacterSelection");
        }
        void SelectFighter(bool second,bool gallery=false)
        {
            Page(gallery ? T("ДҮРҮҮД","CHARACTERS") : second ? T("ӨРСӨЛДӨГЧ","OPPONENT") : T("ДАЙЧНАА СОНГО","CHOOSE A WARRIOR"));
            var name=Text(panel,"",895,622,725,28,Gold);
            var stats=Text(panel,"",895,663,735,17,Paper);
            for(int i=0;i<6;i++)
            {
                int id=i;
                var f=fighters[i];
                bool locked=!second && !gallery && !player.CanChoose(run.Mode,id);
                Row((mn ? f.mongolian : f.id)+(locked ? T("   •   Түгжээтэй","   •   Locked") : ""),()=>{
                    if(locked) { RecruitPage(id); return; }
                    if(gallery) { Home(); return; }
                    if(second) run.Right=id; else run.Left=id;
                    if(run.Mode==Mode.Boss) Load("Battle");
                    else if(!second) SelectFighter(true);
                    else if(run.Local || run.Training) Load("ArenaSelection");
                    else DifficultyPage();
                });
            }
            menu.Changed=id=>{
                Preview(id,!second);
                var f=fighters[id];
                name.text=(mn ? AbilitySystem.SkillsMn : AbilitySystem.Skills)[id]+"   /   "+
                    (mn ? AbilitySystem.UltimatesMn : AbilitySystem.Ultimates)[id];
                stats.text=T("АМЬ ","HP ")+f.health+T("     ХУРД ","     SPEED ")+f.speed+T("     ХҮЧ ","     ATTACK ")+f.attack;
                if(!second && !gallery && !player.CanChoose(run.Mode,id))
                    stats.text=T("Түүхэн горимд нээх эсвэл дэлгүүрээс авах","Unlock through the story or buy in the shop");
            };
            if(gallery) menu.Back=Home;
            if(second) menu.Back=()=>SelectFighter(false);
            menu.Focus(second ? run.Right : run.Left);
        }
        void DifficultyPage()
        {
            Page(T("ТҮВШИН","DIFFICULTY"));
            Preview(run.Right);
            var levels=mn ? new[]{"Хялбар","Дунд","Хэцүү","Ноён"} : new[]{"Easy","Normal","Hard","Boss"};
            for(int i=0;i<levels.Length;i++)
            {
                int id=i;
                Row(levels[i],()=>{run.Level=(Difficulty)id; Load("ArenaSelection");});
            }
            menu.Back=()=>SelectFighter(true);
            menu.Focus((int)run.Level);
        }
        void SelectArena()
        {
            Page(T("ТАЛБАЙ","ARENA"));
            for(int i=0;i<5;i++)
            {
                int id=i;
                Row((mn ? AreasMn : Areas)[i],()=>{run.Arena=id; Load(run.Stage);});
            }
            menu.Changed=arena.Select;
            menu.Back=()=>Load("CharacterSelection");
            menu.Focus(run.Arena);
        }
    }
}
