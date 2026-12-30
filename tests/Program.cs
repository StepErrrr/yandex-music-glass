using Glass;
using System.IO;
using System.Diagnostics;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Runtime.InteropServices;
using System.Windows.Threading;
partial class Tests
{
    static int count;
    static void Assert(bool ok, string name) { if (!ok) throw new Exception(name); count++; }
    [STAThread]
    static int Main(string[] args)
    {
        Options.Folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(Options.Folder);
        try
        {
            var file = Path.Combine(Options.Folder, "settings.json");
            File.WriteAllText(file, "{"); Assert(Options.Load().Scale == 100, "recovery");
            var o = new Options { Russian = false, Scale = 113, Mode = 2 };
            Assert(o.Save(), "write"); Assert(Options.Load().Scale == 113, "restore");
            o.Glow = 65; o.Opacity = 44; o.OpenDelay = 175; o.AutoCollapse = false; o.Save();
            Assert(Options.Load() is { Glow: 65, Opacity: 44, OpenDelay: 175, AutoCollapse: false }, "glass and behavior restore");
            o.Scale = -1; o.Save(); Assert(Options.Load().Scale == 65, "clamp");
            var l = Lrc.Parse("[offset:100]\n[00:02.03][00:05]b\n[00:01.2]a");
            Assert(l.Length == 3 && l[0].Text == "a", "sort");
            Assert(Lrc.At(l, 1) == -1 && Lrc.At(l, 1.91) == 0 && Lrc.At(l, 4.91) == 2, "sync");
            Assert(double.IsNaN(Lrc.Parse("plain")[0].Time), "plain");
            Assert(Sources.Known("ru.yandex.desktop.music.mod") && !Sources.Known("chrome.exe") && !Sources.Known("other-music.exe"), "source");
            Assert(!Sources.Toggle(Actions.Play, true) && Sources.Toggle(Actions.Play, false), "capabilities");
            Assert(Updates.Newer("v0.1.0", Updates.Repo + "/releases/tag/v0.1.0"), "stable");
            Assert(!Updates.Newer("v1.0.0", "https://example.com") && !Updates.Newer("v0.1.0-beta.1", Updates.Repo + "/releases/tag/v0.1.0-beta.1"), "release URL");
            Assert(Bounds.Fit(-1911, -1920, -400, 18) == -1920 && Bounds.Fit(500, 0, 320, 0) == 320, "bounds");
            var p = Palette.From(BitmapSource.Create(1, 1, 96, 96, PixelFormats.Bgra32, null, new byte[] { 0, 0, 255, 255 }, 4));
            Assert(p.Main == Colors.Red, "color");
            var a = new Analyzer(); for (int i = 0; i < 2048; i++) a.Push(MathF.Sin(i * 2 * MathF.PI * 440 / 48000), 48000);
            float[] b = new float[36], w = new float[96]; a.Read(b, w); Console.WriteLine($"peak {b.Max()} index {Array.IndexOf(b, b.Max())}"); Assert(b.Max() > .8 && Array.IndexOf(b, b.Max()) is >= 12 and <= 15, "FFT"); a.Read(b, w); Assert(b.Max() > 0, "FFT retained between frames");
            a.Read(b, w, Environment.TickCount64 + 101); Assert(b.Max() == 0, "silence");
            TestLyrics();
            Console.WriteLine(count + " checks passed");
            if (args.Length > 0)
            {
                new Options { X = 75, Y = 170, Russian = false, AutoSource = args[0] is "live" or "lyrics", OnlineLyrics = args[0] == "lyrics", IslandLyrics = true, Mode = 0, Hover = args[0] == "motion", AutoCollapse = args[0] == "motion", Flash = false, Reduced = args[0] == "shots" }.Save();
                var app = new Application(); var widget = new Widget();
                widget.ContentRendered += async (_, _) => { try { await Smoke(widget, args); app.Shutdown(); } catch (Exception e) { Console.Error.WriteLine(e); app.Shutdown(1); } };
                return app.Run(widget);
            }
            return 0;
        }
        finally { Directory.Delete(Options.Folder, true); }
    }
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int index);
    static async Task Smoke(Widget widget, string[] args)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        object Field(string name) => typeof(Widget).GetField(name, flags)!.GetValue(widget)!;
        void Call(string name, params object[] values) => typeof(Widget).GetMethod(name, flags)!.Invoke(widget, values);
        var handle = new WindowInteropHelper(widget).Handle;
        async Task Sample(string label)
        {
            using var proc = Process.GetCurrentProcess(); var cpu = proc.TotalProcessorTime;
            var clock = Stopwatch.StartNew(); await Task.Delay(6000); proc.Refresh();
            Console.WriteLine($"{label} cpu {100 * (proc.TotalProcessorTime - cpu).TotalSeconds / clock.Elapsed.TotalSeconds / Environment.ProcessorCount:F3}% WS {proc.WorkingSet64 / 1048576d:F1} MiB");
        }
        await Task.Delay(1800);
        Console.WriteLine($"hotkey conflicts: {Field("conflicts")}");
        var media = Field("media");
        object Read(string key) => media.GetType().GetField(key)!.GetValue(media)!;
        Console.WriteLine($"title {Read("Title").ToString()!.Length > 0}, art {Read("Art") != null}, playing {Read("Playing")}, actions {Read("Allowed")}");
        if (args[0] is "lyrics" or "browser" or "local") { await LyricsTest(widget, Field, (name, values) => Call(name, values), args); return; }
        if (args[0] == "motion") { await Motion(widget, Field, (name, values) => Call(name, values)); return; }
        for (int i = 0; i <= 2; i++)
        {
            Call("SetMode", i); await Task.Delay(450);
            Console.WriteLine($"layout {i}: {widget.ActualWidth} x {widget.ActualHeight}"); Assert(Math.Abs(widget.ActualWidth - new[] { 288, 378, 414 }[i]) < 1, "layout " + i);
            if (args[0] == "shots")
            {
                Assert(Read("Title").ToString() == "", "privacy");
                var bmp = new RenderTargetBitmap((int)widget.ActualWidth, (int)widget.ActualHeight, 96, 96, PixelFormats.Pbgra32);
                bmp.Render(widget); var png = new PngBitmapEncoder(); png.Frames.Add(BitmapFrame.Create(bmp));
                using var f = File.Create("assets/mode" + i + ".png"); png.Save(f);
            }
        }
        Call("Game"); await Task.Delay(350); Assert((GetWindowLong(handle, -20) & 32) != 0, "pass through");
        Call("Game"); await Task.Delay(350); Assert((GetWindowLong(handle, -20) & 32) == 0, "pointer recovery");
        if (args[0] == "live")
        {
            await Sample("baseline expanded");
            if (!(bool)Read("Playing") && Sources.Known((string)media.GetType().GetProperty("Id")!.GetValue(media)!))
            {
                void Play(Actions action) => media.GetType().GetMethod("Command")!.Invoke(media, [action, 0d]);
                try
                {
                    Play(Actions.Play); await Task.Delay(1700);
                    if ((bool)Read("Playing"))
                    {
                        Console.WriteLine("capture " + (Field("capture") != null));
                        await Sample("visualizer");
                        if (args.Length > 1 && Field("capture") != null) await RecordAudio((FrameworkElement)Field("scope"));
                        Call("SetMode", 1); await Task.Delay(600);
                        var mini = (Grid)widget.FindName("Mini");
                        var data = (float[])Field("miniScope").GetType().GetField("Bars")!.GetValue(Field("miniScope"))!;
                        Console.WriteLine($"Real signal {data.Max():F3}, visible {mini.IsVisible}");
                        if (args.Length > 1 && mini.IsVisible) Save(Render(mini), Path.Combine(args[1], "signal.png"));
                        await Sample("standard");
                        Call("SetMode", 0); await Task.Delay(500); await Sample("compact playback");
                    }
                }
                finally { if ((bool)Read("Playing")) Play(Actions.Pause); await Task.Delay(800); }
                Console.WriteLine("paused " + !(bool)Read("Playing"));
            }
        }
        Call("Settings"); await Task.Delay(350);
        var settings = (Window)Field("settings");
        if (args[0] == "shots") Save(Render(settings), "assets/preferences.png"); var nav = (ListBox)((DockPanel)settings.Content).Children[1];
        var pane = (StackPanel)((ScrollViewer)((DockPanel)settings.Content).Children[2]).Content;
        var pick = pane.Children.OfType<ComboBox>().Last();
        pick.IsDropDownOpen = true; await Task.Delay(150);
        Assert(pick.ItemContainerGenerator.ContainerFromIndex(1) != null, "picker popup");
        pick.IsDropDownOpen = false;
        var slider = pane.Children.OfType<Slider>().Skip(1).First();
        slider.Value = 48; Assert(((Options)Field("o")).Opacity == 48, "live setting");
        for (int j = 0; j < 7; j++) { nav.SelectedIndex = j; await Task.Delay(80); }
        settings.Close(); Console.WriteLine("UI checks passed");
    }
}
