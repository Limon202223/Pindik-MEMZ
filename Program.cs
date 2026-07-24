using System;
using System.Diagnostics;
using System.Drawing;
using System.Media;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

static class Win32
{
    [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
    [DllImport("user32.dll")] public static extern bool GetCursorPos(out POINT p);
    [DllImport("user32.dll")] public static extern IntPtr GetDesktopWindow();
    [DllImport("user32.dll")] public static extern IntPtr GetDC(IntPtr h);
    [DllImport("user32.dll")] public static extern int ReleaseDC(IntPtr h, IntPtr dc);
    [DllImport("gdi32.dll")]  public static extern bool StretchBlt(IntPtr d,int dx,int dy,int dw,int dh,IntPtr s,int sx,int sy,int sw,int sh,uint rop);
    [DllImport("gdi32.dll")]  public static extern bool BitBlt(IntPtr d,int dx,int dy,int dw,int dh,IntPtr s,int sx,int sy,uint rop);
    [DllImport("user32.dll")] public static extern bool InvertRect(IntPtr dc, ref RECT r);
    [DllImport("user32.dll")] public static extern int GetSystemMetrics(int i);
    [DllImport("user32.dll")] public static extern short GetAsyncKeyState(int vKey);

    public const uint SRCCOPY    = 0x00CC0020;
    public const int  VK_ESCAPE  = 0x1B;
    public const int  VK_CONTROL = 0x11;
    public const int  VK_MENU    = 0x12;
    public const int  VK_X       = 0x58;

    [StructLayout(LayoutKind.Sequential)] public struct POINT { public int X, Y; }
    [StructLayout(LayoutKind.Sequential)] public struct RECT  { public int L,T,R,B; }

    public static int ScreenW => GetSystemMetrics(0);
    public static int ScreenH => GetSystemMetrics(1);
    public static bool KeyDown(int vk)    => (GetAsyncKeyState(vk) & 0x8000) != 0;
    public static bool EscPressed()       => KeyDown(VK_ESCAPE);
    public static bool TurboPressed()     => KeyDown(VK_CONTROL) && KeyDown(VK_MENU) && KeyDown(VK_X);
}

static class WinSound
{
    static readonly Random _rng = new();
    public static void PlayRandom()
    {
        try { switch(_rng.Next(5)){ case 0:SystemSounds.Beep.Play();break; case 1:SystemSounds.Exclamation.Play();break; case 2:SystemSounds.Hand.Play();break; case 3:SystemSounds.Question.Play();break; case 4:SystemSounds.Asterisk.Play();break; } } catch{}
    }
    public static void PlayError()       { try{SystemSounds.Hand.Play();}catch{} }
    public static void PlayExclamation() { try{SystemSounds.Exclamation.Play();}catch{} }
}

// ── Edge & Uygulama Açıcı ────────────────────────────────────────────────────
static class Launcher
{
    static readonly Random _rng = new();

    // Sevda papağanı ile ilgili aramalar
    static readonly string[] EdgeSearches = {
        "sevda papağanı nasıl beslenir",
        "sevda papağanı konuşturmak",
        "sevda papağanı renkleri",
        "lovebird parrot care",
        "sevda papağanı yavru",
        "sevda papağanı kafes büyüklüğü",
        "sevda papağanı hastalıkları",
        "sevda papağanı fiyatları 2024",
        "pındık papağan ismi",
        "sevda papağanı ötüşü",
        "lovebird talking training",
        "sevda papağanı türleri",
        "papağan meyve yiyebilir mi",
        "sevda papağanı oyuncakları",
        "papağan vitamin ihtiyacı",
    };

    // Rastgele Windows uygulamaları
    static readonly (string cmd, string args)[] WinApps = {
        ("explorer.exe",        "shell:AppsFolder\\Microsoft.WindowsCalculator_8wekyb3d8bbwe!App"),
        ("explorer.exe",        "shell:AppsFolder\\Microsoft.WindowsStore_8wekyb3d8bbwe!App"),
        ("explorer.exe",        "shell:AppsFolder\\Microsoft.MSPaint_8wekyb3d8bbwe!App"),
        ("explorer.exe",        "shell:AppsFolder\\Microsoft.ScreenSketch_8wekyb3d8bbwe!App"),
        ("explorer.exe",        "shell:AppsFolder\\Microsoft.MicrosoftStickyNotes_8wekyb3d8bbwe!App"),
        ("notepad.exe",         ""),
        ("mspaint.exe",         ""),
        ("calc.exe",            ""),
        ("snippingtool.exe",    ""),
        ("ms-settings:",        ""),   // Ayarlar
        ("ms-clock:",           ""),   // Saat
        ("ms-photos:",          ""),   // Fotoğraflar
    };

