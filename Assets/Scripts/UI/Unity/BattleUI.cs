using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static Steppe.CanvasKit;

namespace Steppe
{
    public sealed class BattleUI
    {
        readonly FighterAnimation[] actors=new FighterAnimation[2];
        readonly SignatureEffect[] skills=new SignatureEffect[2];
        readonly RawImage[] health=new RawImage[2],energy=new RawImage[2],pips=new RawImage[4];
        readonly TMP_Text[] combo=new TMP_Text[2],ready=new TMP_Text[2],points=new TMP_Text[2];
        readonly RawImage[] comboShade=new RawImage[2];
        const int Limit=FighterController.UltimateThreshold;
        readonly RawImage[,] charge=new RawImage[2,Limit];
        readonly TMP_Text[] ultimate=new TMP_Text[2];
        readonly string[] ultimateLabel=new string[2];
        readonly int[] lastCharge={-1,-1};
        readonly TMP_Text timer,banner,roundText;
        readonly bool mn;
        readonly GameState state;
        readonly float[] smooth={1,1};
        readonly int[] lastHp={-1,-1},lastCombo={-1,-1};
        int seconds=-1,round=-1;
        readonly string[] mnCombos={"","Гурвалсан зүсэлт","Сүүлчийн ир","Хүчний цохилт","Агаарын дайралт","Нам өшиглөлт","Дайрах цохилт","Хос чадвар","Сөрөг цохилт","Талын шуурга"};
        readonly string[] enCombos={"","Triple Slash","Sword Finisher","Power Combo","Air Attack","Low Kick","Dash Strike","Special Combo","Counter","Steppe Storm"};

        public BattleUI(RectTransform root,BattleManager battle,GameState state,bool mn,AudioManager sound,PlayerProgress player)
        {
            this.mn=mn;
            this.state=state;
            actors[0]=new FighterAnimation(root,battle.A.Stats.id,1,1,sound,player.weapon,player.armor);
            actors[1]=new FighterAnimation(root,battle.B.Stats.id,-1,1,sound);
            skills[0]=new SignatureEffect(root,battle.A,state.Left,mn);
            skills[1]=new SignatureEffect(root,battle.B,state.Right,mn);
            // The eclipse itself frames the clock in the sky arena.
            bool eclipse=state.Arena==4;
            if(eclipse)
            {
                Art(root,"Left frieze",278,63,556,126,Alpha(Ink,.83f));
                Art(root,"Right frieze",1002,63,556,126,Alpha(Ink,.83f));
            }
            else Art(root,"Frieze",640,63,1280,126,Alpha(Ink,.8f));
            for(int i=0;i<2;i++)
            {
                var f=i==0 ? battle.A : battle.B;
                int s=f.Facing, x=640-s*312, icon=640-s*581;
                Color tint=i==0 ? Cyan : Red;
                Art(root,"Portrait rim",icon,51,70,70,tint);
                Art(root,"Portrait matte",icon,51,67,67,ShadowColor());
                var hero=HeroAtlas.Find(f.Stats.id);
                var portrait=Art(root,"Portrait",icon,51,66,66,Color.white,
                    FighterAnimation.Sheet(hero==null ? f.Stats.id : "Hero"+f.Stats.id));
                portrait.uvRect=hero?.Portrait(s) ?? new Rect((158+i*102)/2048f,(1344-146)/1344f,102*s/2048f,102/1344f);
                Text(root,(mn ? f.Stats.mongolian : f.Stats.id).ToUpperInvariant(),x-s*143,24,166,21,Paper);
                for(int j=0;j<2;j++)
                {
                    var pip=Art(root,"Round",x+s*(184+26*j),23,12,12,Gold);
                    pip.rectTransform.localRotation=Quaternion.Euler(0,0,45);
                    pips[2*i+j]=pip;
                }
                Art(root,"Frame",x,55,446,25,Gold);
                Art(root,"Inside",x,55,443,22,Ink);
                health[i]=Art(root,"Health",x,55,438,17,tint);
                energy[i]=Art(root,"Energy",x,76,438,5,Gold);
                points[i]=Text(root,"",x,24,170,16,Paper);
                ready[i]=Text(root,"",x,89,438,13,Gold);
                for(int j=0;j<Limit;j++)
                    charge[i,j]=Art(root,"Ultimate",x+s*(j*20-210),110,17,8,ShadowColor());
                string key=i==1 && state.Mode!=Mode.Local ? "" : "["+KeyName(i*10+8)+"] ";
                ultimateLabel[i]=key+(mn ? AbilitySystem.UltimatesMn : AbilitySystem.Ultimates)[i==0 ? state.Left : state.Right];
                ultimate[i]=Text(root,"",x+s*104,110,232,15,Paper);
                ultimate[i].enableAutoSizing=true;
                ultimate[i].fontSizeMin=10;
                ultimate[i].fontSizeMax=15;
                comboShade[i]=Art(root,"Combo shade",x,146,324,36,Alpha(Ink,.68f));
                comboShade[i].enabled=false;
                combo[i]=Text(root,"",x,146,314,21,Paper);
                combo[i].enableAutoSizing=true;
                combo[i].fontSizeMin=14;
                combo[i].fontSizeMax=21;
            }
            timer=Text(root,"",640,eclipse ? 70 : 37,145,48,Paper);
            roundText=Text(root,"",640,eclipse ? 112 : 79,164,16,Gold);
            banner=Text(root,"",640,243,1200,52,Ink);
            string KeyName(int i)=>((UnityEngine.InputSystem.Key)player.settings.bindings[i]).ToString();
            string light=KeyName(4),heavy=KeyName(5);
            string footer=state.Training ? (mn ? "ДАСГАЛ" : "TRAINING")+"    •    "+
                $"{light} {light} {light}   /   {light} {light} {heavy}   /   {heavy} {light} {heavy}   /   {light} {heavy} {KeyName(7)}   /   {KeyName(7)} {light}   /   {KeyName(9)} {light}" :
                (state.Mode==Mode.Survival ? (mn ? "ДАВАА " : "WAVE ")+(state.Wave+1)+"     •     " : "")+
                (mn ? "ESC   ТҮР ЗОГСООХ             R   ДАХИН ЭХЛЭХ" : "ESC   PAUSE             R   RESTART");
            Art(root,"Controls shade",640,664,1280,112,Alpha(Ink,.77f));
            Art(root,"Controls edge",640,608,1280,1,Alpha(Gold,.64f));
            var hint=Text(root,footer,640,672,1180,17,Paper);
            Text(root,(mn ? "ХУЛГАНА    •    ЗҮҮН   ЦОХИХ       БАРУУН   ТУСГАЙ ЧАДВАР" :
                "MOUSE    •    LEFT   LIGHT ATTACK       RIGHT   SPECIAL")+"   ("+battle.Rules.specialCost+")      •      "+
                KeyName(8)+(mn ? "   ДЭЭД ЧАДВАР  (10 ЦОХИЛТ)" : "   ULTIMATE  (10 HITS)"),640,634,1160,16,Gold);
            hint.enableAutoSizing=true;
            hint.fontSizeMin=10;
            hint.fontSizeMax=17;
        }
        static Color ShadowColor()=>Hex("382337");

