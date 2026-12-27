using C=System.Drawing.Color;
using static System.MathF;

static partial class Art
{
    static readonly C[] IdColor=Array.ConvertAll(new[]{"42F6EC","FF4155","FFB841","59FFBC","FF6121","88DEFF","C27AFF"},Hex);
    static readonly C[] Silk=Array.ConvertAll(new[]{"136979","8A1234","713524","146044","AD2511","305F9F","542777"},Hex);
    static readonly C Steel=Hex("373348"),Lit=Hex("81717C"),Ice=Hex("DDF9FF");
    static C Metal(int id)=>id is 1 or 5 or 6 ? Hex("BAC5DB") : Hex("E7AB58");

    static void Jewel(float x,float y,float size,C gem)
    {
        Fill(Gold,x-size,y,x,y-size,x+size,y,x,y+size);
        Fill(Ink,x-size*.8f,y,x,y-size*.8f,x+size*.8f,y,x,y+size*.8f);
        Fill(gem,x-size*.49f,y,x,y-size*.55f,x+size*.49f,y,x,y+size*.55f);
        Line(C.White,1,x-size*.28f,y,x,y-size*.36f);
    }

    // All guards rotate about their own joints, including during the flying kick.
    static void Greave(int id,float kx,float ky,float x,float y)
    {
        var s=g.Save();
        float d=Sqrt((kx-x)*(kx-x)+(ky-y)*(ky-y));
        g.TranslateTransform(kx,ky);
        g.RotateTransform(Atan2(kx-x,y-ky)*180/PI);
        Fill(Steel,-12,2,12,3,10,d-8,2,d-2,-7,d-9);
        Fill(Ink,-11,3,4,5,0,d-5,-9,d-10);
        Line(Metal(id),1.4f,-11,5,1,12,12,7,7,d-9,2,d-5);
        for(int i=0;i<3;i++)
        {
            float h=14+i*(d-18)/3;
            Line(i==1 ? Copper : Lit,1.4f,-9,h-3,0,h+2,9,h-1);
        }
        Fill(Ink,-14,-8,0,-15,15,-8,12,4,0,13,-11,6);
        Line(Metal(id),1.6f,-14,-8,0,-15,15,-8,12,4,0,13);
        Jewel(1,-2,6,IdColor[id]);
        g.Restore(s);
        Fill(Ink,x+10,y+4,x+26,y-5,x+32,y-12,x+30,y,x+19,y+7);
        Line(Metal(id),1.5f,x-8,y+9,x+16,y+10,x+29,y+1,x+32,y-10);
    }

    static void Gauntlet(int id,float ex,float ey,float hx,float hy)
    {
        var s=g.Save();
        float d=Sqrt((hx-ex)*(hx-ex)+(hy-ey)*(hy-ey));
        g.TranslateTransform(ex,ey);
        g.RotateTransform(Atan2(hy-ey,hx-ex)*180/PI);
        Fill(Ink,-5,-14,d-6,-8,d,6,1,12);
        Fill(Steel,-5,-13,d-8,-8,d-9,-3,6,-4);
        for(int i=0;i<4;i++)
        {
            float u=(d-12)*i*.25f;
            Line(i==0?Gold:Lit,1.4f,u,-11,u+5,-4,u+3,8);
        }
        Line(Metal(id),2,-4,-13,d-7,-9,d-9,7);
        Line(IdColor[id],1.6f,d*.4f,-5,d*.7f,-4);
        g.Restore(s);
    }

