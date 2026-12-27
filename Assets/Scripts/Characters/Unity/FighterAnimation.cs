using UnityEngine;
using UnityEngine.UI;
using static Steppe.CanvasKit;

namespace Steppe
{
    public sealed class FighterAnimation
    {
        readonly RawImage actor, shadow, glow, trail, weaponTrim, armorTrim;
        readonly RawImage echo, outgoing;
        readonly Color hue;
        readonly int facing;
        readonly float scale;
        readonly AudioManager audio;
        readonly HeroAtlas painted;
        int previous, step, lastSwing;
        static readonly int[] Walk={2,1,3,1};
        FighterController owner;
        float time,finishTime,travel,lastX,fade,landing;
        bool walking,airborne;
        public static Texture2D Sheet(string id)=>Resources.Load<Texture2D>("Art/"+id);

        public FighterAnimation(Transform root,string id,int side,float size,AudioManager sound=null,int weapon=0,int armor=0)
        {
            hue=weapon==1 ? Hex("FFD36D") : weapon==2 ? Hex("63A4FF") : side==1 ? Cyan : Red;
            facing=side;
            scale=size;
            audio=sound;
            var texture=Resources.Load<Texture2D>("Art/Glow");
            shadow=Art(root,"Shadow",0,0,320*size,32*size,Color.black,texture);
            glow=Art(root,"Aura",0,0,320*size,320*size,Color.clear,texture);
            painted=HeroAtlas.Find(id);
            var sheet=Sheet(painted==null ? id : "Hero"+id);
            echo=Art(root,"Afterimage",0,0,1,1,Color.clear,sheet);
            outgoing=Art(root,"Pose transition",0,0,1,1,Color.clear,sheet);
            actor=Art(root,id,0,0,512*size,336*size,Color.white,sheet);
            if (armor!=0) armorTrim=Trim("Armor",armor==3 ? Hex("F69A53") : Hex("65F2AB"));
            if (weapon!=0) weaponTrim=Trim("Weapon",hue);
            RawImage Trim(string slot,Color color)
            {
                if (painted!=null)
                    return Art(actor.transform,slot,0,0,1,1,Alpha(color,slot=="Armor" ? .19f : .48f),
                        slot=="Armor" ? actor.texture : texture);
                var layer=Sheet(slot+id);
                return layer ? Art(actor.transform,slot,256*size,168*size,512*size,336*size,color,layer) : null;
            }
            trail=Art(root,"Blade",0,0,360*size,248*size,Color.clear,Resources.Load<Texture2D>("Art/Arc"));
            trail.uvRect=new Rect(side==1 ? 0 : 1,0,side,1);
            Draw(0,640,565);
        }
        void Draw(int pose,float x,float feet)
        {
            At(shadow.rectTransform,x,feet);
            if (painted!=null)
            {
                painted.Place(actor,pose,facing,x,feet,scale);
                var size=actor.rectTransform.sizeDelta;
                if(armorTrim)
                {
                    armorTrim.rectTransform.sizeDelta=size;
                    At(armorTrim.rectTransform,size.x*.5f,size.y*.5f);
                    armorTrim.uvRect=actor.uvRect;
                }
                if(weaponTrim)
                {
                    bool reach=pose==9 || pose==15;
                    weaponTrim.rectTransform.sizeDelta=new Vector2(106*scale,104*scale);
                    At(weaponTrim.rectTransform,size.x*(.5f+facing*(reach ? .34f : -.22f)),
                        size.y*(reach ? .35f : pose==11 || pose==12 ? .15f : .61f));
                }
                return;
            }
            actor.uvRect=new Rect((pose%4+(facing<0 ? 1 : 0))*.25f,(3-pose/4)*.25f,facing*.25f,.25f);
            if (weaponTrim) weaponTrim.uvRect=actor.uvRect;
            if (armorTrim) armorTrim.uvRect=actor.uvRect;
            At(actor.rectTransform,x+facing*56*scale,feet-122*scale);
        }
        static int StrikePose(FighterController f)
        {
            int age=f.Frame-f.Strike.start;
            if(age<0)
            {
                if(f.Action==Move.Ultimate) return age<-4 ? 12 : 14;
                if(f.Action==Move.Special) return 6;
                if(f.Action==Move.Kick) return 5;
                if(f.Air) return 4;
                return f.Action==Move.Heavy || f.ComboStep==2 ? 11 : f.ComboStep==1 ? 6 : 8;
            }
            int tail=age-f.Strike.active;
            if(tail>=8) return 1;
            if(tail>=3) return f.Air ? 4 : f.Action==Move.Kick ? 5 : 6;
            if(f.Action==Move.Kick) return 10;
            if(f.Casting || f.Action==Move.Heavy || f.ComboStep==2) return 15;
            return f.ComboStep==1 ? 15 : 9;
        }
        // Small shifts of weight rotate around the planted foot, not the centre of the sheet.
        void Lean(float degrees,float feet)
        {
            var r=actor.rectTransform;
            var pos=r.anchoredPosition;
            float baseline=(feet+pos.y)/r.sizeDelta.y;
            r.pivot=new Vector2(.5f,.5f-baseline);
            pos.y=-feet;
            r.anchoredPosition=pos;
            r.localRotation=Quaternion.Euler(0,0,facing*degrees);
        }
        public void Idle(float x,float ground)
        {
            float t=Time.time*2.6f;
            Draw(0,x,ground);
            Lean(.82f*Mathf.Sin(t)+.18f*Mathf.Sin(t*2),ground);
            At(glow.rectTransform,x,ground-130*scale);
            glow.color=Alpha(hue,.21f+Mathf.Sin(t)*.04f);
        }
        static float Ease(float t)
        {
            t=Mathf.Clamp01(t);
            return t*t*(3-2*t);
        }
        static float StrikeOffset(FighterController f,float frame)
        {
            float start=f.Strike.start;
            float apex=start+f.Strike.active*.38f;
            float reach=f.ComboStep==2 ? 24 : f.Action==Move.Heavy ? 18 : 13;
            float windup=-7*Ease(frame/Mathf.Max(1,start*.62f));
            float push=Ease((frame-start*.64f)/Mathf.Max(1,apex-start*.64f));
            float recover=Ease((frame-apex)/(f.Strike.active+6));
            return Mathf.Lerp(windup,reach,push)*(1-recover);
        }
        void Transition(int pose,float dx,float dt,bool snap)
        {
            if(snap) fade=0;
            else if(pose!=previous)
            {
                // Reuse the outgoing cel for a short overlap without blurring a confirmed strike.
                outgoing.uvRect=actor.uvRect;
                var src=actor.rectTransform;
                var dst=outgoing.rectTransform;
                dst.sizeDelta=src.sizeDelta;
                dst.pivot=src.pivot;
                dst.anchoredPosition=src.anchoredPosition;
                dst.localRotation=src.localRotation;
                fade=1;
            }
            fade=Mathf.Max(0,fade-dt*19);
            outgoing.enabled=fade>0;
            if(outgoing.enabled)
            {
                var pos=outgoing.rectTransform.anchoredPosition;
                pos.x+=dx;
                outgoing.rectTransform.anchoredPosition=pos;
                outgoing.color=Alpha(Color.white,fade*.8f);
            }
            actor.color=Alpha(Color.white,1-fade*.68f);
        }
        public void Play(FighterController f, bool won, bool lost, float dt,float x,float y,float blend)
        {
            bool reset=owner!=f;
            if(reset)
            {
                owner=f;
                walking=airborne=false;
                lastX=x;
                previous=step=lastSwing=0;
                travel=landing=finishTime=0;
            }
            time+=dt;
            finishTime=won || lost ? finishTime+dt : 0;
            bool attack=f.Action!=Move.None;
            bool moving=!lost && !won && !attack && f.Walking!=0 && f.Dash==0 && f.Stun==0 && y<=0;
            float dx=x-lastX;
            if(moving) travel=walking ? travel+System.Math.Abs(dx) : 0;
            float phase=travel/32;
            int stride=(int)phase;
            int gait=f.Walking==f.Facing ? stride%4 : (4-stride%4)%4;
            if(airborne && y<=0) landing=.14f;
            else landing=Mathf.Max(0,landing-dt);
            int pose=lost ? (finishTime<.14f ? 7 : 13) : won ? (finishTime<.18f ? 1 : 12) :
                f.Stun>0 ? 7 : f.Dash>0 ? 14 : f.Guarding ? 6 :
                attack ? StrikePose(f) :
                y>0 ? 4 : f.Low ? 5 : moving ? Walk[gait] : landing>0 ? 1 : 0;
            float frame=Mathf.Max(0,f.Frame-1+blend);
            float height=finishTime>0 ? Mathf.Max(0,y-600*finishTime) : y;
            float lunge=attack && !won && !lost ? StrikeOffset(f,frame) : 0;
            float lean=moving ? .88f*Mathf.Sin(phase*Mathf.PI) :
                pose==0 ? .7f*Mathf.Sin(time*2.6f) : pose==4 ? f.Vy*.24f :
                landing>0 && pose==1 ? -2*Ease(landing/.14f) : 0;
            float feet=565-height;
            Transition(pose,dx,dt,reset || f.Active || f.Stun>0 || f.Dash>0 || System.Math.Abs(dx)>52);
            Draw(pose,x+f.Facing*lunge,feet);
            Lean(lean,feet);
            bool follow=!won && !lost && (f.Dash>0 || (f.Active && (f.ComboStep==2 || f.Action==Move.Ultimate)));
            echo.enabled=follow;
            if(follow)
            {
                echo.uvRect=actor.uvRect;
                echo.rectTransform.sizeDelta=actor.rectTransform.sizeDelta;
                echo.rectTransform.pivot=actor.rectTransform.pivot;
                var pos=actor.rectTransform.anchoredPosition;
                pos.x-=f.Dash>0 ? f.DashDirection*39 : f.Facing*26;
                echo.rectTransform.anchoredPosition=pos;
                echo.color=Alpha(hue,f.Dash>0 ? .29f : .18f);
            }
            At(shadow.rectTransform,x,565);
            shadow.rectTransform.sizeDelta=new Vector2(308-105*Mathf.Clamp01(height/154),32);
            At(glow.rectTransform,x,445-height);
            glow.color=Alpha(f.Slow>0 || f.Frozen>0 ? Cyan : hue,lost ? 0 : f.Frozen>0 ? .96f : won ? .34f+.1f*Mathf.Sin(time*4) :
                f.Casting ? .92f : f.Invincible>0 || f.Slow>0 ? .6f : .1f);
            float length=attack ? f.Strike.reach : 120;
            trail.rectTransform.sizeDelta=new Vector2(length*1.66f,f.Casting ? 330 : 232);
            At(trail.rectTransform,x+length*.26f*f.Facing,pose==10 ? 519 : 438-height);
            trail.color=Alpha(hue,!won && !lost && f.Active && !f.Casting ? .95f : 0);
            float sweep=(frame-f.Strike.start)*14-36;
            trail.rectTransform.localRotation=Quaternion.Euler(0,0,f.Facing*(f.ComboStep==1 ? -sweep : sweep));
            if (dt>0 && audio)
            {
                if(attack && lastSwing!=f.SwingId) audio.Play(f.Casting ? Cue.Cast : f.Action==Move.Light ? Cue.Slash : Cue.Heavy);
                lastSwing=f.SwingId;
                if(!airborne && y>0 && f.Vy>0 && f.Stun==0) audio.Play(Cue.Jump);
                if(previous!=pose && pose==14 && !attack) audio.Play(Cue.Dash);
                if(moving && stride%2==0 && (!walking || step!=stride)) audio.Play(Cue.Step);
                step=stride;
            }
            previous=pose;
            walking=moving;
            airborne=y>0;
            lastX=x;
        }
    }
}
