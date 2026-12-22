using System;
using System.IO;
using System.Xml.Serialization;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
[assembly:System.Reflection.AssemblyVersion("1.2.0.0")]
[assembly:System.Reflection.AssemblyProduct("Last Train")]
[assembly:System.Reflection.AssemblyCompany("Y Labs")]
public class Ticket {
 public DateTime At; public int City, Minutes; public string Task;
}
public class Journal {
 public int City, Language, Weather, Minutes=25, Rest=5, Ride, Duration=1500, Mode;
 public int Train, Rail;
 public bool Pin, Audio, Quiet;
 public double Elapsed;
 public string Task="";
 public List<Ticket> Tickets=new List<Ticket>();
 public static string PathName=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Y Labs","Last Train","journal.xml");
 static XmlSerializer xml=new XmlSerializer(typeof(Journal));
 public static Journal Load(){
   foreach(string f in new[]{PathName,PathName+".prev"})if(File.Exists(f))try{
     using(var file=File.OpenRead(f)){
      var j=(Journal)xml.Deserialize(file);
      if(j.City<0||j.City>2||j.Language<0||j.Language>2||j.Weather<0||j.Weather>2||j.Minutes<1||j.Minutes>180||j.Rest<1||j.Rest>60||j.Mode<0||j.Mode>3||j.Duration<60||j.Duration>10800||j.Elapsed<0||j.Elapsed>j.Duration||Double.IsNaN(j.Elapsed)||j.Task==null||j.Tickets==null||j.Tickets.Exists(t=>t==null||t.City<0||t.City>2||t.Minutes<1||t.Minutes>180))continue;
      if(j.Train<0||j.Train>2)j.Train=0;
      if(j.Rail<0||j.Rail>2)j.Rail=0;
      return j;
     }
   }catch(Exception){}
   return new Journal();
 }
 public bool Save(){
  string temp=PathName+".tmp";
  try{
   Directory.CreateDirectory(Path.GetDirectoryName(PathName));
   using(var s=new FileStream(temp,FileMode.Create,FileAccess.Write,FileShare.None)){xml.Serialize(s,this);s.Flush(true);}
   if(File.Exists(PathName))File.Replace(temp,PathName,PathName+".prev");else File.Move(temp,PathName);
   return true;
  }catch(Exception){return false;}
 }
}
class Trip {
 public Journal J;
 public bool Running;
 public double Begin;
 public Trip(Journal j){J=j;}
 // Modes: 0 ready, 1 focus, 2 arrived, 3 break. Persisted active trips reopen paused.
 public double Time(double now){return Math.Min(J.Duration,J.Elapsed+(Running?Math.Max(0,now-Begin):0));}
 public int Left(double now){return (int)Math.Ceiling(J.Duration-Time(now));}
 public bool Update(double now,DateTime local){
   if(!Running||Time(now)<J.Duration)return false;
   Running=false;
   if(J.Mode==1){
     J.Tickets.Add(new Ticket{City=J.City,Task=J.Task.Trim(),Minutes=J.Duration/60,At=local});
     J.Mode=2;J.Elapsed=J.Duration;
   }else Reset();
   return true;
 }
 public void Toggle(double now){
   if(Running){Checkpoint(now);Running=false;return;}
   if(J.Mode==0||J.Mode==2){J.Mode=J.Mode==0?1:3;J.Elapsed=0;J.Duration=60*(J.Mode==1?J.Minutes:J.Rest);}
   Begin=now;Running=true;
 }
 public void Checkpoint(double now){J.Elapsed=Time(now);Begin=now;}
 public void Reset(){Running=false;J.Mode=0;J.Elapsed=0;J.Duration=60*J.Minutes;}
}
