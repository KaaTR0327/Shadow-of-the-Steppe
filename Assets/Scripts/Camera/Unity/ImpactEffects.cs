using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static Steppe.CanvasKit;

namespace Steppe
{
    public sealed class ImpactEffects
    {
        readonly RectTransform root;
        readonly RawImage flash;
        readonly RawImage[] spark = new RawImage[56];
        readonly TMP_Text[] numbers = new TMP_Text[8];
        readonly Vector2[] velocity = new Vector2[56];
        readonly float[] remaining = new float[56];
        readonly float[] life = new float[8];
        int next, label;
        float shake;
        public bool Shake=true, Flash=true;
        readonly bool mn;
        public ImpactEffects(RectTransform root,bool mn)
        {
            this.mn=mn;
            this.root=root;
            flash=Art(root,"Light",640,360,1280,720,Color.clear);
            for(int i=0;i<spark.Length;i++) spark[i]=Art(root,"Ember",0,0,12,2,Color.clear);
            for(int i=0;i<life.Length;i++) numbers[i]=Text(root,"",0,0,280,25,Paper);
        }
        public void Burst(float x,float y,Color color,int count)
        {
            for(int i=0;i<count;i++)
            {
                int n=next++%spark.Length;
                var s=spark[n];
                float angle=Random.Range(-3.14f,3.14f);
                velocity[n]=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*Random.Range(75,490);
                At(s.rectTransform,x,y);
                s.rectTransform.localRotation=Quaternion.Euler(0,0,angle*Mathf.Rad2Deg);
                s.color=color;
                remaining[n]=Random.Range(.11f,.33f);
            }
        }
        public void Hit(FighterController f,int amount,bool block,bool parry,bool crit)
        {
            float y=444-f.Y;
            Color color=parry ? Cyan : crit ? Red : Paper;
            Burst(f.X,y,color,crit ? 35 : 18);
            int index=label++%life.Length;
            var text=numbers[index];
            text.text=parry ? (mn ? "ТӨГС" : "PARRY") : (crit ? (mn ? "ХҮЧТЭЙ  " : "CRIT  ") : block ? "− " : "")+amount;
            text.color=color;
            At(text.rectTransform,Mathf.Clamp(f.X,92,1188),y-90);
            life[index]=.72f;
            shake=crit || amount>22 ? .23f : .1f;
            if(Flash) flash.color=Alpha(color,amount>22 ? .32f : .11f);
        }
        public void Animate(float dt)
        {
            shake=Mathf.Max(0,shake-dt);
            root.anchoredPosition=Shake && shake>0 ? Random.insideUnitCircle*(shake*36) : Vector2.zero;
            flash.color=Alpha(flash.color,Mathf.Max(0,flash.color.a-dt*2));
            for(int i=0;i<spark.Length;i++)
            {
                if(remaining[i]<=0) continue;
                remaining[i]-=dt;
                spark[i].rectTransform.anchoredPosition+=velocity[i]*dt;
                spark[i].color=Alpha(spark[i].color,Mathf.Clamp01(remaining[i]*5));
                velocity[i].y-=600*dt;
            }
            for(int i=0;i<life.Length;i++)
            {
                if(life[i]<=0) continue;
                life[i]-=dt;
                numbers[i].rectTransform.anchoredPosition+=Vector2.up*(75*dt);
                numbers[i].color=Alpha(numbers[i].color,Mathf.Clamp01(life[i]*5));
            }
        }
    }
}
