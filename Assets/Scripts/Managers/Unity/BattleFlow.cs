using UnityEngine;
using static Steppe.CanvasKit;

namespace Steppe
{
    public sealed partial class GameManager
    {
        void BeginBattle()
        {
            run.BeginMatch();
            left=Instantiate(Resources.Load<GameObject>("Actors/"+fighters[run.Left].id)).GetComponent<FighterBody>();
            right=Instantiate(Resources.Load<GameObject>("Actors/"+fighters[run.Right].id)).GetComponent<FighterBody>();
            var config=Resources.Load<CombatConfig>("Combat");
            match=new BattleManager(left.character.stats,right.character.stats,config.rules);
            if (run.Training) match.StartTraining();
            if(run.Mode==Mode.Survival && run.HealthCarry>0)
                match.A.Health.Lose(match.A.Health.Max-run.HealthCarry);
            bot=new EnemyAI(run.Level);
            hud=new BattleUI(root,match,run,mn,sound,player);
            effects=new ImpactEffects(root,mn){Shake=Settings.shake,Flash=Settings.flash};
            match.Impact+=effects.Hit;
            match.Impact+=(victim,damage,guard,parry,crit)=>{
                sound.Play(parry ? Cue.Clash : guard ? Cue.Block : Cue.Impact);
                if (damage>=22) effects.Burst(victim.X,430-victim.Y,victim==match.A ? Red : Cyan,34);
            };
        }

        void FixedUpdate()
        {
            if(match==null || paused || finished || leaving) return;
            if(match.Round.State==Phase.Finish && match.Round.Wait>114 && ++slowFrame%3!=0) return;
            if(match.Round.State!=Phase.Fighting || match.Stop>0)
            {
                if (match.Round.State==Phase.Finish) { p1.Clear(); p2.Clear(); }
                match.Tick(default,default);
            }
            else
            {
                var enemy=run.Local ? p2.Take() : run.Training ? default : bot.Decide(match.B,match.A,match.Rules);
                match.Tick(p1.Take(),enemy);
            }
            left.Sync(match.A);
            right.Sync(match.B);
        }
        void Restart()
        {
            if(run.Mode==Mode.Survival) run.RestartSurvival();
            Load(run.Stage);
        }
        void Pause()
        {
            paused=true;
            p1.Clear(); p2.Clear();
            Page(T("ТҮР ЗОГСЛОО","PAUSE"));
            Row(T("Үргэлжлүүлэх","Resume"),Resume);
            Row(T("Дахин эхлэх","Restart"),Restart);
            Row(T("Үндсэн цэс","Main menu"),ExitMatch);
            menu.Back=Resume;
            menu.Focus(0);
        }
        void Resume()
        {
            paused=false;
            menu=null;
            if(panel) Destroy(panel.gameObject);
        }
        void Finish()
        {
            finished=true;
            var reward=RewardSystem.Complete(player,run,match);
            Save();
            int winner=match.Round.Winner;
            if(winner>0 || run.Local) sound.Play(Cue.Win);
            Page(run.Local ? (winner>0 ? "P1" : "P2")+T(" ЯЛЛАА"," WINS") :
                winner>0 ? T("ЯЛЛАА","VICTORY") : T("ЯЛАГДЛАА","DEFEAT"));
            Text(panel,match.Round.LeftWins+"   /   "+match.Round.RightWins,278,214,400,28,Gold);
            if(!run.Local)
            {
                Text(panel,"+"+reward.Experience+" XP     •     +"+Coins(reward.Gold),258,528,442,22,Gold);
                Text(panel,LevelText(),258,572,456,17,Paper);
                if (reward.Earned!=Achievement.None)
                {
                    Art(panel,"Achievements",897,231,420,244,Alpha(Ink,.89f));
                    Text(panel,T("ШИНЭ АМЖИЛТ","NEW ACHIEVEMENTS"),897,147,390,21,Gold);
                    var list=Text(panel,Achievements(reward.Earned,false),897,248,395,19,Paper);
                    list.rectTransform.sizeDelta=new Vector2(395,166);
                }
            }
            if(run.Mode==Mode.Story)
            {
                if (winner>0)
                {
                    bool last=run.Chapter==StoryManager.Count-1;
                    var chapter=StoryManager.Chapters[run.Chapter];
                    if (!last)
                    {
                        Art(panel,"Aftermath",895,491,681,190,Alpha(Ink,.9f));
                        var story=Text(panel,chapter.Line(mn,4),895,472,620,21,Paper);
                        story.textWrappingMode=TMPro.TextWrappingModes.Normal;
                        story.rectTransform.sizeDelta=new Vector2(620,122);
                        if (reward.Recruited)
                        {
                            var f=fighters[chapter.Recruit];
                            Text(panel,T("Дайчин нээгдлээ  •  ","Warrior unlocked  •  ")+(mn ? f.mongolian : f.id),895,550,620,18,Gold);
                        }
                    }
                    Row(last ? T("Төгсгөл","Epilogue") : T("Дараагийн бүлэг","Next chapter"),()=>{
                        run.ShowEnding=last;
                        if (!last) run.Chapter++;
                        Load("Story");
                    });
                }
                Row(T("Бүлгүүд","Chapters"),()=>Load("Story"));
            }
            if(run.Mode==Mode.Survival && winner>0)
                Row(T("Дараагийн даваа","Next wave"),()=>{
                    run.NextWave(match.A.Health.Current);
                    Load("Battle");
                });
            Row(T("Дахин тоглох","Rematch"),Restart);
            Row(T("Үндсэн цэс","Main menu"),ExitMatch);
            menu.Focus(0);
        }
    }
}
