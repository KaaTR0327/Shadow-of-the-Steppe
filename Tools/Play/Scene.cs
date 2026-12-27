// Desktop host for the existing Steppe scripts. Only compiled by Play.csproj.
using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using UnityEngine;
using UnityEngine.SceneManagement;
using Steppe;
using Media=System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Steppe
{
    // Collision resolution on desktop uses the combat model directly.
    public sealed class FighterBody : Component
    {
        public CharacterData character;
        public Box hitbox,hurtbox;
        public void Sync(FighterController f)
        {
            hurtbox=f.Hurtbox;
            hitbox=f.Active ? f.Hitbox : default;
        }
    }
    public sealed partial class GameManager
    {
        public RectTransform Viewport=>root;
        public float Fade=>curtain.alpha;
        public BattleManager Battle=>match;
        public void Blur()=>OnApplicationFocus(false);
        public void Frame()=>Update();
        public void RenderFrame()=>LateUpdate();
        public void Tick()=>FixedUpdate();
        public static GameManager Open(string name)
        {
            AudioSource.StopLoop();
            var go=new GameObject(name){scene=new Scene{name=name}};
            var game=go.AddComponent<GameManager>();
            game.Start();
            return game;
        }
    }
}

namespace UnityEngine.SceneManagement
{
    public struct Scene { public string name; }
    public static class SceneManager
    {
        public static string Next;
        public static void LoadScene(string scene)=>Next=scene;
    }
}

