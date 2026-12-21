using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Drawing.Imaging;
using System.Reflection;
static class Scenery {
 static Bitmap[] art=new Bitmap[3];
 public static Stream Data(string name){return Assembly.GetExecutingAssembly().GetManifestResourceStream(name);}
 public static Bitmap Art(int i){
  if(art[i]==null)using(var s=Data("art"+i))using(var source=new Bitmap(s)){
    art[i]=new Bitmap(960,540,System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
    using(var g=Graphics.FromImage(art[i])){g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.DrawImage(source,0,0,960,540);}
  }
  return art[i];
 }
 static Color C(int rgb){return Color.FromArgb(rgb|unchecked((int)0xff000000));}
 static void R(Graphics g,int col,int x,int y,int w,int h){using(var b=new SolidBrush(C(col)))g.FillRectangle(b,x,y,w,h);}
 static void L(Graphics g,int col,int x,int y,int xx,int yy,int w=1){using(var p=new Pen(C(col),w))g.DrawLine(p,x,y,xx,yy);}
 static void Light(Graphics g,int x,int y,int rad,int color){
  using(var path=new GraphicsPath()){
    path.AddEllipse(x-rad,y-rad,rad*2,rad*2);
    using(var br=new PathGradientBrush(path)){br.CenterColor=Color.FromArgb(180,C(color));br.SurroundColors=new[]{Color.Transparent};g.FillPath(br,path);}
  }
  R(g,0xffedac,x-1,y-1,3,3);
 }
 static void Bridge(Graphics g,int city){
   int dark=0x101024, metal=new[]{0x395369,0x883343,0x373e66}[city],hi=new[]{0x8aa3a1,0xe17959,0x888eba}[city];
   for(int x=-70;x<1000;x+=190){
     R(g,dark,x-13,395,26,60);R(g,metal,x-11,398,5,49);R(g,metal,x+7,398,3,49);R(g,dark,x-20,396,40,9);R(g,hi,x-17,398,34,1);
     for(int i=0;i<5;i++){
       int xx=x+38*i;
       L(g,dark,xx,398,xx+19,374,7);L(g,dark,xx+19,374,xx+38,398,7);
       L(g,metal,xx,398,xx+19,374,3);L(g,metal,xx+19,374,xx+38,398,3);
       L(g,hi,xx,397,xx+19,373);L(g,hi,xx+19,373,xx+38,397);
       R(g,dark,xx,375,2,23);
     }
   }
   R(g,dark,0,369,960,8);R(g,metal,0,373,960,3);R(g,hi,0,372,960,1);
   R(g,dark,0,397,960,4);R(g,metal,0,397,960,1);
   for(int x=0;x<960;x+=10){R(g,dark,x,366,6,5);R(g,hi,x,366,4,1);}
   for(int x=25;x<960;x+=190){Light(g,x,374,18,0xff9249);R(g,0xffc473,x-4,373,9,2);}
 }
 static void Car(Graphics g,int x,int city,bool nose,bool tail){
   int stripe=new[]{0x167880,0xac322d,0x234eab}[city],body=new[]{0xd8ccc1,0xf5d7ad,0xf7ede1}[city];
   int y=330;
   if(nose){
    using(var b=new SolidBrush(Color.FromArgb(83,255,219,134)))g.FillPolygon(b,new[]{new Point(x+131,y+25),new Point(x+213,y+14),new Point(x+213,y+35)});
   }
   R(g,0x10101d,x-4,y+18,137,8);
   for(int j=0;j<2;j++){int a=x+13+j*87;R(g,0x171726,a,y+28,20,9);R(g,0x62505a,a+2,y+32,16,2);}
   R(g,0x140e1c,x-2,y+4,135,27);R(g,0x171626,x+2,y,127,33);
   R(g,body,x,y+5,131,24);R(g,body,x+3,y+2,124,27);
   R(g,0xffe6ce,x+3,y+2,123,2);R(g,0x8a807d,x+6,y,118,2);
   R(g,0x383346,x+17,y-3,30,3);R(g,0x383346,x+88,y-3,24,3);
   R(g,0x342338,x+1,y+7,129,13);R(g,stripe,x,y+21,131,5);R(g,0x957b73,x+2,y+28,126,2);
   for(int j=0;j<10;j++){
     int a=x+4+j*12;
     if(j==2||j==7){R(g,0x635661,a-2,y+4,13,25);R(g,body,a-1,y+5,11,23);R(g,0x664342,a,y+7,9,13);}
     R(g,0xffaa50,a,y+8,9,11);R(g,0xffedaa,a,y+8,9,7);
     if(j%3==1){R(g,0x714144,a+3,y+12,4,4);R(g,0x553240,a+2,y+16,6,3);}
     if(j==2||j==7)R(g,0x47354a,a+4,y+6,1,23);
   }
   if(nose){R(g,0x1a2537,x+116,y+7,15,12);Light(g,x+130,y+25,22,0xffb057);}
   if(tail)R(g,0xff4436,x,y+23,4,3);
 }
 // Independent PNGs. The second cache is used by high-resolution exports.
 static readonly Bitmap[] baseScene=new Bitmap[24];
 public static int Stop(double progress){
   return progress>=.90?3:progress>=2.0/3?2:progress>=1.0/3?1:0;
 }
 static Bitmap Base(int city,int stop,int scale){
   int key=(scale-1)*12+city*4+stop;
   if(baseScene[key]!=null)return baseScene[key];
   var b=new Bitmap(960*scale,440*scale,PixelFormat.Format32bppPArgb);
   string name=stop==3?"art"+city:"stop"+city+stop;
   using(var stream=Data(name))using(var source=new Bitmap(stream))
   using(var g=Graphics.FromImage(b))using(var attr=new ImageAttributes()){
    g.InterpolationMode=InterpolationMode.HighQualityBicubic;
    g.PixelOffsetMode=PixelOffsetMode.Half;
    attr.SetWrapMode(WrapMode.TileFlipXY);
    // Cover the viewport without stretching architecture. Preserve the skyline on arrival.
    double factor=Math.Max((double)b.Width/source.Width,(double)b.Height/source.Height);
    int width=(int)Math.Ceiling(source.Width*factor),height=(int)Math.Ceiling(source.Height*factor);
    int x=(b.Width-width)/2,y=stop==3?0:(b.Height-height)/2;
    g.DrawImage(source,new Rectangle(x,y,width,height),0,0,source.Width,source.Height,GraphicsUnit.Pixel,attr);
    g.PixelOffsetMode=PixelOffsetMode.Default;
    g.ScaleTransform(scale,scale);
    Bridge(g,city);
    using(var brush=new LinearGradientBrush(new Rectangle(0,0,960,94),Color.FromArgb(173,9,11,26),Color.Transparent,90f))g.FillRectangle(brush,0,0,960,94);
    using(var brush=new LinearGradientBrush(new Rectangle(0,395,960,45),Color.Transparent,C(0x101322),90f))g.FillRectangle(brush,0,395,960,45);
   }
   return baseScene[key]=b;
 }
 static void Landscape(Graphics g,int city,int stop,int prior,float blend){
   int scale;
   using(var m=g.Transform)scale=m.Elements[0]>1.05f?2:1;
   if(scale==1)g.InterpolationMode=InterpolationMode.HighQualityBicubic;
   g.DrawImage(Base(city,blend>=1?stop:prior,scale),0,0,960,440);
   if(blend>=1)return;
   using(var attr=new ImageAttributes()){
     attr.SetColorMatrix(new ColorMatrix{Matrix33=blend});
     g.DrawImage(Base(city,stop,scale),new Rectangle(0,0,960,440),0,0,960*scale,440*scale,GraphicsUnit.Pixel,attr);
   }
 }
 public static void Draw(Graphics g,int city,int weather,double t,double travel,bool reduced,int stop,int prior,float blend){
   var save=g.Save();g.SetClip(new Rectangle(0,0,960,440));g.SmoothingMode=SmoothingMode.None;
   Landscape(g,city,stop,prior,blend);
   if(!reduced){
    using(var b=new SolidBrush(Color.White)){
     for(int i=0;i<62;i++){int x=i*347%960,y=10+(i*131%159);b.Color=Color.FromArgb(90+(int)(78*Math.Sin(t*1.3+i*5)),255,245,217);g.FillRectangle(b,x,y,2,2);}
     for(int i=0;i<124;i++){int x=i*137%960,y=335+i*97%100;if(y>=366&&y<=402)continue;
      b.Color=Color.FromArgb(66+(int)(55*Math.Sin(2.1*t+i*33)),255,207,149);g.FillRectangle(b,x+(int)(Math.Sin(t+i)*4),y,i%11+1,1);}
    }
   }
   // A complete consist crosses the bridge. Each carriage is drawn in track coordinates.
   for(int j=-1;j<=1;j++){
    int x=(int)(travel%1110)+155+j*1110;
    if(x+577<0||x>960)continue;
    for(int k=0;k<4;k++)Car(g,x+136*k,city,k==3,k==0);
   }
   for(int i=0;i<960;i+=18)R(g,0x191727,i,361,2,8);
   R(g,0x493241,0,361,960,1);R(g,0xffbd7b,0,360,960,1);
   for(int x=70;x<960;x+=380){R(g,0x121224,x,305,4,66);R(g,0x171729,x,304,16,3);Light(g,x+14,308,21,0xff9344);}
   if(weather>0){
    using(var fog=new SolidBrush(Color.FromArgb(weather==1?57:27,12,20,59)))g.FillRectangle(fog,0,0,960,440);
    using(var drops=new Pen(Color.FromArgb(106,172,208,249)))using(var snow=new SolidBrush(Color.FromArgb(192,252,249,241))){
     for(int i=0;i<220;i++){
      double v=weather==1?245+i%91:19+i%24;
      int y=(int)((t*v+i*173)%470)-15,x=(int)((i*337+1000+(weather==1?-y*.28:Math.Sin(t*.6+i)*14))%962);
      if(weather==1)g.DrawLine(drops,x,y,x-3,y+11);else g.FillEllipse(snow,x,y,i%3+1,i%3+1);
     }
    }
   }
   g.Restore(save);
 }
}
