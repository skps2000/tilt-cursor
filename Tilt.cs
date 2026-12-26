using System;
using System.IO;
using System.Threading;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Win32;
class Tilt {
 [StructLayout(LayoutKind.Sequential)] struct Info { public int size,flags;public IntPtr handle;public int x,y; }
 [DllImport("user32.dll")] static extern bool GetCursorInfo(ref Info i);
 [DllImport("user32.dll")] static extern bool SetSystemCursor(IntPtr h,int id);
 [DllImport("user32.dll")] static extern IntPtr CopyIcon(IntPtr h);
 [DllImport("user32.dll")] static extern IntPtr LoadCursor(IntPtr h,int id);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern IntPtr LoadImage(IntPtr h,string path,int type,int w,int ht,int flags);
 [DllImport("user32.dll")] static extern int GetSystemMetrics(int n);
 [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 [DllImport("user32.dll")] static extern bool SystemParametersInfo(int a,int b,IntPtr c,int d);
 static string dir=AppDomain.CurrentDomain.BaseDirectory;
 static IntPtr[] frames=new IntPtr[69];
 static int[] ids={32512,32649};
 static IntPtr[] stock=new IntPtr[2];
 static int[] last={0,0};
 static bool Active(){
  foreach(string name in new[]{"Arrow","Hand"})
   if(!String.Equals(Registry.GetValue(@"HKEY_CURRENT_USER\Control Panel\Cursors",name,"") as string,Path.Combine(dir,name+".cur"),StringComparison.OrdinalIgnoreCase))return false;
  return true;
 }
 static void Show(int i,int f){
  if(last[i]==f)return;
  var h=CopyIcon(f==0?stock[i]:frames[f+34]);
  if(h==IntPtr.Zero||!SetSystemCursor(h,ids[i]))throw new Exception("Cursor update failed");
  last[i]=f;
 }
 static int Main(string[] args){
  string name=@"Local\CodexPointerTilt_26";
  if(args.Length>0 && args[0]=="stop"){
   EventWaitHandle ev;
   if(EventWaitHandle.TryOpenExisting(name,out ev)){ev.Set();using(var m=new Mutex(false,name+"Lock")){if(!m.WaitOne(2500))return 1;m.ReleaseMutex();}}
   return 0;
  }
  bool fresh;
  using(var guard=new Mutex(true,name+"Lock",out fresh)){
   if(!fresh)return 0;
   using(var stop=new EventWaitHandle(false,EventResetMode.ManualReset,name)){
    try{
     SetProcessDPIAware();
     if(!Active())return 2;
     int n=GetSystemMetrics(13);
     for(int j=-34;j<=34;j++){
      frames[j+34]=LoadImage(IntPtr.Zero,Path.Combine(dir,"frames",(2*j)+".cur"),2,n,n,16);
      if(frames[j+34]==IntPtr.Zero)throw new Exception("Missing frame");
     }
     IntPtr[] handles=new IntPtr[2];
     for(int i=0;i<2;i++){handles[i]=LoadCursor(IntPtr.Zero,ids[i]);stock[i]=CopyIcon(handles[i]);if(stock[i]==IntPtr.Zero)return 3;}
     if(args.Length>0 && args[0]=="test"){
      foreach(int f in new[]{-34,-15,0,20,34,0}){Show(0,f);Show(1,f);Thread.Sleep(25);}
      return 0;
     }
     Info p=new Info();p.size=Marshal.SizeOf(p);GetCursorInfo(ref p);
     var clock=Stopwatch.StartNew();double prev=0,angle=0,v=0,check=0;
     while(!stop.WaitOne(angle==0?24:12)){
      double now=clock.Elapsed.TotalSeconds,dt=Math.Max(.001,Math.Min(.05,now-prev));prev=now;
      if(now>=check){if(!Active()||n!=GetSystemMetrics(13))break;check=now+1;}
      int x=p.x,y=p.y;
      int role=GetCursorInfo(ref p)&&p.flags==1?Array.IndexOf(handles,p.handle):-1;
      double dx=p.x-x,dy=p.y-y,dist=Math.Sqrt(dx*dx+dy*dy);
      double target=role<0?0:70*(.75*dx-.62*dy)/Math.Max(dist,dt*850);
      int steps=(int)Math.Ceiling(dt*240);double h=dt/steps,w=2*Math.PI/.10;
      for(int k=0;k<steps;k++){v+=h*(w*w*(target-angle)-2*.86*w*v);angle+=v*h;}
      if(target==0&&Math.Abs(angle)<.6&&Math.Abs(v)<40){angle=0;v=0;}
      int frame=(int)Math.Round(Math.Max(-34,Math.Min(34,angle/2)));
      for(int i=0;i<2;i++)Show(i,role==i?frame:0);
     }
     return 0;
    }catch(Exception ex){File.WriteAllText(Path.Combine(dir,"error.txt"),ex.ToString());return 1;}
    finally{if(last[0]!=0||last[1]!=0)SystemParametersInfo(87,0,IntPtr.Zero,0);guard.ReleaseMutex();}
   }
  }
 }
}
