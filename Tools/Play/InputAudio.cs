using System;
using System.Linq;
using System.IO;
using System.Windows.Media;
using WKey=System.Windows.Input.Key;

namespace UnityEngine.InputSystem
{
    public enum Key
    {
        None,A,B,C,D,E,F,G,H,I,J,K,L,M,N,O,P,Q,R,S,T,U,V,W,X,Y,Z,
        Space,LeftArrow,RightArrow,UpArrow,DownArrow,Numpad1,Numpad2,Numpad3,Numpad4,
        Numpad5,Numpad6,Numpad7,Numpad8,Numpad9,Numpad0,Escape,Enter,NumpadEnter,
        D0,D1,D2,D3,D4,D5,D6,D7,D8,D9,LeftShift,RightShift,LeftCtrl,RightCtrl,LeftAlt,RightAlt,
        Tab,Back,Home,End,Delete,Insert,LeftMeta,RightMeta,OEM5
    }
    public class Control
    {
        public bool wasPressedThisFrame,isPressed;
        public Key keyCode;
        public Vector2 point;
        public Vector2 ReadValue()=>point;
    }
    public class Keyboard
    {
        public static readonly Keyboard current=new();
        public readonly Control[] allKeys=Enum.GetValues<Key>().Select(k=>new Control{keyCode=k}).ToArray();
        public Control this[Key key]=>allKeys[(int)key];
        public Control escapeKey=>this[Key.Escape];
        public Control pKey=>this[Key.P];
        public Control rKey=>this[Key.R];
        public Control wKey=>this[Key.W];
        public Control sKey=>this[Key.S];
        public Control upArrowKey=>this[Key.UpArrow];
        public Control downArrowKey=>this[Key.DownArrow];
        public Control enterKey=>this[Key.Enter];
        public Control numpadEnterKey=>this[Key.NumpadEnter];
        public void Change(WKey k,bool down)
        {
            var code=k switch {
                WKey.Return=>Key.Enter,
                WKey.Left=>Key.LeftArrow,WKey.Right=>Key.RightArrow,WKey.Up=>Key.UpArrow,WKey.Down=>Key.DownArrow,
                _=>Enum.TryParse<Key>(k.ToString(),true,out var parsed) ? parsed : Key.None
            };
            if(code==Key.None) return;
            var button=this[code];
            button.wasPressedThisFrame|=down && !button.isPressed;
            button.isPressed=down;
        }
        public void Clear(bool blur=false)
        {
            foreach(var button in allKeys)
            {
                button.wasPressedThisFrame=false;
                if(blur) button.isPressed=false;
            }
            Mouse.current.leftButton.wasPressedThisFrame=false;
            Mouse.current.rightButton.wasPressedThisFrame=false;
        }
    }
    public class Mouse
    {
        public static readonly Mouse current=new();
        public Control position=new(),leftButton=new(),rightButton=new();
    }
}

namespace UnityEngine
{
    public class AudioListener:Component {}
    public class AudioSource:Component
    {
        static MediaPlayer wind;
        static readonly MediaPlayer[] effects=new MediaPlayer[8];
        static int next;
        public static bool Muted;
        public bool loop;
        public AudioClip clip;
        float gain=1;
        public float volume
        {
            get=>gain;
            set { gain=value; if(loop && clip && wind!=null) wind.Volume=gain; }
        }
        public static void StopLoop(){wind?.Close();wind=null;}
        public void Play()
        {
            if(Muted || !clip) return;
            StopLoop();
            var player=wind=new MediaPlayer();
            player.Open(clip.File);
            player.Volume=gain;
            if(loop) player.MediaEnded+=(_,_)=>{player.Position=TimeSpan.Zero;player.Play();};
            player.Play();
        }
        public void PlayOneShot(AudioClip c,float scale)
        {
            if(Muted || scale==0) return;
            var player=effects[next++%effects.Length]??=new MediaPlayer();
            player.Open(c.File);
            player.Volume=scale*gain;
            player.Position=TimeSpan.Zero;
            player.Play();
        }
    }
    public class AudioClip:Object
    {
        public Uri File;
        int rate;
        public static AudioClip Create(string name,int samples,int channels,int rate,bool stream)=>new(){rate=rate};
        public bool SetData(float[] data,int offset)
        {
            if(AudioSource.Muted) return true;
            try
            {
                var folder=Path.Combine(Application.persistentDataPath,"Effects");
                Directory.CreateDirectory(folder);
                var pcm=Array.ConvertAll(data,x=>(short)(x*32767));
                // Use a stable cache name across runs for this generated clip.
                var key=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
                    System.Runtime.InteropServices.MemoryMarshal.AsBytes(pcm.AsSpan())));
                File=new Uri(Path.Combine(folder,key+".wav"));
                if(System.IO.File.Exists(File.LocalPath)) return true;
                using var w=new BinaryWriter(System.IO.File.Create(File.LocalPath));
                w.Write("RIFF"u8); w.Write(36+data.Length*2); w.Write("WAVEfmt "u8);
                w.Write(16); w.Write((short)1); w.Write((short)1); w.Write(rate);
                w.Write(rate*2); w.Write((short)2); w.Write((short)16);
                w.Write("data"u8); w.Write(data.Length*2);
                foreach(var s in pcm) w.Write(s);
                return true;
            }
            catch(IOException){AudioSource.Muted=true;return false;}
            catch(UnauthorizedAccessException){AudioSource.Muted=true;return false;}
        }
    }
}
