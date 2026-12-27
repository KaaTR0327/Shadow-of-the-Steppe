using UnityEngine;
using UnityEngine.UI;

namespace Steppe
{
    // Pixel coordinates from the top left of the painted 1254px sheets.
    public sealed class HeroAtlas
    {
        const float Size=1254;
        readonly int faceX,faceY,lastRow;
        readonly float unit;
        readonly int[] floor;
        readonly bool spear;

        HeroAtlas(int x,int y,int cut,float scale,int[] soles,bool longSpear=false)
        {
            faceX=x; faceY=y; lastRow=cut; unit=scale; floor=soles; spear=longSpear;
        }

        static readonly System.Collections.Generic.Dictionary<string,HeroAtlas> Heroes=new System.Collections.Generic.Dictionary<string,HeroAtlas>
        {
            {"Temur",new HeroAtlas(163,48,930,.84f,new[]{302,303,303,302,545,611,612,613,910,908,908,909,1239,1237,1235,1237})},
            {"Boroo",new HeroAtlas(165,43,935,.79f,new[]{305,301,297,301,549,613,615,612,924,923,921,924,1244,1239,1236,1238})},
            {"Khangai",new HeroAtlas(180,44,924,.91f,new[]{305,305,305,305,555,614,614,613,914,913,916,921,1247,1241,1238,1239})},
            {"Suld",new HeroAtlas(173,67,936,.89f,new[]{304,304,304,302,571,616,612,611,918,917,911,917,1239,1235,1233,1234},true)},
            {"Gal",new HeroAtlas(174,42,918,.84f,new[]{309,307,307,306,566,611,612,612,913,913,910,914,1241,1238,1233,1240})},
            {"Tsas",new HeroAtlas(166,39,936,.80f,new[]{307,307,304,304,569,606,608,610,914,908,911,913,1247,1239,1233,1238})}
        };
        public static HeroAtlas Find(string id)=>Heroes.TryGetValue(id,out var hero) ? hero : null;

        // Treat faint matte as transparent when sampling the sheet. Keep soft edges.
        public static byte Coverage(byte alpha)=>alpha<=166 ? (byte)0 : alpha>=230 ? (byte)255 : (byte)((alpha-166)*4);

        public Rect Portrait(int side)=>new Rect((faceX-side*39)/Size,1-(faceY+39)/Size,side*78/Size,78/Size);

        public void Place(RawImage actor,int pose,int side,float x,float feet,float scale)
        {
            int col=pose%4,row=pose/4;
            int top=row==0 ? 0 : row==1 ? 313 : row==2 ? 627 : lastRow;
            int end=row==0 ? 313 : row==1 ? 627 : row==2 ? lastRow : 1254;
            int left=1254*col/4,right=1254*(col+1)/4;
            // The long spear crosses two of the usual cell boundaries.
            if(spear && row==3)
            {
                if(col==1) right=599;
                if(col==2) { left=599; right=926; }
                if(col==3) left=926;
            }
            float zoom=unit*scale;
            float pivot=pose==9 || pose==15 ? 117 : pose==10 ? 103 : pose==14 ? 136 : 156;
            actor.uvRect=new Rect((side>0 ? left : right)/Size,1-end/Size,side*(right-left)/Size,(end-top)/Size);
            actor.rectTransform.sizeDelta=new Vector2((right-left)*zoom,(end-top)*zoom);
            CanvasKit.At(actor.rectTransform,x+side*((left+right)*.5f-col*313.5f-pivot)*zoom,
                feet-(floor[pose]-(top+end)*.5f)*zoom);
        }
    }
}
