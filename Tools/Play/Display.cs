using System;
using System.Globalization;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using UnityEngine.UI;
using TMPro;
using C=UnityEngine.Color;
using TransformNode=UnityEngine.RectTransform;

namespace Steppe.Desktop;

sealed class Display:FrameworkElement
{
    readonly Dictionary<C,SolidColorBrush> colors=new();
    readonly Dictionary<(UnityEngine.Texture,UnityEngine.Rect),ImageBrush> textures=new();
    readonly Typeface typeface=new(new FontFamily(new Uri(AppContext.BaseDirectory),"./#DejaVu Sans, Segoe UI"),
        FontStyles.Normal,FontWeights.Normal,FontStretches.Normal);
    public GameManager Game;
    public double Zoom=>Math.Min(ActualWidth/1280,ActualHeight/720);

    public UnityEngine.Vector2 Position(Point p)=>new((float)((p.X-ActualWidth/2)/Zoom+640),
        (float)((p.Y-ActualHeight/2)/Zoom+360));

    SolidColorBrush Brush(C color)
    {
        color.a=Math.Clamp(MathF.Round(color.a*255),0,255);
        if(!colors.TryGetValue(color,out var brush))
        {
            brush=new SolidColorBrush(Color.FromArgb((byte)color.a,color.R,color.G,color.B));
            brush.Freeze();
            colors.Add(color,brush);
        }
        return brush;
    }
    ImageBrush Image(RawImage image)
    {
        var uv=image.uvRect;
        var key=(image.texture,uv);
        if(!textures.TryGetValue(key,out var brush))
        {
            brush=new ImageBrush(image.texture.Image){
                Viewbox=new Rect(Math.Min(uv.x,uv.x+uv.w),1-uv.y-uv.h,Math.Abs(uv.w),uv.h),
                ViewboxUnits=BrushMappingMode.RelativeToBoundingBox,
                Stretch=Stretch.Fill
            };
            if(uv.w<0) brush.RelativeTransform=new ScaleTransform(-1,1,.5,.5);
            brush.Freeze();
            textures.Add(key,brush);
        }
        return brush;
    }
    void Label(DrawingContext dc,TMP_Text t,Rect box)
    {
        if(string.IsNullOrEmpty(t.text)) return;
        var formatted=t.Cached;
        if(formatted==null || formatted.Text!=t.text || t.Last!=t.color)
        {
            var size=t.fontSize;
            formatted=new FormattedText(t.text,CultureInfo.InvariantCulture,FlowDirection.LeftToRight,
                typeface,size,Brush(t.color),1);
            if(t.textWrappingMode==TextWrappingModes.Normal) formatted.MaxTextWidth=box.Width;
            if(t.enableAutoSizing)
            {
                while((formatted.Width>box.Width || formatted.Height>box.Height) && size>t.fontSizeMin)
                    formatted.SetFontSize(--size);
            }
            if(t.lineSpacing>0) formatted.LineHeight=size*1.6;
            formatted.MaxTextWidth=Math.Max(box.Width,formatted.Width+1);
            formatted.TextAlignment=t.alignment==TextAlignmentOptions.Center?TextAlignment.Center:TextAlignment.Left;
            t.Cached=formatted;t.Last=t.color;
        }
        dc.DrawText(formatted,new Point(box.X+(box.Width-formatted.MaxTextWidth)/2,box.Y+(box.Height-formatted.Height)/2));
    }
    void Draw(DrawingContext dc,TransformNode node,double x,double y)
    {
        x+=node.Left; y+=node.Top;
        var g=node.gameObject.visual;
        if(g!=null && g.enabled && g.color.a>0 && node.sizeDelta.x>0 && node.sizeDelta.y>0)
        {
            var box=new Rect(x,y,node.sizeDelta.x,node.sizeDelta.y);
            double cx=x+box.Width*node.pivot.x,cy=y+box.Height*(1-node.pivot.y);
            int pushed=0;
            if(node.localRotation.Angle!=0){dc.PushTransform(new RotateTransform(node.localRotation.Angle,cx,cy));pushed++;}
            if(node.localScale.x!=1){dc.PushTransform(new ScaleTransform(node.localScale.x,node.localScale.y,cx,cy));pushed++;}
            if(g is TMP_Text text) Label(dc,text,box);
            if(g is RawImage image)
            {
                if(image.texture.Image==null) dc.DrawRectangle(Brush(g.color),null,box);
                else if(g.color.R==255 && g.color.G==255 && g.color.B==255)
                {
                    if(g.color.a<1) dc.PushOpacity(g.color.a);
                    dc.DrawRectangle(Image(image),null,box);
                    if(g.color.a<1) dc.Pop();
                }
                else
                {
                    dc.PushOpacityMask(Image(image));
                    dc.DrawRectangle(Brush(g.color),null,box);
                    dc.Pop();
                }
            }
            foreach(var child in node.Children) Draw(dc,child,x,y);
            while(pushed-->0) dc.Pop();
            return;
        }
        foreach(var child in node.Children) Draw(dc,child,x,y);
    }

    protected override void OnRender(DrawingContext dc)
    {
        dc.DrawRectangle(Brushes.Black,null,new Rect(RenderSize));
        var root=Game?.Viewport;
        if(root==null || Zoom<=0) return;
        var z=Zoom;
        dc.PushTransform(new MatrixTransform(z,0,0,z,(ActualWidth-1280*z)/2,(ActualHeight-720*z)/2));
        dc.PushClip(new RectangleGeometry(new Rect(0,0,1280,720)));
        if(Game.Fade<1) dc.PushOpacity(Game.Fade);
        foreach(var child in root.Children) Draw(dc,child,root.anchoredPosition.x,-root.anchoredPosition.y);
        if(Game.Fade<1) dc.Pop();
        dc.Pop(); dc.Pop();
    }
}