    static void Mantle(int id,float w)
    {
        var s=g.Save();
        if(id==2 || id==6)g.ScaleTransform(.82f,1);
        C dye=Silk[id],a=IdColor[id],rim=Metal(id);
        float hem=id==1?48:id==6?129:id==2?111:92;
        // Long divided tails, light underlining and an embroidered border.
        for(int i=0;i<4;i++)
        {
            float x=-168+i*21,y=hem+i*8+w*.55f-29;
            Fill(Ink,-17,1,-61,7,x,y,x+27,y-2,x+11,y+13,-54,72,-15,35);
            Fill(i%2==0 ? Shadow : Fade(dye,114),-26,8,x+14,y-4,x+52,y-7,-70,42);
            Line(Fade(rim,174),1.1f,x+9,y,x+43,y-9,-49,24+i*8);
        }
        Fill(Ink,-16,-8,-63,6,-110,33+w,-173,44+w,-125,49+w,-154,59+w,-97,57+w,-43,39,-12,30);
        Fill(dye,-15,-4,-59,8,-112,36+w,-162,44+w,-105,42+w,-56,26);
        Line(rim,1.3f,-43,24,-99,50+w,-142,53+w);
        for(int j=0;j<4;j++)
        {
            float x=-55-12*j,y=35+4*j+w*.6f;
            Line(rim,1.1f,x,y-4,x-9,y,x-2,y+3,x+3,y-2,x-3,y-1);
        }
        if(id is 2 or 5)
        {
            // Fur collar and its separate, tapered locks.
            C fur=id==2 ? Hex("976548") : Hex("A9BBD5");
            for(int j=0;j<10;j++)
            {
                float h=Sin(j*.65f)*8;
                Fill(Ink,-14,-8+j*3,-84+j*3,h-17+j*6,-51+j*3,h+6+j*5,-20,34);
                Fill(fur,-20,-5+j*3,-74+j*3,h-13+j*6,-43+j*3,h+4+j*5);
            }
        }
        else
        {
            for(int i=0;i<2;i++)
            {
                float dy=i*18,cy=w+dy;
                Fill(dye,-4,-8,-55,-23+dy,-115,-9+cy,-175,-22+cy,-146,-2+cy,-168,3+cy,-111,8+cy,-57,-7+dy,-14,9);
                Fill(i==0 ? a : Fade(a,138),-6,-10,-59,-24+dy,-112,-11+cy,-175,-22+cy,-145,-9+cy,-110,-5+cy,-57,-17+dy);
                Line(Fade(rim,216),1,-28,-4,-55,-12+dy,-108,cy,-144,-4+cy);
            }
        }
        g.Restore(s);
    }

    static void Mail(int id,float lean)
    {
        var rim=Metal(id);
        for(int i=-2;i<=2;i++)
        {
            float u=i*10-lean,v=i*14-lean,dy=82+Abs(i)*3;
            Fill(Ink,u-6,54,u+5,54,v+7,dy,v,dy+7,v-8,dy);
            Fill(i%2==0 ? Steel : Silk[id],u-4,57,u+3,57,v+4,dy-3,v,dy+1,v-5,dy-3);
            Line(rim,1.1f,u-5,57,v-7,dy,v,dy+5,v+6,dy);
            for(int j=0;j<3;j++)Line(Fade(rim,150),1,u-4+i*j,63+j*6,u+i*j,65+j*6,u+4+i*j,63+j*6);
        }
        Line(Silk[id],7,-31-lean,48,-3-lean,53,22-lean,48);
        Line(Gold,1,-32-lean,45,-6-lean,50,22-lean,45);
        Jewel(-lean,51,8,IdColor[id]);
        for(int j=-2;j<=2;j++)
        {
            float x=j*9;
            Fill(Steel,x-4,18,x+4,18,x+4-lean*.35f,33,x-lean*.35f,38,x-4-lean*.35f,33);
            Line(Copper,1,x-4,19,x-4-lean*.35f,33,x-lean*.35f,38);
        }
    }

    static void Shoulder(int id,float x,bool back)
    {
        var s=g.Save();
        g.TranslateTransform(x,8);
        if(back) g.ScaleTransform(-.76f,.78f);
        if(id is 2 or 6)g.ScaleTransform(1.25f,1.16f);
        C rim=Metal(id),a=IdColor[id];
        if(id is 3 or 4 or 5 or 6)
        {
            for(int i=0;i<3;i++)
            {
                float dx=-14-i*6,dy=-11+i*6;
                Fill(Ink,dx+12,dy-3,dx-22,dy-(id==6?23:13),dx-7,dy+6,dx+8,dy+11);
                Fill(Silk[id],dx+4,dy-2,dx-20,dy-11,dx-6,dy+1);
                Line(a,1.4f,dx-20,dy-11,dx-6,dy+2);
            }
        }
        for(int j=3;j>=0;j--)
        {
            float y=j*6;
            Fill(Ink,-24,y-5,-8,y-11,17,y-5,15,y+5,-7,y+10,-29,y+6);
            Fill(j==0?Steel:Shadow,-23,y-4,-11,y-9,15,y-4,10,y+1,-11,y+5,-27,y+3);
            Line(j==0?Gold:rim,1.6f,-27,y+5,-10,y+8,15,y+3);
            for(int i=0;i<4;i++)Ell(Gold,-19+i*9,y+3-Abs(i-1),1.15f,1.15f);
        }
        Fill(Ink,-27,2,-21,-10,-4,-17,13,-12,21,0,0,10);
        Fill(Steel,-23,0,-17,-8,-4,-14,13,-9,4,-7);
        Line(rim,2,-27,2,-21,-10,-4,-17,13,-12,21,0,0,10,-27,2);
        Jewel(-4,-3,9,a);
        g.Restore(s);
    }

