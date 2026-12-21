# MainWindow · 화면이 바뀌는 과정

아래는 v1.1.0의 실제 메서드 발췌본이다. 전체 창 클래스와 리소스는 배포본에 포함된다.

## 진행률에서 풍경으로

미리보기와 실제 주행을 구분한다. 장면 전환 시 이전 역과 새 역의 배경을 1.35초 동안 섞는다. 동작 줄이기를 선택하면 즉시 교체한다.

```csharp
 void DrawRoute(){
   int stop=j.Mode==0?preview:Scenery.Stop(trip.Time(now)/j.Duration);
   if(shown!=stop||lastCity!=j.City){
     previous=lastCity==j.City?shown:stop;
     shown=stop;lastCity=j.City;changed=Now;
   }
   float blend=previous==stop||j.Quiet?1:(float)Math.Min(1,(Now-changed)/1.35);
   Scenery.Draw(g,j.City,j.Weather,fx,travel,j.Quiet,stop,previous,blend*blend*(3-2*blend));
 }
```

## 출발, 일시정지, 도착

화면 갱신 간격은 창 상태에 따라 바뀐다. 타이머는 경과 초를 사용하고 애니메이션은 프레임 사이의 차이를 사용한다. 집중이 끝난 시점에 승차권을 저장한다.

```csharp
 void Sound(){
  if(testing)return;
  try{loop.Stop();if(j.Audio&&trip.Running)loop.PlayLooping();}catch(Exception){}
 }
 void Save(){if(testing)return;trip.Checkpoint(Now);bad=!j.Save();lastSave=Now;}
 void Change(int p){
  page=p;focus=-1;hover="";offset=0;edit.Visible=p==4;
  if(p==4){edit.Font=j.Language==1?Typography.Input:Typography.DefaultInput;edit.Text=j.Task;edit.Focus();edit.SelectAll();}
  else Focus();
  if(p==2){tempMin=j.Minutes;tempRest=j.Rest;}
  Invalidate();
 }
 void ActionBtn(){
   if(Check()){Invalidate();return;}preview=0;trip.Toggle(now);Save();Sound();Change(0);
 }
 void Reset(){
   trip.Reset();Save();Sound();Change(0);
 }
 bool Check(){
  now=Now;
  if(trip.Update(now,DateTime.Now)){
   Save();Sound();if(!testing&&j.Audio)try{chime.Play();}catch(Exception){}
   if(!testing&&WindowState==FormWindowState.Minimized){alert.Visible=true;alert.ShowBalloonTip(5000,"Last Train",j.Mode==2?L("You arrived. Ticket saved.","도착했어. 승차권을 저장했어.","到着しました。乗車券を保存しました。"):L("Break complete","휴식 완료","休憩終了"),ToolTipIcon.Info);}
   if(page==5)Change(0);
   if(!mini&&page==0&&j.Mode==2)Change(6);
   return true;
  }
  return false;
 }
 void Pulse(){
   Check();double dt=Math.Min(.2,Math.Max(0,now-prev));prev=now;
   if(!j.Quiet){fx+=dt;if(trip.Running)travel+=dt*(j.Mode==3?12:36);}
   if(trip.Running&&now-lastSave>=15)Save();
   if(WindowState!=FormWindowState.Minimized)Invalidate();
   tick.Interval=WindowState==FormWindowState.Minimized?600:j.Quiet?250:page!=0?150:trip.Running||j.Weather!=0?40:90;
   Text="Last Train  ·  "+clock+"  "+state;
 }
```

## 한국어 글리프와 컨트롤 그리기

한국어 UI에서 한글이 들어간 문구에만 DX널리체를 적용한다. 숫자, 아이콘과 영문 로고는 기존 글꼴을 유지한다.

```csharp
 static GraphicsPath Round(int x,int y,int w,int h,int r){
  var p=new GraphicsPath();int d=2*r;
  p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d,y,d,d,270,90);p.AddArc(x+w-d,y+h-d,d,d,0,90);p.AddArc(x,y+h-d,d,d,90,90);p.CloseFigure();return p;
 }
 void Box(int x,int y,int w,int h,int r,Color color){
  using(var path=Round(x,y,w,h,r))using(var b=new SolidBrush(color))g.FillPath(b,path);
 }
 void Line(int x,int y,int x2,int y2,Color c,float n=1){using(var p=new Pen(c,n))g.DrawLine(p,x,y,x2,y2);}
 void Dot(int x,int y,int r,Color c){using(var b=new SolidBrush(c))g.FillEllipse(b,x-r,y-r,r*2,r*2);}
 Dictionary<string,Font> fonts=new Dictionary<string,Font>();
 void LabelAt(string s,int x,int y,int w,int h,float size,Color c,int align=0,int style=0){
  string family=style==2?"Georgia":style==3?"Segoe MDL2 Assets":j.Language==1?"Malgun Gothic":j.Language==2?"Yu Gothic UI":"Segoe UI";
  bool korean=j.Language==1&&style<2&&s.Any(ch=>ch>=0xAC00&&ch<=0xD7A3);
  if(korean){family="Neolli";size+=size<17?1.5f:1;}
  string key=family+size+"-"+style;Font font;
  if(!fonts.TryGetValue(key,out font))fonts[key]=font=korean?Typography.Make(size,style==1&&size>=17):new Font(family,size,style==2?FontStyle.Bold|FontStyle.Italic:style==1?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);
  using(var b=new SolidBrush(c))using(var fmt=new StringFormat{Alignment=(StringAlignment)align,LineAlignment=StringAlignment.Center,Trimming=StringTrimming.EllipsisCharacter,FormatFlags=StringFormatFlags.NoWrap})g.DrawString(s,font,b,new RectangleF(x,y,w,h),fmt);
 }
 void Key(string id,string text,int x,int y,int w,int h,Action action,bool emphasize=false,int style=1,float size=15,bool plain=false){
  int r=Math.Min(14,h/2);
  if(!plain||hover==id||focus==hits.Count)Box(x,y,w,h,r,emphasize?(hover==id?pale:gold):hover==id?Hx(0x414960):surface);
  if(focus==hits.Count)using(var p=Round(x,y,w,h,r))using(var pen=new Pen(Color.White,2))g.DrawPath(pen,p);
  LabelAt(text,x,y,w,h,size,emphasize?bg:pale,1,style);
  hits.Add(Tuple.Create(new Rectangle(x,y,w,h),id,action));
 }
```
