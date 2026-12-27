using C=System.Drawing.Color;
using static System.MathF;

static partial class Art
{
    static void Ultimate(int id,int frame)
    {
        var color=IdColor[id];
        if(frame<4)
        {
            float r=34+frame*21;
            Glow(Fade(color,169),17,-131,r*1.6f);
            Rune(Gold,17,-131,r,frame*.18f,10);
            Rune(color,17,-131,r*.75f,-frame*.22f,5);
            for(int i=0;i<5;i++) Jewel(62+i*36,-22-frame*(i+1)*14,6,color);
            return;
        }
        float t=(frame-4)/11f;
        float x=225+26*t,y=-145;
        float pulse=Sin(t*PI);
        Glow(Fade(color,193),x,y,172);
        switch(id)
        {
            case 0: // Heaven's Gate. Twin doors part beneath the wings of a golden eagle.
                float gap=35+81*Min(1,t*3);
                for(int s=-1;s<=1;s+=2)
                {
                    float post=x+s*gap;
                    Ray(color,post,1,post,-228,x,-294);
                    Ray(Gold,post+s*17,1,post+s*17,-244,x,-309);
                    for(int k=0;k<5;k++) Jewel(post+s*9,-32-41*k,6,Ice);
                    for(int j=0;j<7;j++)
                    {
                        float tip=x+s*(195-j*17),h=-271+j*22+pulse*44;
                        Fill(Gold,x,-176,tip,h,tip-s*31,h+39,x,-122);
                        Line(Ice,2,x,-170,tip,h,tip-s*21,h+30);
                    }
                }
                Rune(color,x,y,44+11*pulse,t*2,10);
                Fill(Ice,x-23,y-28,x+24,y-28,x,y+48);
                Ray(Gold,x,y-9,x,-6);
                break;
            case 1: // Monsoon. Rows of blades descend on diagonal gusts.
            case 3: // Starfall. A constellation launches three long spears.
                bool rain=id==1;
                int count=rain ? 23 : 3;
                if(!rain)
                {
                    float px=66,py=-252;
                    for(int i=1;i<=7;i++)
                    {
                        float nx=63+i*45,ny=-254+Sin(i*1.6f+t)*39;
                        Line(Ice,2,px,py,nx,ny);
                        Jewel(nx,ny,7+pulse*4,Gold);
                        px=nx;py=ny;
                    }
                }
                for(int i=0;i<count;i++)
                {
                    float a=rain ? 91+(i*97)%321 : 136+117*i;
                    float b=rain ? -310+((i*.618f+t*1.53f)%1)*352 : -252+258*Min(1,t*2.4f+.18f-i*.08f);
                    float w=rain ? 7 : 23,h=rain ? 53 : 111;
                    float u=a-h*.33f;
                    Line(Fade(color,126),rain ? 5 : 13,u-43,b-h-139,u,b-h);
                    Line(Ice,2,u-43,b-h-139,u,b-h);
                    Fill(color,u-w,b-h-8,a,b,u+w,b-h-12,u,b-h*.82f);
                    Fill(Ice,u-w,b-h-8,a,b,u,b-h*.82f);
                    Jewel(u,b-h,6,Gold);
                    if(b>=-4) Glow(color,a,0,62);
                }
                break;
            case 2: // Rift. A basalt maul strikes the valley floor.
                float dy=-121+123*Min(1,t*4);
                Ray(Gold,x,-320,x,dy-40);
                Fill(Ink,x-74,dy-94,x+74,dy-94,x+90,dy-13,x+62,dy,x-62,dy,x-90,dy-13);
                Rune(Gold,x,dy-48,33,t,8);
                for(int s=-1;s<=1;s+=2)
                {
                    Ray(color,x,dy,x+s*69,dy+7,x+s*96,dy-8,x+s*118,dy+8,x+s*185,dy-13);
                    for(int j=0;j<5;j++)
                    {
                        float p=x+s*(96+j*19),q=dy-(73+j*34)*pulse;
                        Fill(Ink,p-16,q-12,p+8,q-30,p+22,q-4,p,q+20);
                        Line(Gold,3,p-16,q-12,p,q+20,p+22,q-4);
                        Line(color,2,p,q+27,p-s*15,dy);
                    }
                }
                break;
            case 4: // Solar Crown
            case 5: // White Silence
            case 6: // Nightfall
                float radius=69+pulse*27;
                int rays=id==5 ? 6 : id==4 ? 18 : 12;
                Rune(id==4 ? Gold : color,x,y,radius,t,rays);
                for(int i=0;i<rays;i++)
                {
                    var save=g.Save();
                    g.TranslateTransform(x,y);
                    g.RotateTransform(i*360f/rays+t*(id==6 ? -140 : 74));
                    if(id==5)
                    {
                        Ray(color,0,0,146,0);
                        for(int j=0;j<3;j++)
                        {
                            float p=43+31*j;
                            Line(Ice,5,p+26,-27,p,0,p+26,27);
                            Jewel(p,0,8,color);
                        }
                    }
                    else
                    {
                        float tip=id==4 ? 121+i%2*31 : 128;
                        Fill(id==4 ? color : Ink,35,-13,tip,-36,tip-37,4,48,14);
                        Line(id==4 ? Gold : color,3,49,-12,tip,-36,tip-37,4);
                    }
                    g.Restore(save);
                }
                if(id!=5)
                {
                    Ell(id==4 ? Gold : Ink,x,y,radius*.78f,radius*.78f);
                    Glow(id==4 ? C.White : color,x,y,radius*.67f);
                }
                break;
        }
        for(int i=0;i<26;i++)
        {
            float angle=i*2.4f;
            float r=58+(i*43+140*t)%146;
            Jewel(x+Cos(angle)*r,y+Sin(angle)*r*.75f,2+i%4,i%3==0 ? Ice : color);
        }
    }
}
