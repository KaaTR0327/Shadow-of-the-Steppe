using C=System.Drawing.Color;
using static System.MathF;

static partial class Art
{
    // 4 charge, 7 impact and 5 dissipating cels. Local origin is the fighter's feet.
    static void Spells(bool ultimate=false)
    {
        for(int id=0;id<Ids.Length;id++)
        {
            Begin(2048,1536);
            for(int frame=0;frame<16;frame++)
            {
                var state=g.Save();
                g.TranslateTransform(frame%4*512+64,frame/4*384+331);
                g.SetClip(new Rectangle(-62,-329,508,380));
                if (ultimate) Ultimate(id,frame);
                else Spell(id,frame);
                g.Restore(state);
            }
            Save((ultimate ? "Ultimate" : "Cast")+Ids[id]);
        }
    }

    static void Rune(C c,float x,float y,float radius,float phase,int rays)
    {
        using var rim=new Pen(c,2);
        g.DrawEllipse(rim,x-radius,y-radius,2*radius,2*radius);
        for(int j=0;j<rays;j++)
        {
            float a=phase+Tau*j/rays;
            float u=Cos(a),v=Sin(a);
            float px=x+radius*u,py=y+radius*v;
            Fill(c,px-5*v,py+5*u,px+11*u,py+11*v,px+5*v,py-5*u,px-12*u,py-12*v);
            Line(C.White,1.3f,px-6*u,py-6*v,px+6*u,py+6*v);
        }
    }

    static void Ray(C color,params float[] pts)
    {
        Line(Fade(color,42),25,pts);
        Line(Fade(color,100),14,pts);
        Line(color,7,pts);
        Line(C.White,2.7f,pts);
    }

