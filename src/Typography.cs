using System;
using System.Drawing;
using System.Drawing.Text;
using System.Runtime.InteropServices;
static class Typography {
 // Memory fonts are private to the process. Keep the backing buffers alive for GDI+.
 [DllImport("gdi32.dll")] static extern IntPtr AddFontMemResourceEx(IntPtr data,uint length,IntPtr reserved,ref uint count);
 static readonly PrivateFontCollection[] sets={new PrivateFontCollection(),new PrivateFontCollection()};
 static readonly FontFamily[] families=new FontFamily[2];
 static readonly IntPtr[] bytes=new IntPtr[2];
 public static readonly Font DefaultInput=new Font("Segoe UI",12);
 public static readonly Font Input;
 static Typography(){
  for(int i=0;i<2;i++){
   using(var stream=Scenery.Data(i==0?"medium":"bold")){
    var data=new System.IO.BinaryReader(stream).ReadBytes((int)stream.Length);
    bytes[i]=Marshal.AllocHGlobal(data.Length);
    Marshal.Copy(data,0,bytes[i],data.Length);
    uint count=0;
    AddFontMemResourceEx(bytes[i],(uint)data.Length,IntPtr.Zero,ref count);
    sets[i].AddMemoryFont(bytes[i],data.Length);
    families[i]=sets[i].Families[0];
   }
  }
  Input=new Font(families[0].Name,18,FontStyle.Regular,GraphicsUnit.Pixel);
 }
 public static Font Make(float pixels,bool heavy){
  var family=families[heavy?1:0];
  var style=family.IsStyleAvailable(FontStyle.Regular)?FontStyle.Regular:FontStyle.Bold;
  return new Font(family,pixels,style,GraphicsUnit.Pixel);
 }
}
