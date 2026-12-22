# Last Train · 창과 타이머 구현 노트

2026.12.22 · v1.2.0 · Main.cs 발췌

[프로젝트 소개](../README.md) · [화면 갤러리](Gallery.md) · [구조와 검증](Architecture.md) · [코드 해설](Window.md)

## 풍경과 열차를 따로 고르는 방법

도시와 진행률로 배경을 결정한다. 차량 종류는 j.Train으로 따로 넘겨서 같은 구간에서도 열차 디자인을 바꿀 수 있다.

```csharp
 void DrawRoute(){
   int stop=j.Mode==0?preview:Scenery.Stop(trip.Time(now)/j.Duration);
   if(shown!=stop||lastCity!=j.City){
     previous=lastCity==j.City?shown:stop;
     shown=stop;lastCity=j.City;changed=Now;
   }
   float blend=previous==stop||j.Quiet?1:(float)Math.Min(1,(Now-changed)/1.35);
   Scenery.Draw(g,j.City,j.Weather,fx,travel,j.Quiet,stop,previous,blend*blend*(3-2*blend),j.Train);
 }
```

## 5초 미리 듣기

주행음은 j.Rail로 고르고, 평소 음소거 여부는 j.Audio에 보관한다. 미리 듣기는 재생 종료 시각만 설정한다. 듣기를 중단하거나 창을 닫으면 Sound가 타이머의 실제 재생 상태와 음소거 설정을 다시 적용한다.

```csharp
 SoundPlayer loop,chime;
 SoundPlayer[] tracks;
 bool cabin;
 double auditionUntil;
 void Audition(){
   if(auditionUntil>0){Sound();return;}
   auditionUntil=Now+5;
   if(testing)return;
   try{loop.Stop();loop=tracks[j.Rail];loop.PlayLooping();}
   catch(Exception){Sound();}
 }
 void CloseCabin(){
   if(auditionUntil>0)Sound();
   cabin=false;hover="";focus=-1;Invalidate();
 }
 NotifyIcon alert;
 void Sound(){
  auditionUntil=0;
  if(testing)return;
  try{loop.Stop();loop=tracks[j.Rail];if(j.Audio&&trip.Running)loop.PlayLooping();}catch(Exception){}
 }
```

## 출발, 정지, 도착

출발할 때는 역 미리보기를 해제한다. 주행 중 일시정지하면 소리도 멈춘다. 도착하면 기록을 저장하고 소리가 켜진 경우 알림음을 재생한다.

```csharp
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
```

## 시간과 화면 갱신

화면 갱신 때마다 미리 듣기 종료 시각을 확인한다. 창을 작게 하거나 동작 줄이기를 선택해도 집중 시간은 경과 초를 기준으로 계산한다.

```csharp
 void Pulse(){
   if(auditionUntil>0&&Now>=auditionUntil)Sound();
   Check();double dt=Math.Min(.2,Math.Max(0,now-prev));prev=now;
   if(!j.Quiet){fx+=dt;if(trip.Running)travel+=dt*(j.Mode==3?12:36);}
   if(trip.Running&&now-lastSave>=15)Save();
   if(WindowState!=FormWindowState.Minimized)Invalidate();
   tick.Interval=WindowState==FormWindowState.Minimized?600:j.Quiet?250:page!=0?150:trip.Running||j.Weather!=0?40:90;
   Text="Last Train  ·  "+clock+"  "+state;
 }
```

## 한국어 표시

한글이 들어간 문구는 DX널리체로 그린다. 숫자, 영문 로고와 아이콘은 각각의 글꼴을 유지한다.

```csharp
 Dictionary<string,Font> fonts=new Dictionary<string,Font>();
 void LabelAt(string s,int x,int y,int w,int h,float size,Color c,int align=0,int style=0){
  string family=style==2?"Georgia":style==3?"Segoe MDL2 Assets":j.Language==1?"Malgun Gothic":j.Language==2?"Yu Gothic UI":"Segoe UI";
  bool korean=j.Language==1&&style<2&&s.Any(ch=>ch>=0xAC00&&ch<=0xD7A3);
  if(korean){family="Neolli";size+=size<17?1.5f:1;}
  string key=family+size+"-"+style;Font font;
  if(!fonts.TryGetValue(key,out font))fonts[key]=font=korean?Typography.Make(size,style==1&&size>=17):new Font(family,size,style==2?FontStyle.Bold|FontStyle.Italic:style==1?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);
  using(var b=new SolidBrush(c))using(var fmt=new StringFormat{Alignment=(StringAlignment)align,LineAlignment=StringAlignment.Center,Trimming=StringTrimming.EllipsisCharacter,FormatFlags=StringFormatFlags.NoWrap})g.DrawString(s,font,b,new RectangleF(x,y,w,h),fmt);
 }
```