    static void Spell(int id,int frame)
    {
        var a=IdColor[id];
        float t=(frame-4)/11f;
        var noise=new Random(486+frame/2);
        if(frame<4)
        {
            float r=18+frame*9;
            Glow(Fade(a,200),42,-133,r*2);
            Rune(a,42,-133,r,frame*.34f,6);
            for(int j=0;j<12;j++)
            {
                float angle=j*Tau/12+frame*.08f;
                float q=88-12*frame;
                Line(a,2,42+Cos(angle)*q,-133+Sin(angle)*q,42+Cos(angle)*(q+13),-133+Sin(angle)*(q+13));
            }
            return;
        }

        // A distinct silhouette for each power, including during hit stop.
        float cx=224+t*70,cy=-125;
        switch(id)
        {
            case 0: // Eternal Sky: a lightning fork falls through a rotating solar seal.
                Glow(Fade(a,187),cx,cy,150);
                Rune(Fade(a,194),cx,cy,73+51*t,t*1.8f,12);
                Rune(Fade(Ice,157),cx,cy,57+51*t,-t,6);
                for(int j=0;j<4;j++)
                {
                    float x=cx+noise.Next(-37,38),y=-180+j*36;
                    Line(a,2.5f,x,y,x+45,y-19,x+50,y-11,x+93,y-53);
                }
                float dx=noise.Next(-25,26);
                Ray(a,cx+48,-322,cx+dx,-245,cx+23,-243,cx-19,-173,cx+20,-179,cx-41,-87,cx+dx,-99,cx-14,0);
                Ray(a,42,-147,122,-120,146,-150,cx-10,-125,300,-176,327,-152,398,-189);
                break;
            case 1: // Storm Slash: two opposing scimitars carve a cross in the air.
                for(int side=-1;side<=1;side+=2)
                {
                    var s=g.Save();
                    g.TranslateTransform(cx,cy);
                    g.RotateTransform(side*(32+t*27));
                    g.ScaleTransform(1,side);
                    for(int r=0;r<5;r++)
                    {
                        using var pen=new Pen(Fade(a,140-r*20),3);
                        g.DrawBezier(pen,-163,6+6*r,-60,-78+r*7,104,15,178,-46+r*7);
                    }
                    Fill(a,-171,16,-73,-20,85,-23,188,-61,88,-7,-76,-6);
                    Fill(C.White,-167,14,-64,-17,84,-20,184,-59,87,-15,-72,-11);
                    g.Restore(s);
                }
                Glow(Fade(Ice,228),cx,cy-12,62);
                break;
            case 2: // Earthquake: fissures split in sequence, throwing up basalt teeth.
                cy=-24;
                Glow(Fade(a,190),cx,-4,169);
                Ray(a,55,-3,106,-12,144,5,173,-13,259,2,288,-9,331,3,402,-4);
                for(int j=0;j<8;j++)
                {
                    float x=66+j*45;
                    float h=15+(66+37*Sin(j*2.2f))*Max(0,Sin(PI*(t*.92f+.4f-j*.049f)));
                    Fill(Ink,x-14,1,x-5,-h*.67f,x+18,-h,x+24,-h*.36f,x+19,2);
                    Fill(Hex("944723"),x-3,-6,x+18,-h,x+24,-h*.36f);
                    Line(a,3,x-12,-6,x-5,-h*.67f,x+18,-h,x+23,-h*.4f);
                    Glow(Fade(a,163),x,-6,38);
                    Fill(Steel,x+3,-h-21,x+18,-h-39,x+21,-h-25,x+13,-h-16);
                }
                break;
            case 3: // Sky Strike: comet spear with a star lattice travelling down its shaft.
                Glow(Fade(a,181),320,cy,96);
                for(int j=-2;j<=2;j++)
                {
                    float y=cy+j*21;
                    Line(Fade(a,171),3,36+t*100,y-6,118,y,349,cy);
                    Jewel(129+j*23+79*t,y,7,a);
                }
                Ray(a,67,cy,348,cy);
                Fill(Fade(a,216),286,cy-46,408,cy,286,cy+46,318,cy);
                Fill(Ice,304,cy-29,405,cy,304,cy+29,350,cy);
                Line(Silk[id],2,329,cy-8,387,cy,329,cy+8);
                for(int j=0;j<3;j++) {
                    float x=106+j*49+85*t;
                    Line(Ice,2,x,cy-54,x+21,cy,x,cy+54);
                }
                break;
            case 4: // Fire Tornado: tapered spirals with separate flame tips.
                Glow(Fade(a,189),cx,cy,162);
                for(int j=0;j<15;j++)
                {
                    float angle=j*2.4f+t*9;
                    float x=cx+Cos(angle)*87,h=167+Sin(angle*3)*83;
                    Fill(Fade(Hex("ED3210"),151),cx,-4,x-21,-h*.72f,x+33,-h,x+12,-h*.67f,cx+21,-53);
                }
                for(int j=0;j<7;j++)
                {
                    float v=(j+t*4)%7/7,h=18+v*254,r=46+104*v;
                    float x=cx+23*Sin(j+t*8);
                    using var p=new Pen(a,12);
                    using var q=new Pen(Gold,5);
                    g.DrawBezier(p,x-r,-h+21,x-28,-h+79,x+r+19,-h-3,x+r,-h-33);
                    g.DrawBezier(q,x-r,-h+21,x-28,-h+79,x+r+19,-h-3,x+r,-h-33);
                }
                break;
            case 5: // Frozen Wind: faceted shards bloom out of the ground.
                Glow(Fade(a,201),cx,-67,179);
                for(int j=0;j<9;j++)
                {
                    float x=90+j*33,h=48+(1+Sin(j*2.8f))*66+48*t;
                    float u=x+22+(j-4)*11;
                    Fill(Fade(Hex("1947A0"),214),x-24,1,u,-h,x+23,-h*.34f,x+18,0);
                    Fill(Fade(a,224),x-5,-2,u,-h,x+23,-h*.34f);
                    Fill(Ice,x+8,-28,u,-h,x+17,-h*.35f);
                    Line(C.White,2,x-21,-1,u,-h);
                }
                for(int j=0;j<6;j++)
                {
                    float x=63+j*57+t*49,y=-134-53*Sin(j*4+t*5);
                    for(int k=0;k<3;k++)Line(Ice,2,x-Cos(k*PI/3)*12,y-Sin(k*PI/3)*12,x+Cos(k*PI/3)*12,y+Sin(k*PI/3)*12);
                }
                break;
            case 6: // Eclipse: crescent, contracting black sun and falling violet streamers.
                float radius=77-30*t;
                Glow(a,cx,cy,194);
                Ell(Ink,cx,cy,radius,radius);
                Ell(a,cx+8,cy,radius-9,radius-9);
                Ell(Ink,cx-6,cy-6,radius-5,radius-5);
                Rune(a,cx,cy,radius+13,t*2,9);
                for(int j=0;j<8;j++)
                {
                    var s=g.Save();
                    g.TranslateTransform(cx,cy);g.RotateTransform(j*45+t*141);
                    Fill(Ink,radius,0,117,-32,132,-75,99,-51,radius,5);
                    Line(a,2,radius,0,117,-32,132,-75);
                    g.Restore(s);
                }
                break;
        }
        for(int j=0;j<32;j++)
        {
            float angle=j*2.4f;
            float r=47+((18*j+159*t)%125),x=cx+Cos(angle)*r,y=cy+Sin(angle)*r*.74f;
            if(y>10) continue;
            Line(j%4==0 ? Ice:a,1+j%3,x,y,x+Cos(angle)*(6+j%17),y+Sin(angle)*11);
        }
    }
}
