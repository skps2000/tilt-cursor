using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
[assembly:AssemblyTitle("Tilt Cursor")]
[assembly:AssemblyVersion("1.1.0.0")]
static class Ui {
    // Respect the Windows display language, independently of regional formats.
    public static bool Korean {
        get { return System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ko"; }
    }
    public static string Text(string ko, string en) { return Korean ? ko : en; }
    public static string ThemeLabel { get { return Text("커서 테마", "Cursor theme"); } }
    public static string MotionLabel { get { return Text("이동 시 회전", "Tilt on movement"); } }
}
class PanelApp:Form{
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
    bool on,spin,busy;
    Image strip=Image.FromStream(Assembly.GetExecutingAssembly().GetManifestResourceStream("strip"));
    Button power=new Button(),motion=new Button();
    float scale;
    static Color C(string hex){return ColorTranslator.FromHtml("#"+hex);}
    static void Pill(Graphics g,float x,float y,float w,float h,float r,Color color){
        using(var path=new GraphicsPath())using(var b=new SolidBrush(color)){
            path.AddArc(x,y,2*r,2*r,180,90);path.AddArc(x+w-2*r,y,2*r,2*r,270,90);
            path.AddArc(x+w-2*r,y+h-2*r,2*r,2*r,0,90);path.AddArc(x,y+h-2*r,2*r,2*r,90,90);
            path.CloseFigure();g.FillPath(b,path);
        }
    }
    void Toggle(Button b,int y,string title){
        b.AccessibleName=title;b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=0;
        b.Bounds=new Rectangle((int)(364*scale),(int)(y*scale),(int)(74*scale),(int)(42*scale));
        b.Cursor=Cursors.Hand;
        b.Paint+=(s,e)=>{
            var g=e.Graphics;g.Clear(C("23262D"));g.ScaleTransform(scale,scale);g.SmoothingMode=SmoothingMode.AntiAlias;
            bool yes=b==power?on:on&&spin;
            Pill(g,9,6,56,30,15,yes?C("AEF1C6"):C("484D58"));
            Pill(g,yes?39:13,10,22,22,11,yes?C("133321"):C("E4E6EC"));
            if(b.Focused)ControlPaint.DrawFocusRectangle(g,new Rectangle(3,1,68,40),Color.White,C("23262D"));
        };
        b.Click+=(s,e)=>Change(b==power?!on:on,b==power?spin:!spin);
        Controls.Add(b);
    }
    void Change(bool state,bool tilt){
        if(busy)return;
        busy=true;
        try{Theme.Set(state,tilt);spin=tilt;}
        catch(Exception ex){MessageBox.Show(this,ex.Message,Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);}
        finally{busy=false;RefreshState();}
    }
    void RefreshState(){
        on=Theme.Active;if(on)spin=Theme.Moving;
        motion.Enabled=on;
        power.AccessibleDescription=on?"ON":"OFF";motion.AccessibleDescription=on&&spin?"ON":"OFF";
        Invalidate(true);
    }
    public PanelApp(){
        Text="Tilt Cursor";Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        StartPosition=FormStartPosition.CenterScreen;FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;
        BackColor=C("15171C");DoubleBuffered=true;
        using(var g=CreateGraphics())scale=Math.Min(g.DpiX/96f,(Screen.PrimaryScreen.WorkingArea.Height-65)/482f);
        ClientSize=new Size((int)(472*scale),(int)(482*scale));
        Toggle(power,249,Ui.ThemeLabel);Toggle(motion,330,Ui.MotionLabel);
        spin=true;RefreshState();Activated+=(s,e)=>RefreshState();
    }
    static void Label(Graphics g,string text,int x,int y,float size,string color,bool bold=false){
        using(var font=new Font(Ui.Korean ? "Malgun Gothic" : "Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
        using(var brush=new SolidBrush(C(color)))g.DrawString(text,font,brush,x,y);
    }
    protected override void OnPaint(PaintEventArgs e){
        base.OnPaint(e);var g=e.Graphics;g.ScaleTransform(scale,scale);
        g.SmoothingMode=SmoothingMode.AntiAlias;g.InterpolationMode=InterpolationMode.HighQualityBicubic;
        Label(g,"Tilt Cursor",23,17,30,"F8FAFC",true);
        Pill(g,363,25,85,29,14,C(on?"243E33":"323640"));
        Pill(g,379,36,7,7,3.5f,C(on?"AEF1C6":"ABB1BF"));
        Label(g,on?Ui.Text("적용 중", "On"):Ui.Text("꺼짐", "Off"),391,30,12,on?"AEF1C6":"C3C7CF",true);
        Pill(g,24,77,424,137,18,C("AFEDCB"));
        for(int x=42;x<440;x+=16)for(int y=91;y<210;y+=16)Pill(g,x,y,2,2,1,C("8DD5B0"));
        for(int i=0;i<7;i++){
            int a=i==0?58:45;
            g.DrawImage(strip,new Rectangle(65+57*i-a/2,146-a/2,a,a),96*i,0,96,96,GraphicsUnit.Pixel);
        }
        Pill(g,24,230,424,163,18,C("23262D"));using(var pen=new Pen(C("373B44")))g.DrawLine(pen,45,311,425,311);
        Label(g,Ui.ThemeLabel,43,247,17,"FFFFFF",true);
        Label(g,Ui.Text("끄면 이전 Windows 커서로 돌아갑니다.", "Turn off to restore your previous cursors."),43,274,13,"B7BDC9");
        Label(g,Ui.MotionLabel,43,327,17,on?"FFFFFF":"A7ACB5",true);
        Label(g,Ui.Text("켜면 로그인할 때 회전 기능이 시작됩니다.", "Start the tilt helper when you sign in."),43,354,13,"B7BDC9");
        Label(g,Ui.Text("설정은 창을 닫아도 유지됩니다.", "Settings stay active after you close this window."),25,420,13,"B7BDC9");
        Label(g,"v1.1.0",399,421,12,"A6AFBA");
    }
    [STAThread] static void Main(){
        SetProcessDPIAware();
        Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
        bool first;
        using(var m=new Mutex(true,@"Local\TiltCursorControl1",out first)){
            if(!first)return;
            using(var form=new PanelApp()){
                Application.Run(form);

            }
        }
    }
}



