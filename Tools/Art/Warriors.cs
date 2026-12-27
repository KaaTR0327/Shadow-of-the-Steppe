using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using C=System.Drawing.Color;
using V=System.Drawing.PointF;
using static System.MathF;

// Draw original vector animation cels in a local 512 x 336 coordinate space.
static partial class Art
{
    const string Folder="Assets/Resources/Art/";
    static readonly string[] Ids={"Temur","Boroo","Khangai","Suld","Gal","Tsas","KharSuld"};
    static Graphics g;
    static Bitmap canvas;
    static C Ink=Hex("080810"),Shadow=Hex("1D162A"),Copper=Hex("B97343"),Gold=Hex("FBC371");
    static C Hex(string rgb)=>ColorTranslator.FromHtml("#"+rgb);
    static C Fade(C c,int a)=>C.FromArgb(a,c);
    static void Begin(int w,int h)
    {
        canvas=new Bitmap(w,h);
        g=Graphics.FromImage(canvas);
        g.SmoothingMode=SmoothingMode.AntiAlias;
        g.PixelOffsetMode=PixelOffsetMode.HighQuality;
    }
    static void Save(string file)
    {
        g.Dispose();
        canvas.Save(Folder+file+".png",ImageFormat.Png);
        canvas.Dispose();
    }
    static V[] Points(float[] coords)
    {
        var points=new V[coords.Length/2];
        for(int n=0;n<points.Length;n++) points[n]=new V(coords[n*2],coords[n*2+1]);
        return points;
    }
    static void Fill(C color,params float[] xy)
    {
        using var brush=new SolidBrush(color);
        g.FillPolygon(brush,Points(xy));
    }
    static void Line(C color,float width,params float[] xy)
    {
        using var pen=new Pen(color,width){LineJoin=LineJoin.Round,StartCap=LineCap.Round,EndCap=LineCap.Round};
        g.DrawLines(pen,Points(xy));
    }
    static void Ell(C color,float x,float y,float rx,float ry)
    {
        using var brush=new SolidBrush(color);
        g.FillEllipse(brush,x-rx,y-ry,2*rx,2*ry);
    }
    static void Glow(C c,float x,float y,float radius)
    {
        using var p=new GraphicsPath();
        p.AddEllipse(x-radius,y-radius,2*radius,2*radius);
        using var brush=new PathGradientBrush(p){CenterColor=c,SurroundColors=new[]{Fade(c,0)}};
        g.FillPath(brush,p);
    }
    enum LayerKind { Warrior, Armor, Weapon }
    static void Main(string[] args)
    {
        Directory.CreateDirectory(Folder);
        if(args.Contains("--spells")) { Spells(); return; }
        if(args.Contains("--ultimates")) { Spells(true); return; }
        bool overlaysOnly=args.Contains("--overlays");
        foreach(var layer in Enum.GetValues<LayerKind>())
        for(int id=0;id<Ids.Length;id++)
        {
            if (overlaysOnly && layer==LayerKind.Warrior) continue;
            if (layer!=LayerKind.Warrior && id==6) continue;
            Begin(2048,1344);
            for(int pose=0;pose<16;pose++)
            {
                var state=g.Save();
                g.TranslateTransform(512*(pose%4)+200,336*(pose/4)+290);
                g.SetClip(new Rectangle(-199,-289,510,334));
                Warrior(id,pose,layer);
                g.Restore(state);
            }
            Save((layer==LayerKind.Warrior ? "" : layer.ToString())+Ids[id]);
        }
        if (!overlaysOnly && !args.Contains("--fighters")) { Spells(); Spells(true); Stages(); }
    }