    public static void OpenEdge()
    {
        try
        {
            string search = EdgeSearches[_rng.Next(EdgeSearches.Length)];
            string url    = $"https://www.bing.com/search?q={Uri.EscapeDataString(search)}";
            Process.Start(new ProcessStartInfo
            {
                FileName        = "msedge.exe",
                Arguments       = $"--new-window \"{url}\"",
                UseShellExecute = true
            });
        }
        catch
        {
            // msedge bulunamazsa varsayılan tarayıcı
            try
            {
                string search = EdgeSearches[_rng.Next(EdgeSearches.Length)];
                Process.Start(new ProcessStartInfo
                {
                    FileName        = $"https://www.bing.com/search?q={Uri.EscapeDataString(search)}",
                    UseShellExecute = true
                });
            }
            catch { }
        }
    }

    public static void OpenRandomApp()
    {
        try
        {
            var (cmd, args) = WinApps[_rng.Next(WinApps.Length)];
            Process.Start(new ProcessStartInfo
            {
                FileName        = cmd,
                Arguments       = args,
                UseShellExecute = true
            });
        }
        catch { }
    }
}

// ── BSOD ─────────────────────────────────────────────────────────────────────
class BSODForm : Form
{
    public BSODForm()
    {
        FormBorderStyle=FormBorderStyle.None; BackColor=Color.FromArgb(0,120,215);
        TopMost=true; ShowInTaskbar=false;
        var b=SystemInformation.VirtualScreen; Location=new Point(b.X,b.Y); Size=new Size(b.Width,b.Height);
        Controls.Add(new Label{
            AutoSize=false, Dock=DockStyle.Fill, ForeColor=Color.White, BackColor=Color.Transparent,
            Font=new Font("Segoe UI",22), TextAlign=ContentAlignment.MiddleCenter,
            Text="😢\r\n\r\nBilgisayarın bir sorunla karşılaştı.\r\n\r\n" +
                 "Hata: PINDIK_IS_WATCHING_YOU\r\n\r\n%0 tamamlandı\r\n\r\n(Bu sahte — ESC'ye bas! 🦜)"
        });
        WinSound.PlayError();
        var t=new System.Windows.Forms.Timer{Interval=4500};
        t.Tick+=(s,e)=>{t.Stop();Close();}; t.Start();
    }
}

// ── Popup ─────────────────────────────────────────────────────────────────────
class PopupForm : Form
{
    static readonly string[] MSGS = {
        "?retupmoc siht gnisu llitS", "Still using this computer?",
        "!uoY gnitcaW s'kipdniP 🦜",  "Pındık seni izliyor...",
        "HATA: Çok fazla papağan",     "Bu gerçek mi?",
        "AAAAAAAAAAA",                  "?tenretnİ'den ayrıl",
        "Devam etmek istiyor musun?",  "SEN BURADASIN",
        "Pındık > Sen",                "UYANIK misin?",
        "bilgisayarın ağlıyor",        "hata kodu: 🦜",
        "ESC'ye basarsan kurtulursun...",
    };
    static readonly string[] BTNS = {"Tamam","mamaT","Evet","tseveH","Kapat","tapak","???"};
    static readonly Random _rng = new();

    public PopupForm(Screen screen)
    {
        FormBorderStyle=FormBorderStyle.FixedDialog;
        MaximizeBox=false; MinimizeBox=false; TopMost=true; ShowInTaskbar=false;
        BackColor=Color.White; Text=_rng.Next(2)==0?"lol":"!ol";
        Size=new Size(300,130); StartPosition=FormStartPosition.Manual;
        Location=new Point(
            screen.Bounds.X+_rng.Next(0,Math.Max(1,screen.Bounds.Width -300)),
            screen.Bounds.Y+_rng.Next(0,Math.Max(1,screen.Bounds.Height-130))
        );
        var icon=new PictureBox{Image=SystemIcons.Warning.ToBitmap(),Size=new Size(28,28),Location=new Point(12,18),SizeMode=PictureBoxSizeMode.StretchImage};
        var lbl =new Label{Text=MSGS[_rng.Next(MSGS.Length)],Location=new Point(48,18),Size=new Size(230,38),Font=new Font("Segoe UI",9),ForeColor=Color.Black};
        var btn =new Button{Text=BTNS[_rng.Next(BTNS.Length)],Location=new Point(95,62),Size=new Size(110,28),FlatStyle=FlatStyle.System};
        btn.Click+=(s,e)=>{WinSound.PlayRandom();Close();};
        Controls.AddRange(new Control[]{icon,lbl,btn});
        WinSound.PlayExclamation();
    }
}

// ── Kaos Motoru ───────────────────────────────────────────────────────────────
class MEMZEngine
{
    readonly Random _rng   = new();
    volatile bool _running = true;
    volatile bool _turbo   = false;