namespace UnityEngine
{
    public class Object
    {
        bool destroyed;
        public static implicit operator bool(Object o)=>o!=null && !o.destroyed;
        public static void Destroy(GameObject go)
        {
            if(!go) return;
            go.destroyed=true;
            go.transform.SetParent(null,false);
        }
        // Resources creates a new actor for each request.
        public static GameObject Instantiate(GameObject value)=>value;
    }
    public class Component:Object
    {
        public GameObject gameObject;
        public RectTransform transform=>gameObject.transform;
    }
    public class MonoBehaviour:Component {}
    public class ScriptableObject:Object {}
    public class GameObject:Object
    {
        readonly Dictionary<Type,Component> map=new();
        public RectTransform transform;
        public Scene scene;
        public readonly string name;
        public UI.Graphic visual;
        public GameObject():this("Object") {}
        public GameObject(string name,params Type[] types)
        {
            this.name=name;
            transform=AddComponent<RectTransform>();
            foreach(var type in types)
                if(type!=typeof(RectTransform)) Attach((Component)Activator.CreateInstance(type));
        }
        void Attach(Component v)
        {
            v.gameObject=this;
            map[v.GetType()]=v;
            if(v is UI.Graphic graphic) visual=graphic;
        }
        public T AddComponent<T>() where T:Component,new()
        {
            var v=new T();
            Attach(v);
            return v;
        }
        public T GetComponent<T>() where T:Component=>(T)map[typeof(T)];
    }
    public class Transform:Component
    {
        public Transform Parent;
        public readonly List<RectTransform> Children=new();
        public Vector3 localPosition,localScale=Vector3.one;
        public Quaternion localRotation;
        public void SetParent(Transform t,bool world)
        {
            Parent?.Children.Remove((RectTransform)this);
            Parent=t;
            t?.Children.Add((RectTransform)this);
        }
        public void SetSiblingIndex(int i)
        {
            var list=Parent.Children;
            list.Remove((RectTransform)this);
            list.Insert(i,(RectTransform)this);
        }
        public void SetAsLastSibling()=>SetSiblingIndex(Parent.Children.Count-1);
        public int GetSiblingIndex()=>Parent.Children.IndexOf((RectTransform)this);
    }
    public class RectTransform:Transform
    {
        public Vector2 anchoredPosition,sizeDelta,pivot=new(.5f,.5f),anchorMin,anchorMax;
        public float Left=>anchoredPosition.x-pivot.x*sizeDelta.x;
        public float Top=>-anchoredPosition.y-(1-pivot.y)*sizeDelta.y;
    }
    public record struct Vector2(float x,float y)
    {
        public static Vector2 zero=>new();
        public static Vector2 up=>new(0,1);
        public static Vector2 operator*(Vector2 a,float f)=>new(a.x*f,a.y*f);
        public static Vector2 operator+(Vector2 a,Vector2 b)=>new(a.x+b.x,a.y+b.y);
    }
    public record struct Vector3(float x,float y,float z)
    {
        public static Vector3 one=>new(1,1,1);
        public static Vector3 operator*(Vector3 a,float f)=>new(a.x*f,a.y*f,a.z*f);
    }
    public record struct Color(byte R,byte G,byte B,float a)
    {
        public static Color black=>new(0,0,0,1);
        public static Color white=>new(255,255,255,1);
        public static Color clear=>default;
    }
    public static class ColorUtility
    {
        public static bool TryParseHtmlString(string text,out Color color)
        {
            var c=(Media.Color)Media.ColorConverter.ConvertFromString(text);
            color=new(c.R,c.G,c.B,1);
            return true;
        }
    }
    public record struct Quaternion(float Angle)
    {
        public static Quaternion Euler(float x,float y,float z)=>new(-z);
    }
    public record struct Rect(float x,float y,float w,float h);
    public static class RectTransformUtility
    {
        public static bool RectangleContainsScreenPoint(RectTransform r,Vector2 p,Camera camera)=>
            p.x>=r.Left && p.x<=r.Left+r.sizeDelta.x && p.y>=r.Top && p.y<=r.Top+r.sizeDelta.y;
    }
    public class Canvas:Component { public RenderMode renderMode; }
    public enum RenderMode { ScreenSpaceOverlay }
    public class CanvasGroup:Component { public float alpha; }
    public class Camera:Component
    {
        public string tag;
        public CameraClearFlags clearFlags;
        public Color backgroundColor;
        public bool orthographic;
        public float orthographicSize;
    }
    public enum CameraClearFlags { SolidColor }
    public class Texture:Object { public BitmapSource Image; }
    public class Texture2D:Texture { public static Texture2D whiteTexture=new(); }
    public class Font:Object
    {
        public string Name="DejaVu Sans";
        public static Font CreateDynamicFontFromOSFont(string[] names,int size)=>new(){Name=names[0]};
    }
    public class CreateAssetMenuAttribute:Attribute { public string menuName; }
    public enum RuntimeInitializeLoadType { SubsystemRegistration }
    public class RuntimeInitializeOnLoadMethodAttribute:Attribute
    {
        public RuntimeInitializeLoadType Mode;
        public RuntimeInitializeOnLoadMethodAttribute(RuntimeInitializeLoadType mode)=>Mode=mode;
    }
    public static class Time
    {
        public static float unscaledDeltaTime,time,fixedDeltaTime;
        public static double timeAsDouble,fixedTimeAsDouble;
    }
    public static class Application
    {
        public static string persistentDataPath=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Steppe Studio","Steppe Desktop");
        public static bool isEditor;
        public static int targetFrameRate;
        public static void Quit()=>System.Windows.Application.Current.Shutdown();
    }
    public static class Screen { public static bool fullScreen; }
    public static class Debug { public static void LogWarning(object message)=>System.Diagnostics.Trace.WriteLine(message); }
    public static class Resources
    {
        static readonly Dictionary<string,Texture2D> images=new();
        public static T Load<T>(string path) where T:Object,new()
        {
            if(typeof(T)==typeof(GameObject))
            {
                var actor=new GameObject(path);
                actor.AddComponent<FighterBody>().character=new CharacterData{
                    stats=FighterStats.Defaults().Single(f=>path=="Actors/"+f.id)
                };
                return (T)(Object)actor;
            }
            if(typeof(T)==typeof(Texture2D))
            {
                if (!images.TryGetValue(path,out var texture))
                {
                    string file=Path.Combine(AppContext.BaseDirectory,Path.GetFileName(path)+".png");
                    BitmapSource image=new BitmapImage(new Uri(file));
                    if (path.StartsWith("Art/Hero",StringComparison.Ordinal))
                    {
                        var format=System.Windows.Media.PixelFormats.Bgra32;
                        var source=new FormatConvertedBitmap(image,format,null,0);
                        int w=source.PixelWidth,h=source.PixelHeight;
                        var pixels=new byte[w*h*4];
                        source.CopyPixels(pixels,w*4,0);
                        for(int i=3;i<pixels.Length;i+=4) pixels[i]=HeroAtlas.Coverage(pixels[i]);
                        image=BitmapSource.Create(w,h,96,96,format,null,pixels,w*4);
                    }
                    image.Freeze();
                    images[path]=texture=new Texture2D{Image=image};
                }
                return (T)(Object)texture;
            }
            if(typeof(T)==typeof(AudioClip)) return null;
            return new T();
        }
    }
    public static class Random
    {
        public static float Range(float min,float max)=>min+System.Random.Shared.NextSingle()*(max-min);
        public static Vector2 insideUnitCircle=>new(Range(-1,1),Range(-1,1));
    }
    public static class Mathf
    {
        public const float PI=MathF.PI,Rad2Deg=180/PI;
        public static float Clamp01(float v)=>Math.Clamp(v,0,1);
        public static float Clamp(float v,float lo,float hi)=>Math.Clamp(v,lo,hi);
        public static float Sin(float v)=>MathF.Sin(v);
        public static float Cos(float v)=>MathF.Cos(v);
        public static float Max(float a,float b)=>Math.Max(a,b);
        public static int Min(int a,int b)=>Math.Min(a,b);
        public static float Exp(float v)=>MathF.Exp(v);
        public static float Lerp(float a,float b,float t)=>a+(b-a)*Clamp01(t);
        public static float MoveTowards(float a,float b,float t)=>a+Clamp(b-a,-t,t);
        public static float Repeat(float a,float b)=>a-b*MathF.Floor(a/b);
    }
    public static class JsonUtility
    {
        static readonly JsonSerializerOptions json=new(){IncludeFields=true,IgnoreReadOnlyProperties=true,WriteIndented=true};
        public static string ToJson(object o,bool pretty)=>JsonSerializer.Serialize(o,json);
        public static T FromJson<T>(string s)
        {
            try {return JsonSerializer.Deserialize<T>(s,json);}
            catch(JsonException e){throw new FormatException("Invalid save",e);}
        }
    }
}
namespace UnityEngine.UI
{
    public class Graphic:Component
    {
        public bool raycastTarget,enabled=true;
        public Color color;
        public RectTransform rectTransform=>transform;
    }
    public class RawImage:Graphic { public Texture texture; public Rect uvRect=new(0,0,1,1); }
    public class CanvasScaler:Component
    {
        public enum ScaleMode { ScaleWithScreenSize }
        public enum ScreenMatchMode { Expand }
        public ScaleMode uiScaleMode;
        public ScreenMatchMode screenMatchMode;
        public Vector2 referenceResolution;
    }
    public class RectMask2D:Component {}
}
namespace TMPro
{
    public class TMP_FontAsset:UnityEngine.Object
    {
        public string Name;
        public static TMP_FontAsset CreateFontAsset(Font f)=>new(){Name=f.Name};
    }
    public class TMP_Text:UnityEngine.UI.Graphic
    {
        public TMP_FontAsset font;
        public string text;
        public float fontSize,fontSizeMin,fontSizeMax,lineSpacing;
        public TextAlignmentOptions alignment;
        public TextWrappingModes textWrappingMode;
        public bool enableAutoSizing;
        public Media.FormattedText Cached;
        public Color Last;
    }
    public class TextMeshProUGUI:TMP_Text {}
    public enum TextAlignmentOptions { Center,Left }
    public enum TextWrappingModes { Normal,NoWrap }
}
