using UnityEngine;

namespace Steppe
{
    public enum Cue { Step, Jump, Slash, Heavy, Clash, Block, Impact, Win, Navigate, Dash, Cast, Thunder }

    public sealed class AudioManager : MonoBehaviour
    {
        AudioSource music, effects, wind;
        // Reuse the generated clips across scene loads. Only mix levels change per player.
        static readonly AudioClip[] clips = new AudioClip[(int)Cue.Thunder+1];
        static readonly AudioClip[] ambience = new AudioClip[5];
        public bool HasMusic=>music && music.clip;
        float volume;
        int area;

        public void Init(int arena, float gain, float score)
        {
            effects=gameObject.AddComponent<AudioSource>();
            music=gameObject.AddComponent<AudioSource>();
            wind=gameObject.AddComponent<AudioSource>();
            wind.loop=music.loop=true;
            Mix(gain,score);
            music.clip=Resources.Load<AudioClip>("Music/Steppe");
            if (music.clip) music.Play();
            SelectArena(arena);
            for(int i=0;i<clips.Length;i++) if(!clips[i]) clips[i]=Synthesize(i,
                i==(int)Cue.Thunder ? 1.8f : i==(int)Cue.Win ? 1.25f : i==(int)Cue.Cast ? .65f : .24f);
        }

        public void SelectArena(int arena)
        {
            if (area==arena && wind.clip) return;
            area=arena;
            if (!ambience[area]) ambience[area]=Synthesize(-1,6);
            wind.clip=ambience[area];
            wind.Play();
        }

        public void Mix(float gain,float score)
        {
            volume=gain;
            wind.volume=.32f*gain;
            music.volume=.43f*score;
        }
        public void Play(Cue cue) => effects.PlayOneShot(clips[(int)cue],volume);

        // Short original noise envelopes and resonances. No external sound bank.
        AudioClip Synthesize(int id,float duration)
        {
            const int rate=24000;
            var samples=new float[(int)(rate*duration)];
            var random=new System.Random(41+id);
            float low=0, deep=0;
            for(int i=0;i<samples.Length;i++)
            {
                float t=(float)i/rate, u=t/duration, n=(float)random.NextDouble()*2-1;
                low+=.22f*(n-low);
                deep+=.045f*(low-deep);
                float decay=Mathf.Exp(-5*u);
                float ring=Mathf.Sin(14930*t)+.5f*Mathf.Sin(22676*t);
                float wave=Mathf.Sin(Mathf.PI*u);
                float v;
                switch((Cue)id)
                {
                    case Cue.Step: v=(low+deep)*decay*.45f; break;
                    case Cue.Jump: v=low*wave*wave*.44f; break;
                    case Cue.Slash: v=(n-low)*wave*wave*.35f; break;
                    case Cue.Heavy: v=(low+deep)*wave*.94f; break;
                    case Cue.Clash: v=(.31f*ring+.37f*n)*decay; break;
                    case Cue.Block: v=(.25f*ring+low)*decay; break;
                    case Cue.Impact: v=(Mathf.Sin((982-1240*t)*t)*.64f+low)*decay; break;
                    case Cue.Win: v=(Mathf.Sin(488*t)+Mathf.Sin(736*t)+deep)*.28f*decay; break;
                    case Cue.Navigate: v=(Mathf.Sin(3100*t)+n)*.2f*decay*decay; break;
                    case Cue.Dash: v=(low+deep)*wave*.68f; break;
                    case Cue.Cast: v=(low+.3f*Mathf.Sin(900*t+2200*t*t))*wave; break;
                    case Cue.Thunder: v=deep*3*decay; break;
                    default: v=(deep+(area==1 ? .26f*n : 0))*(.52f+.32f*Mathf.Sin(t*3+area))*Mathf.Clamp01(wave*10); break;
                }
                samples[i]=Mathf.Clamp(v,-.96f,.96f);
            }
            var clip=AudioClip.Create(id<0 ? "Wind" : ((Cue)id).ToString(),samples.Length,1,rate,false);
            clip.SetData(samples,0);
            return clip;
        }
    }
}