    bool Check() { if(Win32.EscPressed()){Stop();return false;} _turbo=Win32.TurboPressed(); return _running; }
    int  D(int n,int f) => _turbo?f:n;

    void PopupLoop()
    {
        int wave=0;
        while(Check())
        {
            wave++;
            int count=_turbo?Math.Min(wave,20):Math.Min(1+wave/2,10);
            for(int i=0;i<count&&Check();i++)
            {
                var screen=Screen.AllScreens[_rng.Next(Screen.AllScreens.Length)];
                try{Application.OpenForms[0]?.Invoke(()=>{var f=new PopupForm(screen);f.Show();var t=new System.Windows.Forms.Timer{Interval=_rng.Next(1500,5000)};t.Tick+=(s,e)=>{t.Stop();if(!f.IsDisposed)f.Close();};t.Start();});}catch{}
                Thread.Sleep(D(_rng.Next(150,500),_rng.Next(30,100)));
            }
            Thread.Sleep(D(_rng.Next(600,1600),_rng.Next(100,300)));
        }
    }

    void MouseLoop()
    {
        int phase=0;
        while(Check())
        {
            phase++;
            if(Win32.GetCursorPos(out var p))
            {
                int range=_turbo?400:(phase<20?40:phase<50?100:200);
                Win32.SetCursorPos(Math.Clamp(p.X+_rng.Next(-range,range+1),0,Win32.ScreenW-1),
                                   Math.Clamp(p.Y+_rng.Next(-range,range+1),0,Win32.ScreenH-1));
            }
            Thread.Sleep(D(_rng.Next(50,160),10));
        }
    }

    void InvertLoop()
    {
        int tick=0;
        while(Check())
        {
            tick++;
            Thread.Sleep(_turbo?80:(tick<20?2000:tick<50?900:tick<100?400:150));
            if(!Check())break;
            IntPtr desk=Win32.GetDesktopWindow();IntPtr dc=Win32.GetDC(desk);
            var b=SystemInformation.VirtualScreen;
            var r=new Win32.RECT{L=b.X,T=b.Y,R=b.X+b.Width,B=b.Y+b.Height};
            Win32.InvertRect(dc,ref r);Thread.Sleep(_turbo?30:100);Win32.InvertRect(dc,ref r);
            Win32.ReleaseDC(desk,dc);
        }
    }

    void TunnelLoop()
    {
        while(Check())
        {
            Thread.Sleep(D(_rng.Next(3000,6000),800));
            if(!Check())break;
            IntPtr desk=Win32.GetDesktopWindow();IntPtr dc=Win32.GetDC(desk);
            int w=Win32.ScreenW,h=Win32.ScreenH;
            for(int i=0;i<(_turbo?80:40)&&Check();i++){Win32.StretchBlt(dc,6,6,w-12,h-12,dc,0,0,w,h,Win32.SRCCOPY);Thread.Sleep(_turbo?5:12);}
            Win32.ReleaseDC(desk,dc);
        }
    }

    void ScrollDownLoop()
    {
        while(Check())
        {
            Thread.Sleep(D(_rng.Next(8000,15000),1500));
            if(!Check())break;
            IntPtr desk=Win32.GetDesktopWindow();IntPtr dc=Win32.GetDC(desk);
            int w=Win32.ScreenW,h=Win32.ScreenH;
            for(int i=0;i<(_turbo?120:60)&&Check();i++){Win32.BitBlt(dc,0,3,w,h-3,dc,0,0,Win32.SRCCOPY);Thread.Sleep(_turbo?8:16);}
            Win32.ReleaseDC(desk,dc);
        }
    }

    void ShakeLoop()
    {
        while(Check())
        {
            Thread.Sleep(D(_rng.Next(6000,12000),800));
            if(!Check())break;
            IntPtr desk=Win32.GetDesktopWindow();IntPtr dc=Win32.GetDC(desk);
            int w=Win32.ScreenW,h=Win32.ScreenH,mag=_turbo?30:12;
            for(int i=0;i<(_turbo?60:20)&&Check();i++){Win32.BitBlt(dc,_rng.Next(-mag,mag+1),_rng.Next(-mag,mag+1),w,h,dc,0,0,Win32.SRCCOPY);Thread.Sleep(_turbo?10:30);}
            Win32.ReleaseDC(desk,dc);
        }
    }

