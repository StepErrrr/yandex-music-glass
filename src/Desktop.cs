using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using Forms = System.Windows.Forms;

namespace Glass;

public static class Bounds
{
    public static int Fit(int value, int min, int max, int snap)
    {
        max = Math.Max(min, max);
        return value - min < snap ? min : max - value < snap ? max : Math.Clamp(value, min, max);
    }
}
public partial class Widget
{
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int index);
    [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int index, int style);
    [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int height, uint flags);
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out RectI rect);
    [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h, int id, uint mods, uint vk);
    [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h, int id);
    [StructLayout(LayoutKind.Sequential)] struct RectI { public int L, T, R, B; }
    readonly Forms.NotifyIcon tray = new();
    readonly DispatcherTimer sync = new() { Interval = TimeSpan.FromSeconds(15) };
    IntPtr hwnd;
    bool placed, exiting;
    string conflicts = "";
    readonly string[] en = ["Play / pause", "Next", "Previous", "Like (unavailable)", "Show / hide", "Island", "Lyrics", "Gaming mode"];
    readonly string[] ru = ["Играть / пауза", "Следующий", "Предыдущий", "Лайк недоступен", "Показать / скрыть", "Островок", "Текст", "Игровой режим"];
    void Desktop()
    {
        hwnd = new WindowInteropHelper(this).Handle;
        HwndSource.FromHwnd(hwnd).AddHook(Messages);
        tray.Icon = System.Drawing.Icon.ExtractAssociatedIcon(Environment.ProcessPath!);
        tray.Text = Title; tray.Visible = true;
        tray.MouseUp += (_, e) => { if (e.Button == Forms.MouseButtons.Right) Menu(); else if (e.Button == Forms.MouseButtons.Left) Toggle(); };
        Prefs.Click += (_, _) => Settings();
        AudioInit(); LyricsInit();
        sync.Tick += (_, _) => { media.Refresh(); CheckDue(); }; sync.Start();
        SizeChanged += (_, _) => Place(false);
        SystemEvents.DisplaySettingsChanged += Display; SystemEvents.PowerModeChanged += Power;
        Closing += (_, e) => { if (!exiting) { e.Cancel = true; hidden = true; Hide(); } };
        Dispatcher.InvokeAsync(CheckDue, DispatcherPriority.ApplicationIdle);
    }
    void Display(object? sender, EventArgs e) => Dispatcher.InvokeAsync(() => Place(false));
    void Power(object sender, PowerModeChangedEventArgs e)
    {
        if (e.Mode == PowerModes.Resume) Dispatcher.InvokeAsync(() => { Place(false); StopAudio(); media.Refresh(); });
    }
    void Place(bool snap)
    {
        if (hwnd == IntPtr.Zero || !GetWindowRect(hwnd, out var r)) return;
        int w = r.R - r.L, h = r.B - r.T;
        var area = Forms.Screen.FromHandle(hwnd).WorkingArea;
        if (!placed && !o.Remember) { o.X = o.Y = null; }
        if (snap) { o.X = r.L; o.Y = r.T; }
        if (o.X.HasValue && o.Y.HasValue) area = Forms.Screen.FromPoint(new(o.X.Value, o.Y.Value)).WorkingArea;
        int x = o.X ?? (area.Left + (area.Width - w) / 2), y = o.Y ?? (area.Top + 20);
        if (placed && !snap)
        {
            if (o.AnchorRight) x = area.Right - w;
            if (o.AnchorBottom) y = area.Bottom - h;
        }
        int d = snap ? 18 : 0;
        x = Bounds.Fit(x, area.Left, area.Right - w, d); y = Bounds.Fit(y, area.Top, area.Bottom - h, d);
        if (!placed || snap) { o.X = x; o.Y = y; placed = true; }
        if (x != r.L || y != r.T) SetWindowPos(hwnd, IntPtr.Zero, x, y, 0, 0, 0x15);
        if (snap) { o.AnchorRight = x + w == area.Right; o.AnchorBottom = y + h == area.Bottom; Save(); }
    }
    void Register()
    {
        conflicts = "";
        for (int i = 0; i < 8; i++) UnregisterHotKey(hwnd, 100 + i);
        for (int i = 0; i < 8; i++)
        {
            if (i == 3 || string.IsNullOrWhiteSpace(o.Keys[i])) continue;
            try
            {
                var k = (KeyGesture)new KeyGestureConverter().ConvertFromInvariantString(o.Keys[i])!;
                if (k.Modifiers == 0 || k.Key == Key.None || !RegisterHotKey(hwnd, 100 + i, (uint)k.Modifiers | 0x4000, (uint)KeyInterop.VirtualKeyFromKey(k.Key))) throw new ArgumentException();
            }
            catch { conflicts += o.Keys[i] + " "; }
        }
        if (conflicts != "") Notify(T("Unavailable shortcuts: ", "Недоступные сочетания: ") + conflicts);
    }
    IntPtr Messages(IntPtr w, int msg, IntPtr id, IntPtr data, ref bool handled)
    {
        if (msg == 0x312)
        {
            handled = true;
            switch ((int)id)
            {
                case 100: media.Command(Actions.Toggle); break;
                case 101: media.Command(Actions.Next); break;
                case 102: media.Command(Actions.Previous); break;
                case 104: Toggle(); break;
                case 105: SetMode(mode == 0 ? 1 : 0); break;
                case 106: ToggleLyrics(); break;
                case 107: Game(); break;
            }
        }
        return IntPtr.Zero;
    }
    void Toggle() { hidden = IsVisible; if (hidden) Hide(); else { if (o.HideIdle && !media.Playing) { o.HideIdle = false; Save(); } Show(); } }
    void Game() { o.Game = !o.Game; if (!o.Game) o.Through = false; Apply(); Save(); }
    void Apply()
    {
        Topmost = o.Top || o.Game;
        int style = GetWindowLong(hwnd, -20) | 0x08000000 | 0x80;
        SetWindowLong(hwnd, -20, o.Game || o.Through ? style | 32 : style & ~32);
        CancelTimers();
        Theme(); Resize(o.Game ? 0 : o.Mode); Register();
        Pin.ToolTip = T("Pin layout", "Закрепить режим"); Small.ToolTip = T("Island", "Островок"); Prefs.ToolTip = T("Settings", "Настройки");
        Vol.IsEnabled = o.Volume; Vol.ToolTip = T("System volume · wheel or click", "Громкость системы · колесо или щелчок");
        Fav.ToolTip = T("Windows media sessions do not expose Likes", "Медиасессии Windows не поддерживают лайки");
        Lyric.ToolTip = T("Lyrics", "Текст"); Import.ToolTip = T("Load LRC / TXT", "Загрузить LRC / TXT");
        lastLine = -2; Update();
    }
    void Menu()
    {
        var menu = new Forms.ContextMenuStrip();
        void Item(string s, Action action, bool enabled = true) { var i = menu.Items.Add(s); i.Enabled = enabled; i.Click += (_, _) => Dispatcher.InvokeAsync(action); }
        Item(IsVisible ? T("Hide", "Скрыть") : T("Show", "Показать"), Toggle);
        Item(T(en[0], ru[0]), () => media.Command(Actions.Toggle), Play.IsEnabled);
        Item(T(en[1], ru[1]), () => media.Command(Actions.Next), Next.IsEnabled);
        menu.Items.Add(new Forms.ToolStripSeparator());
        string[] names = [T("Island", "Островок"), T("Standard", "Обычный"), T("Expanded", "Расширенный")];
        for (int i = 0; i < 3; i++) { int j = i; Item((mode == j ? "✓  " : "") + names[j], () => SetMode(j)); }
        Item((o.Game ? "✓  " : "") + T(en[7], ru[7]), Game);
        if (o.Through || o.Game) Item(T("Enable mouse", "Включить мышь"), () => { o.Game = o.Through = false; Apply(); Save(); });
        Item(T("Settings", "Настройки"), Settings); Item(T("Check updates", "Проверить обновления"), () => Check(true));
        Item(T("Exit", "Выход"), () => { exiting = true; Application.Current.Shutdown(); });
        MenuOpened(); menu.Closed += (_, _) => { MenuClosed(); Dispatcher.InvokeAsync(menu.Dispose, DispatcherPriority.Background); };
        menu.Show(Forms.Cursor.Position);
    }
    void Notify(string msg)
    {
        if (!tray.Visible || o.Game) return;
        tray.ShowBalloonTip(3000, Title, msg, Forms.ToolTipIcon.Info);
    }
    void Save() { if (hwnd != IntPtr.Zero && !o.Save()) Notify(T("Could not save settings", "Не удалось сохранить настройки")); }
    void Shutdown()
    {
        sync.Stop(); StopAudio(); SystemEvents.DisplaySettingsChanged -= Display; SystemEvents.PowerModeChanged -= Power;
        for (int i = 0; i < 8; i++) UnregisterHotKey(hwnd, 100 + i);
        tray.Visible = false; tray.Icon?.Dispose(); tray.Dispose(); Save();
    }
}