        public void Draw(BattleManager match,float dt,float blend=1)
        {
            RoundManager r=match.Round;
            if(match.Stop>0 || r.State!=Phase.Fighting) blend=1;
            Side(match.A,0,r.LeftWins,match,dt,blend);
            Side(match.B,1,r.RightWins,match,dt,blend);
            if (seconds!=r.Seconds)
            {
                seconds=r.Seconds;
                timer.text=state.Training ? "∞" : seconds.ToString("00");
            }
            if(round!=r.Number)
            {
                round=r.Number;
                roundText.text=round>=3 ? (mn ? "ШИЙДВЭРЛЭХ" : "FINAL") : (mn ? "ҮЕ " : "ROUND ")+round;
            }
            banner.text=r.State==Phase.Countdown ? r.Wait>90 ? roundText.text : r.Wait>30 ?
                (r.Wait>70 ? "3" : r.Wait>50 ? "2" : "1") : (mn ? "ЭХЭЛ!" : "FIGHT") :
                r.State==Phase.Finish ? r.Winner==0 ? (mn ? "ТЭНЦЛЭЭ" : "DRAW") :
                match.A.Health.Current==0 || match.B.Health.Current==0 ? "K.O." : (mn ? "ЦАГ ДУУСЛАА" : "TIME") : "";
        }

        void Side(FighterController f,int i,int wins,BattleManager match,float dt,float blend)
        {
            var r=match.Round;
            bool end=r.State==Phase.Finish || r.State==Phase.Result;
            float x=Mathf.Lerp(f.PreviousX,f.X,blend), y=Mathf.Lerp(f.PreviousY,f.Y,blend);
            actors[i].Play(f,end && r.Winner==f.Facing,end && r.Winner==-f.Facing,dt,x,y,blend);
            skills[i].Draw(f,end,x,y);
            smooth[i]=Mathf.MoveTowards(smooth[i],f.Health.Fraction,dt*1.8f);
            Gauge(health[i].rectTransform,i,smooth[i]);
            Gauge(energy[i].rectTransform,i,f.Energy.Current/f.Energy.Max);
            for(int j=0;j<2;j++) pips[i*2+j].color=j<wins ? Gold : ShadowColor();
            if(lastHp[i]!=f.Health.Current)
            {
                lastHp[i]=f.Health.Current;
                points[i].text=f.Health.Current+" / "+f.Health.Max;
            }
            if(lastCombo[i]!=f.Combo.Hits)
            {
                lastCombo[i]=f.Combo.Hits;
                comboShade[i].enabled=f.Combo.Hits>0;
                combo[i].text=f.Combo.Hits==0 ? "" : f.Combo.Hits+" ×   "+f.Combo.Total+"   "+(mn ? mnCombos : enCombos)[(int)f.Combo.Name];
            }
            int id=i==0 ? state.Left : state.Right;
            ready[i].text=f.Energy.Current>=match.Rules.specialCost ? (mn ? AbilitySystem.SkillsMn : AbilitySystem.Skills)[id] : "";
            if(lastCharge[i]==f.UltimateHits) return;
            lastCharge[i]=f.UltimateHits;
            var color=f.UltimateReady ? Gold : i==0 ? Cyan : Red;
            for(int j=0;j<Limit;j++) charge[i,j].color=j<f.UltimateHits ? color : Hex("635465");
            ultimate[i].color=f.UltimateReady ? Gold : Paper;
            ultimate[i].text=ultimateLabel[i]+"  "+f.UltimateHits+"/"+Limit+(f.UltimateReady ? " !" : "");
        }
        static void Gauge(RectTransform bar,int i,float ratio)
        {
            bar.sizeDelta=new Vector2(438*ratio,bar.sizeDelta.y);
            var pos=bar.anchoredPosition;
            pos.x=i==0 ? 109+219*ratio : 1171-219*ratio;
            bar.anchoredPosition=pos;
        }
    }
}
