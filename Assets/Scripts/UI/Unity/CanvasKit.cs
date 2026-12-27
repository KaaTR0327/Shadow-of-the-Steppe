using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Steppe
{
    public static class CanvasKit
    {
        public static readonly Color Ink = Hex("100D1B"), Gold = Hex("D4AF37"), Paper = Hex("F5E6C8");
        public static readonly Color Cyan = Hex("46EBEA"), Red = Hex("FF5139");
        static TMP_FontAsset face;
        public static Color Hex(string code) { ColorUtility.TryParseHtmlString("#"+code,out var c); return c; }
        public static Color Alpha(Color color, float alpha) { color.a = alpha; return color; }

        public static RectTransform Rect(Transform parent, string name, float x, float y, float width, float height)
        {
            var r = new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
            r.SetParent(parent,false);
            r.anchorMin = r.anchorMax = new Vector2(0,1);
            r.sizeDelta = new Vector2(width,height);
            At(r,x,y);
            return r;
        }
        public static void At(RectTransform r,float x,float y) => r.anchoredPosition = new Vector2(x,-y);

        public static RectTransform ScreenRoot(Transform parent)
        {
            var canvas = new GameObject("Canvas",typeof(Canvas)).GetComponent<Canvas>();
            canvas.transform.SetParent(parent,false);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scale = canvas.gameObject.AddComponent<CanvasScaler>();
            scale.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scale.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            scale.referenceResolution = new Vector2(1280,720);
            var viewport = Rect(canvas.transform,"16:9",0,0,1280,720);
            viewport.anchorMin = viewport.anchorMax = new Vector2(.5f,.5f);
            viewport.gameObject.AddComponent<RectMask2D>();
            return viewport;
        }

        public static RawImage Art(Transform p,string name,float x,float y,float w,float h, Color tint,Texture texture=null)
        {
            var view = Rect(p,name,x,y,w,h).gameObject.AddComponent<RawImage>();
            view.raycastTarget = false;
            view.texture = texture ? texture : Texture2D.whiteTexture;
            view.color = tint;
            return view;
        }

        public static TextMeshProUGUI Text(Transform p,string value,float x,float y,float w,int size, Color color,
            TextAlignmentOptions align=TextAlignmentOptions.Center)
        {
            if (!face)
            {
                var font = Resources.Load<Font>("Fonts/Steppe");
                if (!font) font = Font.CreateDynamicFontFromOSFont(new[]{"Arial","Segoe UI"},64);
                face = TMP_FontAsset.CreateFontAsset(font);
                if (!face) throw new System.InvalidOperationException("TMP font unavailable. Run Setup Game.");
            }
            var t = Rect(p,"Label",x,y,w,size*1.6f).gameObject.AddComponent<TextMeshProUGUI>();
            t.font = face;
            t.text = value;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.raycastTarget = false;
            return t;
        }
    }
}
