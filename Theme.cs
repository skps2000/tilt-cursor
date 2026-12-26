using System;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Reflection;
using Microsoft.Win32;
using System.Runtime.InteropServices;
using System.Web.Script.Serialization;

static class Theme {
    static readonly string root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"CodexBrowserCursor");
    static readonly string link=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup),"CodexBrowserCursor.lnk");
    static string engine=Path.Combine(root,"Tilt.exe"), backup=Path.Combine(root,"original.json");
    static readonly string[] roles={"Arrow","Hand","IBeam","SizeNS","SizeWE","SizeNWSE","SizeNESW","Wait","AppStarting"};
    static readonly JavaScriptSerializer json=new JavaScriptSerializer();
    static string Asset(string role){return Path.Combine(root,role+(role=="Wait"||role=="AppStarting"?".ani":".cur"));}
    static RegistryKey Open(bool write){return Registry.CurrentUser.OpenSubKey(@"Control Panel\Cursors",write);}
    static bool Mine(RegistryKey k,string role){return String.Equals(k.GetValue(role) as string,Asset(role),StringComparison.OrdinalIgnoreCase);}
    public static bool Active {get{using(var k=Open(false))return Array.Exists(roles,r=>Mine(k,r));}}
    public static bool Moving {get{EventWaitHandle ev;if(!EventWaitHandle.TryOpenExisting(@"Local\CodexPointerTilt_26",out ev))return false;ev.Dispose();return true;}}
    [DllImport("user32.dll")] static extern bool SystemParametersInfo(int a,int b,IntPtr c,int d);
    static void Reload(){if(!SystemParametersInfo(87,0,IntPtr.Zero,2))throw new IOException(Ui.Text("Windows에서 포인터 설정을 읽지 못했습니다.", "Windows could not reload your cursor settings."));}
    static void Stop(){
        EventWaitHandle ev;
        if(EventWaitHandle.TryOpenExisting(@"Local\CodexPointerTilt_26",out ev)){
            using(ev)ev.Set();
            for(int i=0;i<100 && Moving;i++)Thread.Sleep(25);
            if(Moving)throw new IOException(Ui.Text("회전 기능 종료를 기다린 후 다시 시도하세요.", "Wait for the tilt helper to stop, then try again."));
            Thread.Sleep(80);
        }
    }
    static void Unpack(){
        using(var zip=new ZipArchive(Assembly.GetExecutingAssembly().GetManifestResourceStream("pack"))){
            foreach(var e in zip.Entries){
                string path=Path.GetFullPath(Path.Combine(root,e.FullName));
                if(!path.StartsWith(root+Path.DirectorySeparatorChar))throw new IOException();
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                using(var source=e.Open())using(var dest=File.Create(path))source.CopyTo(dest);
            }
        }
    }
    static void Auto(bool enable){
        if(!File.Exists(link)&&!enable)return;
        dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
        dynamic sc=shell.CreateShortcut(link);
        if(File.Exists(link)&&!String.Equals((string)sc.TargetPath,engine,StringComparison.OrdinalIgnoreCase))throw new IOException(Ui.Text("시작 프로그램에 같은 이름의 다른 바로 가기가 있습니다.", "A different startup shortcut already uses this name."));
        if(enable){sc.TargetPath=engine;sc.Arguments="";sc.WorkingDirectory=root;sc.Description="Tilt Cursor";sc.Save();}
        else File.Delete(link);
    }
    static Dictionary<string,string> Snapshot(RegistryKey k){
        var values=new Dictionary<string,string>();
        foreach(var r in roles){
            values[r]=(string)k.GetValue(r,null,RegistryValueOptions.DoNotExpandEnvironmentNames);
            if(values[r]!=null)values[r+"Kind"]=k.GetValueKind(r).ToString();
        }
        return values;
    }
    static void Restore(RegistryKey k,Dictionary<string,string> values,string r){
        if(values[r]==null)k.DeleteValue(r,false);
        else k.SetValue(r,values[r],values.ContainsKey(r+"Kind")?(RegistryValueKind)Enum.Parse(typeof(RegistryValueKind),values[r+"Kind"]):RegistryValueKind.String);
    }
    public static void Set(bool enable,bool motion){
        Directory.CreateDirectory(root);
        using(var k=Open(true)){
            var before=Snapshot(k);
            var orig=File.Exists(backup)?json.Deserialize<Dictionary<string,string>>(File.ReadAllText(backup)):new Dictionary<string,string>();
            foreach(string r in roles){
                if(Mine(k,r)){
                    if(!orig.ContainsKey(r))throw new IOException(Ui.Text("복구 데이터가 없습니다. Windows 마우스 설정을 확인하세요.", "No cursor backup was found. Check your Windows mouse settings."));
                }else{
                    orig[r]=before[r];
                    if(before[r]!=null)orig[r+"Kind"]=before[r+"Kind"];
                }
            }
            if(enable){
                File.WriteAllText(backup+".tmp",json.Serialize(orig));
                if(File.Exists(backup))File.Replace(backup+".tmp",backup,null);
                else File.Move(backup+".tmp",backup);
            }
            bool running=Moving,automatic=File.Exists(link);
            Stop();
            try{
                if(enable)Unpack();
                foreach(string r in roles){
                    if(enable)k.SetValue(r,Asset(r),RegistryValueKind.String);
                    else if(Mine(k,r))Restore(k,orig,r);
                }
                Reload();
                Auto(enable&&motion);
                if(enable&&motion){
                    using(var p=Process.Start(engine)){
                        for(int i=0;i<60 && !Moving && !p.HasExited;i++)Thread.Sleep(25);
                        if(p.WaitForExit(100)||!Moving)throw new IOException(Ui.Text("회전 기능을 시작할 수 없습니다.", "The tilt helper could not start."));
                    }
                }
            }catch{
                Stop();
                foreach(string r in roles)Restore(k,before,r);
                Reload();Auto(automatic);
                if(running)Process.Start(engine);
                throw;
            }
        }
    }
}