    void GlitchLoop()
    {
        while(Check())
        {
            Thread.Sleep(D(_rng.Next(4000,9000),600));
            if(!Check())break;
            IntPtr desk=Win32.GetDesktopWindow();IntPtr dc=Win32.GetDC(desk);
            int w=Win32.ScreenW,h=Win32.ScreenH;
            for(int i=0;i<(_turbo?20:8)&&Check();i++){int y=_rng.Next(0,h-40);Win32.BitBlt(dc,_rng.Next(-80,81),y,w,_rng.Next(10,40),dc,0,y,Win32.SRCCOPY);Thread.Sleep(_turbo?8:20);}
            Win32.ReleaseDC(desk,dc);
        }
    }

    // ── Edge aramaları ────────────────────────────────────────────────────────
    void EdgeLoop()
    {
        Thread.Sleep(5000); // 5sn sonra başla
        while(Check())
        {
            Launcher.OpenEdge();
            Thread.Sleep(D(_rng.Next(12000,20000), _rng.Next(4000,8000)));
        }
    }

    // ── Rastgele Windows uygulamaları ─────────────────────────────────────────
    void AppLoop()
    {
        Thread.Sleep(8000); // 8sn sonra başla
        while(Check())
        {
            Launcher.OpenRandomApp();
            Thread.Sleep(D(_rng.Next(15000,25000), _rng.Next(5000,10000)));
        }
    }

    void BSODLoop()
    {
        Thread.Sleep(18000);
        while(Check())
        {
            try{Application.OpenForms[0]?.Invoke(()=>new BSODForm().Show());}catch{}
            Thread.Sleep(D(_rng.Next(25000,55000),_rng.Next(8000,15000)));
        }
    }

    void SoundLoop()
    {
        while(Check()){Thread.Sleep(D(_rng.Next(1500,5000),400));if(Check())WinSound.PlayRandom();}
    }

    void EscWatcher()
    {
        while(_running)
        {
            if(Win32.EscPressed()){Stop();try{Application.OpenForms[0]?.Invoke(()=>Application.Exit());}catch{}break;}
            Thread.Sleep(50);
        }
    }

    public void Start()
    {
        void Spawn(ThreadStart fn)=>new Thread(fn){IsBackground=true}.Start();
        Spawn(PopupLoop);
        Spawn(MouseLoop);
        Spawn(InvertLoop);
        Spawn(TunnelLoop);
        Spawn(ScrollDownLoop);
        Spawn(ShakeLoop);
        Spawn(GlitchLoop);
        Spawn(EdgeLoop);    // ← Edge papağan aramaları
        Spawn(AppLoop);     // ← Rastgele Windows uygulamaları
        Spawn(BSODLoop);
        Spawn(SoundLoop);
        Spawn(EscWatcher);
    }

    public void Stop()=>_running=false;
}

// ── Ana Form ──────────────────────────────────────────────────────────────────
class MainForm : Form
{
    readonly MEMZEngine _engine=new();
    readonly NotifyIcon _tray;

    public MainForm()
    {
        WindowState=FormWindowState.Minimized;ShowInTaskbar=false;Opacity=0;Size=new Size(1,1);
        _tray=new NotifyIcon{Icon=SystemIcons.Warning,Visible=true,Text="Pındık MEMZ Clean 🦜"};
        var menu=new ContextMenuStrip();
        menu.Items.Add("🛑 Durdur ve Çık",null,(s,e)=>{_engine.Stop();_tray.Visible=false;Application.Exit();});
        _tray.ContextMenuStrip=menu;
        _tray.DoubleClick+=(s,e)=>MessageBox.Show(
            "Pındık MEMZ Clean çalışıyor! 🦜\n\n⛔ Dur: ESC\n⚡ Turbo: Ctrl+Alt+X\n🖱️ Tray → Durdur ve Çık",
            "Pındık MEMZ",MessageBoxButtons.OK,MessageBoxIcon.Information);
        _engine.Start();
        var t=new System.Windows.Forms.Timer{Interval=400};
        t.Tick+=(s,e)=>{t.Stop();try{new PopupForm(Screen.PrimaryScreen!).Show();}catch{}};
        t.Start();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {_engine.Stop();_tray.Visible=false;base.OnFormClosed(e);}
}

// ── Giriş ─────────────────────────────────────────────────────────────────────
static class Program
{
    [STAThread]
    static void Main()
    {
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        if(MessageBox.Show(
            "🦜 Pındık MEMZ Clean\n\n" +
            "HİÇBİR DOSYAN SİLİNMEZ veya ZARAR GÖRMEZz.\n\n" +
            "⛔ DURDURMAK: ESC\n" +
            "⚡ TURBO MOD: Ctrl+Alt+X\n\n" +
            "• Sevda papağanı aramaları Edge'de açılacak\n" +
            "• Rastgele Windows uygulamaları açılacak\n\n" +
            "Başlamak istiyor musun?",
            "Pındık MEMZ Clean 🦜",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)==DialogResult.Yes)
            Application.Run(new MainForm());
    }
}
