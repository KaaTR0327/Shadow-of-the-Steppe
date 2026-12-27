using System.Drawing.Drawing2D;
using C=System.Drawing.Color;
using static System.MathF;

static partial class Art
{
    static Random rng=new Random(73);
    static int R(int limit)=>rng.Next(limit);
    static void Layer()
    {
        Begin(1920,1080);
        g.ScaleTransform(1.5f,1.5f);
    }
    static void Stages()
    {
        for(int i=0;i<5;i++)
        {
            C night=Hex(new[]{"291635","482042","122547","25142F","0D102A"}[i]);
            C mid=Hex(new[]{"F3583D","E67A43","5796CA","CB4540","4352A2"}[i]);
            C rim=Hex(new[]{"FFC665","FFE096","E7FDFF","FF9F47","EDADF8"}[i]);
            C sun=Hex(i==2?"D4FDFF":i==4?"DAD1FF":"FFF3BF");
            Layer();
            using(var gradient=new LinearGradientBrush(new Rectangle(0,0,1280,720),night,rim,90f))
            {
                gradient.InterpolationColors=new ColorBlend(4){Colors=new[]{night,mid,rim,night},Positions=new[]{0f,.45f,.68f,1f}};
                g.FillRectangle(gradient,-1,-1,1282,722);
            }
            for(int star=0;star<200;star++) Ell(Fade(sun,50+R(140)),R(1280),R(190),.6f,.6f);
            int cx=i==2?810:690,cy=i==4?271:319, radius=i==2?95:146;
            Glow(Fade(rim,198),cx,cy,410);
            Glow(Fade(sun,145),cx,cy,radius+72);
            Ell(sun,cx,cy,radius,radius);
            using(var pen=new Pen(Fade(sun,100),.8f))
            {
                g.DrawEllipse(pen,cx-radius-13,cy-radius-13,2*radius+26,2*radius+26);
                if(i==4)for(int k=0;k<12;k++)g.DrawEllipse(pen,cx-158-k*6,cy-158-k*6,316+k*12,316+k*12);
            }
            for(int j=0;j<150;j++)
            {
                int x=R(1490)-100,y=100+R(290);
                Ell(Fade(rim,20+R(60)),x,y,30+R(170),.4f+R(23)*.1f);
            }
            for(int plane=0;plane<4;plane++)
            {
                int step=i==1 ? 12 : 5;
                float fine=0;
                var ridge=new List<float>{-5,725};
                for(int x=-5;x<=1290;x+=step)
                {
                    fine=.84f*fine+(R(25)-12)*.43f;
                    float y=365+plane*49+45*Cos(x*.006f+plane)+Sin(x*.014f-plane*3)*15;
                    if(i!=1) y+=fine+Sin(x*.027f)*13+Sin(x*.05f+plane)*4;
                    else y+=12*Sin(x*.009f);
                    ridge.Add(x);ridge.Add(y);
                }
                ridge.Add(1290);ridge.Add(725);
                Fill(Fade(plane<2?night:Ink,62+plane*15),ridge.ToArray());
                if(i==2)
                    for(int j=2;j<ridge.Count-18;j+=16)
                        Fill(Fade(sun,97),ridge[j],ridge[j+1],ridge[j+4],ridge[j+5]-1,ridge[j+12],ridge[j+13],ridge[j+6],ridge[j+7]+13);
            }
            if(i==2||i==4)
            {
                using var lake=new LinearGradientBrush(new Rectangle(0,460,1280,160),mid,night,90);
                g.FillRectangle(lake,0,460,1280,160);
                for(int j=0;j<900;j++)
                {
                    int x=R(1280),y=460+R(140);
                    Ell(Fade(sun,Abs(cx-x)<110 ? 110 : 40),x,y,1+R(21),.5f);
                }
            }
            Save("Sky"+i);
            Layer();
            for(int side=0;side<2;side++)
            {
                var state=g.Save();
                if(side==1){g.TranslateTransform(1280,0);g.ScaleTransform(-1,1);}
                if(i==0)
                {
                    Banner(118,180+R(80),1.16f);
                    Banner(204,300+R(35),.71f);
                    for(int h=0;h<3;h++)
                    {
                        float x=205+h*71;
                        Fill(Shadow,x-46,555,x-43,522,x,498,x+43,522,x+46,555);
                        Line(Ink,4,x-44,524,x+44,524);
                        Line(Ink,5,x,497,x,486);
                    }
                }
                if(i==1)
                {
                    for(int x=0;x<340;x+=50)
                    {
                        int y=255+x/2+R(85);
                        Fill(Shadow,x-21,583,x-16,y,x+13,y+15,x+21,583);
                        Line(Copper,3,x-12,y+22,x+13,y+28);
                        for(int j=0;j<17;j++)Line(Ink,1,x-18,y+j*22,x+14,y+j*22+4);
                    }
                    Fill(Ink,0,385,221,535,347,548,425,585,0,590);
                }
                if(i==2)
                    for(int x=-10;x<372;x+=8+R(31))
                    {
                        float height=(380-x)*.65f+R(80);
                        Line(Ink,4,x,579,x,567-height);
                        for(int j=0;j<12;j++)
                        {
                            float y=557-height+j*height*.072f,w=height*(.05f+.01f*j);
                            Fill(Shadow,x-w,y+37,x,y-3,x+w,y+37,x,y+28);
                            Line(Fade(sun,139),1,x-w,y+37,x,y-3);
                        }
                    }
                if(i==3)
                {
                    for(int j=0;j<22;j++)Fill(Ink,j*30,483,j*30,455,j*30+16,455,j*30+16,483);
                    Fill(Shadow,0,470,660,470,660,590,0,590);
                    for(int x=85;x<375;x+=190)
                    {
                        int y=x<200?191:342;
                        Fill(Ink,x-58,562,x-53,y,x+53,y,x+58,562);
                        for(int j=0;j<3;j++)
                        {
                            float top=y+j*64;
                            Fill(Shadow,x-96,top,x-57,top+9,x,top-38,x+58,top+9,x+95,top,x+78,top+22,x-78,top+22);
                            Line(Gold,1,x-94,top,x-47,top+11,x+46,top+11,x+91,top);
                            for(int k=-3;k<4;k++)Line(mid,5,x+k*13,top+27,x+k*13,top+41);
                        }
                        Line(Ink,4,x,y-27,x,y-65);
                    }
                    for(int x=175;x<500;x+=220)
                    {
                        Line(Ink,8,x,590,x,434);
                        Fill(Gold,x-11,438,x-7,406,x,415,x+8,397,x+12,436);
                        Glow(Fade(Gold,218),x,424,73);
                    }
                }
                if(i==4)
                {
                    for(int j=0;j<95;j++)
                    {
                        int x=R(610),y=382+R(160)+x/7;
                        Ell(Fade(rim,38),x,y,R(115)+30,R(38)+7);
                    }
                    Banner(116,272,.9f);
                }
                g.Restore(state);
            }
            Fill(Ink,0,561,1280,561,1280,720,0,720);
            for(int j=0;j<2000;j++)
            {
                int x=R(1280),y=559+R(12);
                if(i==0||i==2)Fill(Ink,x,y,x-4-R(9),y-R(11+(int)Abs(x-640)/23),x+5,y+5);
                int yy=564+R(120);
                Ell(Fade(rim,R(32)),x,yy,1+R(22),.3f+R(8)*.1f);
            }
            for(int j=0;j<80;j++)
            {
                int x=R(1280),y=585+R(50);
                Fill(Fade(mid,24),x,y,x+R(60),y-4,x+102,y,x+16,y+R(8));
            }
            Save("Ground"+i);
        }
        Begin(512,512);Glow(C.White,256,256,255);Save("Glow");
        Begin(512,256);
        for(int i=0;i<22;i++)
        {
            using var pen=new Pen(Fade(C.White,255-i*11),2);
            g.DrawArc(pen,6+i*2,5+i,490-i*4,239-i*2,268,124-i*4);
        }
        Save("Arc");
        Begin(640,32);
        for(int x=0;x<640;x+=40)
        {
            Line(C.White,2,x,16,x+9,7,x+18,16,x+9,25,x,16);
            Line(C.White,2,x+18,16,x+26,8,x+33,15,x+26,22,x+21,17,x+26,13);
            Line(C.White,2,x+32,16,x+40,16);
        }
        Save("Khee");
    }
    static void Banner(float x,float y,float s)
    {
        var state=g.Save();
        g.TranslateTransform(x,y);
        g.ScaleTransform(s,s);
        Line(Ink,6,0,-20,0,490);
        Fill(Ink,0,-45,-10,-14,0,0,10,-14);
        Fill(Hex("671B33"),0,0,-76,15,-119,5,-185,11,-134,30,-171,48,-105,42,-152,87,-81,66,0,90);
        Line(Copper,2,0,5,-75,20,-112,10);
        Line(Gold,2,-22,42,-47,17,-72,42,-47,67,-22,42);
        Line(Gold,3,-36,42,-47,31,-58,42,-47,53,-36,42);
        Line(Copper,2,0,83,-83,61,-116,71);
        g.Restore(state);
    }
}
