using UnityEngine;
using UnityEngine.UI;
using static Steppe.CanvasKit;

namespace Steppe
{
    public sealed class ArenaView
    {
        readonly RawImage backdrop, light;
        readonly RawImage[] fires=new RawImage[2];
        readonly RawImage[] flecks=new RawImage[46], grass=new RawImage[28], clouds=new RawImage[8], wings=new RawImage[12];
        readonly AudioManager audio;
        int arena=-1;
        float time, offset, storm=4;

        public ArenaView(Transform parent,int id,AudioManager audio)
        {
            this.audio=audio;
            // Leave a narrow margin for camera movement and shake. Preserve the painted floor line.
            backdrop=Art(parent,"Arena",640,360,1332,1332f*941/1672,Color.white);
            var glow=Resources.Load<Texture2D>("Art/Glow");
            for(int i=0;i<clouds.Length;i++)
                clouds[i]=Art(parent,"Mist",0,0,360+i*42,22+i*3,Alpha(Paper,.13f),glow);
            for(int i=0;i<wings.Length;i++)
                wings[i]=Art(parent,"Wing",0,0,14,7,Ink,Resources.Load<Texture2D>("Art/Arc"));
            for(int i=0;i<fires.Length;i++)
                fires[i]=Art(parent,"Firelight",0,0,138,168,Hex("FF9E39"),glow);
            for(int i=0;i<grass.Length;i++)
            {
                grass[i]=Art(parent,"Grass",14+(i*193)%1280,541,1.4f,9+i%14,Alpha(Hex("FFCB75"),.53f));
                grass[i].rectTransform.pivot=new Vector2(.5f,0);
            }
            for(int i=0;i<flecks.Length;i++)
                flecks[i]=Art(parent,"Air",0,0,11,11,Paper,glow);
            light=Art(parent,"Sky light",640,280,900,780,Color.clear,glow);
            Select(id);
        }
        public void Select(int id)
        {
            if (id==arena) return;
            arena=id;
            audio.SelectArena(id);
            backdrop.texture=Resources.Load<Texture2D>("Art/Arena"+id);
            foreach(var fire in fires) fire.enabled=id==3;
            foreach(var wing in wings) wing.enabled=id==0 || id==1 || id==3;
            foreach(var blade in grass) blade.enabled=id==0;
            var mote=id==2 || id==4 ? Color.white : id==3 ? Hex("FFB246") : Hex("FFE3A0");
            foreach(var f in flecks) f.color=Alpha(mote,id==1 ? .38f : .86f);
        }
        public void Animate(float dt,float centre,bool flash)
        {
            time+=dt;
            offset=Mathf.Lerp(offset,(640-centre)*.028f,1-Mathf.Exp(-dt*4));
            At(backdrop.rectTransform,640+offset,360);
            if(arena==3) for(int i=0;i<fires.Length;i++)
            {
                At(fires[i].rectTransform,(i==0 ? 69 : 1211)+offset,387);
                fires[i].color=Alpha(fires[i].color,.39f+.09f*Mathf.Sin(time*9+i)+.05f*Mathf.Sin(time*15+i*2));
            }
            for(int i=0;i<clouds.Length;i++)
                At(clouds[i].rectTransform,Mathf.Repeat(191*i+time*(6+i)+offset*.35f,2180)-450,137+29*i);
            for(int i=0;i<wings.Length;i++)
            {
                int bird=i/2, sign=i%2==0 ? -1 : 1;
                At(wings[i].rectTransform,Mathf.Repeat(400+time*36+bird*29,1560)-100+sign*4,202+bird*7+18*Mathf.Sin(time+bird));
                wings[i].rectTransform.localRotation=Quaternion.Euler(0,0,sign*(13+19*Mathf.Sin(time*6+bird)));
            }
            if(arena==0) for(int i=0;i<grass.Length;i++)
            {
                var blade=grass[i].rectTransform;
                At(blade,14+(i*193)%1280+offset*1.35f,541);
                blade.localRotation=Quaternion.Euler(0,0,20+16*Mathf.Sin(i+time*3));
            }
            for(int i=0;i<flecks.Length;i++)
            {
                float x=Mathf.Repeat(i*137+time*(arena==1 ? 240 : 25+i)+offset*1.65f,1320)-20;
                float y=Mathf.Repeat(i*87+time*(arena==2 ? 46+i : arena==3 ? -72 : -22),600);
                if (arena==1) y=390+y*.3f;
                if (arena==3)
                {
                    y=395-Mathf.Repeat(time*(35+i)+i*49,224);
                    x=(i%2==0 ? 69 : 1211)+offset+(i%23-11)*2+Mathf.Sin(time*2+i)*(410-y)*.15f;
                }
                var r=flecks[i].rectTransform;
                At(r,x,y);
                r.sizeDelta=new Vector2(arena==1 ? 68 : 6+i%6,6+i%5);
            }
            float intensity=.055f+.025f*Mathf.Sin(time*2);
            if (arena==4)
            {
                storm-=dt;
                if(storm<0) { storm=7; audio.Play(Cue.Thunder); }
                if(storm>6.7f && flash) intensity=(storm-6.7f)*3;
            }
            light.color=Alpha(Paper,intensity);
        }
    }
}