    static void Warrior(int id,int pose,LayerKind layer)
    {
        C accent=IdColor[id];
        bool low=pose is 5 or 10, jump=pose==4, guard=pose==6, hurt=pose==7;
        bool windup=pose==8, cut=pose==9, kick=pose==10, heavy=pose==11;
        bool win=pose==12, down=pose==13, dash=pose==14, magic=pose==15;
        int dir=pose==2 ? 1 : pose==3 ? -1 : 0;
        float bob=pose==1 ? 4 : 0;
        float drop=low?51:dash?29:hurt?10:bob;
        float lean=guard?9:hurt?-28:cut||heavy?28:dash?43:win?-9:7;
        if(down){g.TranslateTransform(0,-48);g.RotateTransform(-89);g.ScaleTransform(.8f,.92f);g.TranslateTransform(0,112);}
        if(id==2)g.ScaleTransform(1.18f,1.06f);
        if(id==1)g.ScaleTransform(.92f,1f);
        if(id==6)g.ScaleTransform(1.09f,1.055f);
        if(id==5)g.ScaleTransform(.92f,.98f);
        float waist=-99+drop;
        float chest=-152+drop;
        float x=guard?45:windup?-52:cut||heavy||magic?72:win?31:dash?42:25;
        float y=guard?33:windup?-12:cut?19:heavy?49:win?-16:magic?0:33;
        float rotation=guard?-76:windup?-156:cut?7:heavy?25:win?-22:dash?13:magic?-6:-48;
        float offX=54,offY=5,offAngle=cut?-38:-72;
        if(!guard && !cut && !heavy && !win && !windup && !low && !dash)
        {
            if(id==1){offX=42;offAngle=-34;rotation=17;}
            if(id==2){x=43;rotation=-64;}
            if(id==3){rotation=-28;x=32;}
            if(id==5){offAngle=-62;rotation=-18;}
        }
        if(magic)
        {
            // Separate silhouettes for the impact frame of each cast.
            (x,y,rotation)=id switch {
                0 => (66,-18,-46), 1 => (72,40,-35), 2 => (48,57,38),
                3 => (88,12,-3), 4 => (68,28,-62), 5 => (76,18,9), _ => (60,16,-56)
            };
            offX=58;offY=-10;offAngle=id==1 ? 40 : -42;
        }
        if(low && !kick) rotation=-32;
        // Transparent trim uses the same joint transforms and cell layout as the base layer.
        if (layer!=LayerKind.Warrior)
        {
            g.TranslateTransform(lean,chest);
            if (layer==LayerKind.Armor)
            {
                Line(C.White,3,-26,-32,2,-37,29,-34);
                Line(C.White,2,-18,-27,-24,-10,-16,-13);
                Line(C.White,2,-7,-57,2,-64,9,-56,2,-49,-7,-57);
                Fill(C.White,2,-61,6,-56,2,-52,-3,-56);
                for(int j=-2;j<=2;j++)
                {
                    float k=j*9-lean;
                    Line(C.White,2,k,58,k+j*2,68,k+j*3-4,74,k+j*3,78,k+j*3+4,74,k+j*2,68);
                }
                Line(C.White,2,-40-lean,82,-14-lean,74,33-lean,85);
                Line(C.White,3,-20-lean,50,18-lean,51);
                Line(C.White,2,-40,7,-31,-4,-14,-2,-1,8,-21,6,-36,12);
            }
            else
            {
                if (id is 1 or 5) Edge(id,offX,offY,offAngle);
                Edge(id,x,y,rotation);
            }
            return;
        }
        void Leg(int sign)
        {
            bool back=sign<0;
            float knee=sign*(low?55:40)+14+dir*9;
            float heel=sign*(low?68:54-dir*26);
            float ky=-61+drop*.56f, fy=-12;
            if(jump){heel=back?-73:31;fy=back?-63:-44; ky=back?-50:-111;}
            if(dir*sign==-1)fy-=14;
            if(kick&&!back){knee=65;ky=-46;heel=135;fy=-32;}
            if(dash){heel=back?-99:67; knee=back?-54:80;}
            Line(Ink,27,0,waist,knee,ky,heel,fy);
            Line(Shadow,6,-3,waist,knee-4,ky-5,heel-5,fy);
            Line(Ink,12,heel-6,fy+5,heel+21,fy+5,heel+28,fy-1);
            Line(Copper,1.8f,heel-7,fy+9,heel+20,fy+9,heel+29,fy);
            Ell(Ink,knee,ky,16,14);
            Line(Copper,1.7f,knee-10,ky-6,knee,ky-9,knee+12,ky-6);
            Line(Shadow,6,heel+5,fy-11,heel+18,fy+1);
            Greave(id,knee,ky,heel,fy);
        }
        Leg(-1); Leg(1);
        var state=g.Save();
        g.TranslateTransform(lean,chest);
        // Wind-swept cloak. Alternate scalloped fabric and narrow tails.
        if(down)g.ScaleTransform(.6f,1);
        float wave=(pose%2==0?0:10)+(dash?-26:0);
        Mantle(id,wave);
        if(down)g.ScaleTransform(1/.6f,1);
        // Lamellar cuirass, flared skirt, individual rows of metal studs.
        Fill(Ink,-25,-8,22,-9,31,6,18-lean,51,45-lean,93,-4-lean,82,-61-lean,95,-24-lean,46,-36,12);
        Fill(Shadow,-28,14,-7,24,-10-lean,46,-32-lean,40);
        for(int r=0;r<4;r++)
        {
            float yy=14+r*8, cx=-lean*r/5;
            Line(Shadow,2,cx-19,yy,cx,yy+4,cx+21,yy);
            for(int j=-2;j<=2;j++) Ell(j==2?Gold:Copper,cx+j*8,yy+3-Abs(j)*1.4f,1,1);
        }
        Line(Copper,6,-29-lean,51,18-lean,52);
        Fill(Gold,-lean-7,51,-lean,44,-lean+7,51,-lean,58);
        for(int i=-2;i<=2;i++)
            Line(Shadow,4,-lean+i*9,60,-lean+i*15,78+Abs(i)*4);
        Line(Copper,1.5f,-40-lean,82,-14-lean,74,33-lean,85);
        Mail(id,lean);
        Helmet(id,wave);
        Fill(accent,-24,-9,20,-13,21,-5,-7,2,-29,-1);
        void Arm(float hx,float hy,float elbow,float ey,bool back)
        {
            float shoulder=back ? 13 : -21;
            Line(Ink,20,shoulder,7,elbow,ey,hx,hy);
            Line(Shadow,4,shoulder,1,elbow,ey-5,hx,hy-6);
            Gauntlet(id,elbow,ey,hx,hy);
            Shoulder(id,shoulder,back);
            Ell(Ink,hx,hy,11,11);
            Line(Copper,1.4f,hx-6,hy-7,hx+2,hy-9,hx+7,hy-5);
        }
        Arm(offX,offY,47,26,true);
        if(id is 1 or 5) Blade(id,accent,offX,offY,offAngle);
        Arm(x,y,cut||heavy||magic ? 24 : -32,windup ? 7 : 39,false);
        Blade(id,accent,x,y,rotation);
        if(magic)Glow(Fade(accent,230),x,y,48);
        g.Restore(state);
    }
    static void Edge(int id,float x,float y,float angle)
    {
        var state=g.Save();
        g.TranslateTransform(x,y);
        g.RotateTransform(angle);
        Line(C.White,4,14,-14,14,14);
        if(id==2)
        {
            Line(C.White,4,68,-35,113,-41,108,-9,121,31,74,38);
            Line(C.White,2,78,-21,104,-25,97,-15,85,-13,78,-21);
            Glow(Fade(C.White,190),94,0,48);
        }
        else if(id==3)
        {
            Line(C.White,3,15,0,119,0,115,-15,170,0,115,15,119,0);
            Fill(C.White,123,-5,156,0,123,5,130,0);
            Glow(Fade(C.White,180),150,0,33);
        }
        else
        {
            int tip=id is 1 or 5 ? 94 : 123;
            Line(C.White,4,18,7,62,5,tip-9,-8,tip,-29);
            Line(C.White,2,19,-7,65,-7,tip-16,-17,tip,-29);
            for(int j=0;j<4;j++) Line(C.White,2,22+j*10,-2,26+j*10,2,30+j*10,-2);
            Glow(Fade(C.White,192),tip-7,-14,32);
        }
        g.Restore(state);
    }
    static void Blade(int id,C color,float x,float y,float angle)
    {
        var state=g.Save();
        g.TranslateTransform(x,y);
        g.RotateTransform(angle);
        int length=id==3?164:id==2?96:id==1||id==5?94:123;
        Glow(Fade(color,78),length-18,-5,42);
        Line(Ink,10,-22,0,length-15,0);
        Line(Copper,3,-23,-2,18,-2);
        Ell(Gold,-23,0,5,5);
        Line(Gold,5,14,-15,14,15);
        for(int i=0;i<5;i++) Line(Fade(Gold,185),1.5f,-16+i*5,-4,-12+i*5,4);
        Jewel(14,0,6,color);
        if(id==2)
        {
            Fill(Ink,68,-35,113,-41,108,-9,121,31,74,38,78,5);
            Line(color,4,68,-35,113,-41,108,-9,121,31,74,38);
            Fill(Hex("744425"),70,-33,109,-39,99,-28,77,-26);
            Fill(Copper,78,28,106,21,118,30,75,36);
            for(int j=-1;j<=1;j+=2) Line(Gold,1.5f,78,j*23,101,j*21,94,j*16,84,j*17);
            Jewel(93,0,14,color);
        }
        else if(id==3)
        {
            Line(Copper,3,12,-2,125,-2);
            Fill(Ink,115,-15,170,0,115,15,126,0);
            Line(color,3,115,-15,170,0,115,15);
            Fill(color,117,2,84,23,92,9,69,19,105,0);
            Fill(Hex("CFFFE3"),119,-11,168,0,130,0);
            Line(Gold,2,119,0,155,0);
            for(int j=0;j<6;j++)Line(Gold,1.5f,91+j*4,-3,92+j*4,4);
            Line(Hex("1E7961"),3,110,5,93,19,70,29,63,25);
        }
        else
        {
            int tip=length;
            if(id==4||id==6)
                for(int i=0;i<8;i++){
                    float bx=18+i*12;
                    Fill(Fade(color,206),bx,-4,bx-10,-24-i%3*7,bx+4,-15,bx+11,-30+i%3*5,bx+14,-4);
                    Fill(id==4 ? Gold : Hex("E9BCFF"),bx,-4,bx-4,-18,bx+12,-4);
                }
            if(id==5)for(int i=0;i<4;i++)Fill(Hex("BDEAFF"),22+i*13,-2,20+i*13,-17,33+i*13,-3);
            Fill(Ink,17,-7,65,-7,tip-16,-17,tip,-29,tip-8,-8,65,6,17,8);
            Line(color,4,18,7,62,5,tip-9,-8,tip,-29);
            Line(C.White,1.6f,25,7,63,4,tip-9,-9);
            Line(color,1,18,-7,66,-7,tip-16,-17,tip,-29);
            Fill(Hex("414057"),20,-5,64,-5,tip-17,-14,tip-4,-21,65,0,20,2);
            for(int j=0;j<3;j++)Line(Gold,1,24+j*8,-2,27+j*8,-5,30+j*8,-2,27+j*8,1,24+j*8,-2);
            Line(Fade(C.White,190),1.2f,65,-3,tip-15,-14);
        }
        g.Restore(state);
    }
}