    static void Helmet(int id,float w)
    {
        var a=IdColor[id];var rim=Metal(id);
        // Shape language per warrior: horsehair, ribbons, horns, wings, flames, ice and eclipse.
        if(id==0 || id==1)
        {
            var s=g.Save();
            if(id==1){g.TranslateTransform(1,-64);g.RotateTransform(-22);g.TranslateTransform(-1,64);}
            float h=w*.3f;
            using var p=new System.Drawing.Drawing2D.GraphicsPath();
            p.AddBezier(4,-58,0,-121,-65,-58,-112,-92+h);
            p.AddBezier(-112,-92+h,-94,-62,-63,-62,-48,-72);
            p.AddBezier(-48,-72,-66,-56,-21,-82,1,-57);
            using var brush=new SolidBrush(Silk[id]);
            g.FillPath(brush,p);
            for(int i=0;i<6;i++){
                using var pen=new Pen(i==0 ? Ice : i<3?a:Fade(a,158),2.2f);
                g.DrawBezier(pen,1,-61,-14,-108+i*4,-62,-59+i*3,-106+i*5,-87+h+i*3);
            }
            g.Restore(s);
        }
        if(id is 2 or 6)
        {
            for(int sign=-1;sign<=1;sign+=2)
            {
                var s=g.Save();
                g.ScaleTransform(sign,1);
                float tip=id==2?-61:-97;
                Fill(Ink,8,-56,32,-59,46,-70,50,tip,54,-47,39,-34,18,-32);
                Fill(Steel,14,-51,34,-54,46,-66,50,tip,44,-43,31,-39);
                Line(rim,2,18,-45,33,-49,47,-63,50,tip);
                Line(a,2,35,-55,43,-44);
                g.Restore(s);
            }
        }
        if(id is 3 or 4 or 5 or 6)
        {
            for(int j=-2;j<=2;j++)
            {
                float x=j*8,top=-105+Abs(j)*14;
                float end=id==3 ? -46+j*10 : id==4 ? -27+j*14 : j*18;
                Fill(Ink,x-8,-48,end,top,x+8,-50);
                Fill(Silk[id],x-6,-51,end,top+2,x+5,-50);
                Fill(a,x,-56,end,top+1,x+5,-49);
                Line(Fade(Ice,186),1,x+2,-53,end,top+1);
            }
        }
        Ell(Ink,3,-32,23,27);
        Fill(Ink,-24,-34,-14,-53,1,-67,19,-51,28,-37,35,-31,24,-24,21,-7,7,-1,-28,-8,-38,2);
        for(int i=0;i<3;i++)
        {
            float y=-30+i*10;
            Fill(Steel,-23,y,-9,y,-13,y+14,-34,y+18);
            Line(rim,1.2f,-29,y+5,-12,y+3,-13,y+10,-31,y+13);
            Ell(Gold,-21,y+7,1.2f,1.2f);
        }
        Fill(Steel,-22,-36,-12,-51,1,-63,14,-49,20,-38,-6,-35);
        for(int i=-2;i<=2;i++)
            Line(i==1?Gold:Lit,1.5f,1,-61,i*7,-48,i*10,-36);
        Fill(Silk[id],-26,-39,24,-42,30,-33,-28,-30);
        Line(rim,1.6f,-25,-39,20,-42,30,-36);
        Line(Gold,2,-28,-30,8,-35,33,-33);
        for(int j=-2;j<=2;j++) Ell(Gold,j*8,-36-j*.8f,1,1);
        Ell(Ink,1,-64,7,6);
        Jewel(1,-65,6,a);
        Jewel(9,-39,7,a);
        Fill(Steel,-10,-27,-1,-32,2,-18,-3,-8,-14,-4);
        Line(rim,1.5f,-1,-31,0,-18,-9,-6);
        Fill(Shadow,4,-20,16,-24,26,-20,22,-5,14,-3,6,-9);
        Line(rim,1.4f,4,-20,15,-22,26,-19,21,-7,15,-4);
        for(int j=0;j<3;j++)Line(Lit,1.3f,9+j*4,-17,10+j*4,-11);
        Glow(Fade(a,182),16,-27,16);
        Fill(a,5,-29,26,-31,18,-25,11,-25);
        Line(Ice,1.4f,11,-28,19,-28);
    }
}
