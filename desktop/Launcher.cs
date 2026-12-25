using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Web.WebView2.Core;

sealed class Launcher : Form
{
    readonly string root = AppDomain.CurrentDomain.BaseDirectory;
    readonly Color dark = Color.FromArgb(13,18,25), muted = Color.FromArgb(170,184,199), gold = Color.FromArgb(255,174,83);
    WebView2 view;
    UdpClient channel;
    IPEndPoint target;
    Button play;
    Label info;
    Process player;
    string token;
    int sequence;
    bool ready;
    readonly Timer clock=new Timer { Interval=30 };
    [STAThread]
    static void Main(){
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new Launcher());
    }
    Launcher(){
        Text="Protocol: IronWall   /   控制中心";
        FormBorderStyle=FormBorderStyle.FixedSingle;
        MaximizeBox=false;
        AutoScaleMode=AutoScaleMode.None;
        StartPosition=FormStartPosition.CenterScreen;
        BackColor=dark;
        Font=new Font("Microsoft YaHei UI",10,GraphicsUnit.Point);
        clock.Tick+=Tick;
        ShowModes();
    }
    Label Caption(string text,int x,int y,int w,int h,int size,Color color,bool bold=false){
        var l=new Label { Text=text, ForeColor=color,Bounds=new Rectangle(x,y,w,h),
            Font=new Font("Microsoft YaHei UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel),
            TextAlign=ContentAlignment.MiddleLeft };
        Controls.Add(l);return l;
    }
    Button ActionButton(string text,int x,int y,int w,int h,EventHandler handler,bool primary=false){
        var b=new Button { Text=text,Bounds=new Rectangle(x,y,w,h),FlatStyle=FlatStyle.Flat,
            TextAlign=ContentAlignment.MiddleLeft,Padding=new Padding(15,0,0,0),Cursor=Cursors.Hand,
            ForeColor=primary?dark:Color.White,BackColor=primary?gold:Color.FromArgb(32,42,55),
            Font=new Font("Microsoft YaHei UI",16,FontStyle.Bold,GraphicsUnit.Pixel) };
        b.FlatAppearance.BorderSize=0;
        b.FlatAppearance.MouseOverBackColor=primary?Color.FromArgb(255,196,122):Color.FromArgb(53,70,89);
        b.Click+=handler;Controls.Add(b);return b;
    }
    void Clear(){
        while(Controls.Count>0){ var img=Controls[0] as PictureBox; if(img!=null && img.Image!=null) img.Image.Dispose(); Controls[0].Dispose(); }
        view=null;
    }
    void ShowModes(){
        ready=false;Clear();ClientSize=new Size(852,520);
        Controls.Add(new PictureBox {Image=new Bitmap(Path.Combine(root,"poster.jpg")),Bounds=new Rectangle(0,0,348,520),SizeMode=PictureBoxSizeMode.Zoom});
        Caption("PROTOCOL    /    IRONWALL",386,27,440,24,14,gold,true);
        Caption("选择操作方式",384,55,440,52,31,Color.White,true);
        ActionButton("01     键盘与鼠标",386,128,426,50,(s,e)=>Launch("keyboard"),true);
        Caption("鼠标布防和射击  ·  G 切换视角  ·  WASD 移动",389,180,440,33,14,muted);
        ActionButton("02     电脑摄像头",386,233,426,50,(s,e)=>Camera());
        Caption("先预览双手，再进入游戏。所有识别均在本机完成。",389,285,440,33,14,muted);
        ActionButton("03     Leap Motion",386,338,426,50,(s,e)=>Launch("leap"));
        Caption("连接 Leap Motion 控制器并启动 Ultraleap 手部追踪。",389,390,445,33,14,muted);
        Caption("退出游戏后可重新选择模式。",389,465,424,26,13,muted);
    }
    async void Camera(){
        Clear();ClientSize=new Size(866,600);
        Caption("WEBCAM   /   02",536,24,300,28,14,gold,true);
        Caption("摄像头校准",534,56,312,44,27,Color.White,true);
        Caption("开启左侧相机，确认骨架贴合后再进入游戏。只传递手势和位置，不传视频。",536,110,300,68,15,muted);
        Caption("指挥模式",536,194,306,28,17,gold,true);
        Caption("默认右手食指定位，捏合时吸附附近空位。双拳握住约 0.3 秒切换视角，随后张开双手。",536,223,300,69,15,Color.White);
        Caption("驾驶舱",536,301,306,28,17,gold,true);
        Caption("主手左右转向，上下前进后退。单手捏合发射导弹，双手捏合喷火。任一手比 V 约 0.2 秒释放电球，左下角显示冷却。",536,329,302,85,15,Color.White);
        info=Caption("正在加载识别组件…",536,418,304,57,14,muted);
        play=ActionButton("进入游戏",536,488,178,50,(s,e)=>Launch("webcam"),true);
        play.Enabled=false;
        ActionButton("返回",726,488,106,50,(s,e)=>ShowModes());
        Caption("游戏中按 F8 暂停或恢复手势输入。",536,550,316,31,13,muted);
        try{
            var preview=new WebView2 {Bounds=new Rectangle(6,8,508,584),DefaultBackgroundColor=dark};
            view=preview;Controls.Add(preview);
            var options=new CoreWebView2EnvironmentOptions("--disable-background-timer-throttling --disable-renderer-backgrounding --disable-backgrounding-occluded-windows");
            var env=await CoreWebView2Environment.CreateAsync(null,Path.Combine(Path.GetTempPath(),"IronWall-WebView2"),options);
            if(preview.IsDisposed)return;
            await preview.EnsureCoreWebView2Async(env);
            if(preview.IsDisposed)return;
            var web=preview.CoreWebView2;
            web.Settings.AreDefaultContextMenusEnabled=false;
            web.Settings.AreDevToolsEnabled=false;
            web.SetVirtualHostNameToFolderMapping("ironwall.example",Path.Combine(root,"Camera"),CoreWebView2HostResourceAccessKind.DenyCors);
            web.NavigationStarting+=(s,e)=>{if(e.Uri!="https://ironwall.example/index.html")e.Cancel=true;};
            web.NewWindowRequested+=(s,e)=>e.Handled=true;
            web.PermissionRequested+=(s,e)=>{
                if(e.PermissionKind!=CoreWebView2PermissionKind.Camera || !e.Uri.StartsWith("https://ironwall.example/"))
                    e.State=CoreWebView2PermissionState.Deny;
                e.SavesInProfile=false;
            };
            web.WebMessageReceived+=(s,e)=>{
                if(e.Source!="https://ironwall.example/index.html")return;
                var msg=e.TryGetWebMessageAsString();
                if(msg=="off"){ ready=false;play.Enabled=false;info.Text="相机已关闭。重开相机，或在游戏内用键鼠。";return; }
                if(!msg.StartsWith("frame,") || msg.Length>90)return;
                if(!ready){ready=true;play.Enabled=player==null;info.Text=player==null?"相机已启动。请试试捏合与双拳切换。":"已启动游戏。请保持此窗口开启。";}
                if(channel==null || target==null)return;
                var bytes=Encoding.ASCII.GetBytes(token+","+(++sequence)+","+msg);
                try{channel.Send(bytes,bytes.Length,target);}catch(SocketException){}
            };
            web.Navigate("https://ironwall.example/index.html");
            info.Text="点击左侧「开启摄像头」并允许使用相机。";
        }catch(Exception ex){if(view!=null && !view.IsDisposed)info.Text="相机加载失败，请检查 WebView2。"+ex.Message;}
    }
    void Launch(string mode){
        if(player!=null)return;
        try{
            var start=new ProcessStartInfo(Path.Combine(root,"Final Project.exe"),"-screen-fullscreen 0 -screen-width 1280 -screen-height 720") {
                UseShellExecute=false,WorkingDirectory=root };
            start.EnvironmentVariables["IW_MODE"]=mode;
            if(mode=="webcam"){
                if(!ready)return;
                channel=new UdpClient(new IPEndPoint(IPAddress.Loopback,0));
                token=Guid.NewGuid().ToString("N");
                start.EnvironmentVariables["IW_PORT"]=((IPEndPoint)channel.Client.LocalEndPoint).Port.ToString();
                start.EnvironmentVariables["IW_SESSION"]=token;
            }
            player=Process.Start(start);
            if(mode=="webcam"){
                play.Enabled=false;
                foreach(Control ctl in Controls)if(ctl is Button)ctl.Enabled=false;
                info.Text="游戏运行中，请保持此窗口开启。退出游戏将关闭相机。";
            }else Hide();
            clock.Start();
        }catch(Exception ex){Cleanup();MessageBox.Show(ex.Message,"IronWall");}
    }
    void Tick(object sender,EventArgs e){
        if(player==null || player.HasExited){Cleanup();ShowModes();Show();Activate();return;}
        if(channel==null)return;
        try{
            for(int i=0;i<12 && channel.Available>0;i++){
                IPEndPoint remote=null;
                var message=Encoding.ASCII.GetString(channel.Receive(ref remote));
                if(message!=token+",pilot" && message!=token+",command")continue;
                target=remote;
                view.CoreWebView2.PostWebMessageAsString(message.Substring(token.Length+1));
            }
        }catch(SocketException){}
    }
    void Cleanup(){
        clock.Stop();target=null;sequence=0;
        if(channel!=null)channel.Close();channel=null;
        if(player!=null)player.Dispose();player=null;
    }
    protected override void OnFormClosed(FormClosedEventArgs e){Cleanup();base.OnFormClosed(e);}
}
