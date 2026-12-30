using Glass;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

partial class Tests
{
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    static RenderTargetBitmap Render(FrameworkElement element)
    {
        var b = new RenderTargetBitmap((int)Math.Ceiling(element.ActualWidth), (int)Math.Ceiling(element.ActualHeight), 96, 96, PixelFormats.Pbgra32);
        b.Render(element);
        return b;
    }
    static void Save(BitmapSource b, string path)
    {
        var encoder = new PngBitmapEncoder(); encoder.Frames.Add(BitmapFrame.Create(b));
        using var stream = File.Create(path); encoder.Save(stream);
    }
    static BitmapSource Scene(Widget widget, int background = 2)
    {
        var drawing = new DrawingVisual();
        using (var dc = drawing.RenderOpen())
        {
            Brush paper = background switch
            {
                0 => Brushes.White,
                1 => new SolidColorBrush(Color.FromRgb(15, 18, 29)),
                _ => new LinearGradientBrush(new GradientStopCollection {
                    new(Color.FromRgb(23,39,65),0),new(Color.FromRgb(101,123,170),.32),
                    new(Color.FromRgb(107,73,137),.58),new(Color.FromRgb(216,141,118),1)}, 27)
            };
            dc.DrawRectangle(paper, null, new Rect(0, 0, 430, 210));
            if (background == 2) dc.DrawEllipse(new SolidColorBrush(Color.FromArgb(52, 190, 224, 255)), null, new Point(82, 196), 109, 150);
            var shot = Render(widget); dc.DrawImage(shot, new Rect(24, 18, shot.PixelWidth, shot.PixelHeight));
        }
        var image = new RenderTargetBitmap(430, 210, 96, 96, PixelFormats.Pbgra32);
        image.Render(drawing); return image;
    }
    static void SaveGif(GifBitmapEncoder gif, List<ushort> delays, string path)
    {
        // WIC drops frame delays during palette conversion. Restore them in graphics control blocks.
        using var buffer = new MemoryStream(); gif.Save(buffer);
        byte[] raw = buffer.ToArray();
        int at = 13 + ((raw[10] & 128) != 0 ? 3 << (1 + (raw[10] & 7)) : 0);
        int start = at, index = 0;
        while (at < raw.Length && raw[at] != 0x3b)
        {
            if (raw[at] == 0x21)
            {
                if (raw[at + 1] == 0xf9)
                {
                    BitConverter.GetBytes(delays[index++]).CopyTo(raw, at + 4);
                }
                at += 2;
            }
            else if (raw[at] == 0x2c)
            {
                byte packed = raw[at + 9]; at += 11;
                if ((packed & 128) != 0) at += 3 << (1 + (packed & 7));
            }
            else throw new InvalidDataException("GIF block");
            while (raw[at] != 0) at += 1 + raw[at];
            at++;
        }
        Assert(index == gif.Frames.Count, "frame durations");
        using (var stream = File.Create(path))
        {
            stream.Write(raw, 0, start);
            stream.Write(Convert.FromHexString("21FF0B4E45545343415045322E300301000000"));
            stream.Write(raw, start, raw.Length - start);
        }

    }
    static async Task RecordAudio(FrameworkElement scope)
    {
        var gif = new GifBitmapEncoder(); var delays = new List<ushort>();
        for (int i = 0; i < 32; i++)
        {
            await Task.Delay(50);
            var visual = new DrawingVisual();
            using (var dc = visual.RenderOpen())
            {
                dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(28, 30, 50)), null, new Rect(0, 0, 384, 76));
                dc.DrawRectangle(new VisualBrush(scope) { ViewboxUnits = BrushMappingMode.Absolute, Viewbox = new Rect(0, 0, scope.ActualWidth, scope.ActualHeight) }, null, new Rect(20, 18, 344, 40));
            }
            var b = new RenderTargetBitmap(384, 76, 96, 96, PixelFormats.Pbgra32);
            b.Render(visual); gif.Frames.Add(BitmapFrame.Create(b)); delays.Add(5);
        }
        SaveGif(gif, delays, "assets/spectrum.gif");
    }
    static async Task Motion(Widget widget, Func<string, object> field, Action<string, object[]> call)
    {
        var prefs = (Options)field("o");
        // This trace supplies its own pointer events. Ignore unrelated physical mouse movement.
        ((FrameworkElement)widget.FindName("Host")).IsHitTestVisible = false;
        await Task.Delay(100); call("Pointer", [false]); call("Resize", [0]); await Task.Delay(400);
        Assert(!prefs.AutoSource, "isolated scene");
        void Pointer(bool inside) => call("Pointer", [inside]);
        string Phase() => field("phase").ToString()!;
        double x = widget.Left, y = widget.Top;
        var focus = GetForegroundWindow();
        Pointer(true); await Task.Delay(45); Pointer(false); await Task.Delay(170); Assert(Phase() == "Compact", "fly by");
        var gif = new GifBitmapEncoder(); var delays = new List<ushort>(); var widths = new List<int>();
        void Frame(ushort delay)
        {
            int width = (int)((FrameworkElement)widget.FindName("Host")).ActualWidth;
            widths.Add(width);
            var bitmap = Scene(widget); delays.Add(delay);
            var metadata = new BitmapMetadata("gif");
            metadata.SetQuery("/grctlext/Delay", delay);
            gif.Frames.Add(BitmapFrame.Create(bitmap, null, metadata, null));
        }
        var sizes = new HashSet<int>();
        widget.LayoutUpdated += (_, _) => sizes.Add((int)((FrameworkElement)widget.FindName("Host")).ActualWidth);
        Frame(35);
        Pointer(true);
        var clock = System.Diagnostics.Stopwatch.StartNew();
        async Task Record(int ms)
        {
            clock.Restart();
            while (clock.ElapsedMilliseconds < ms) { await Task.Delay(28); Frame(3); }
        }
        await Record(600);
        Assert(Phase() == "Expanded", "hover expansion " + Phase());
        for (int i = 0; i < 3; i++) Save(Scene(widget, i), "assets/surface" + i + ".png");
        var pixels = new byte[4];
        byte Alpha()
        {
            Render(widget).CopyPixels(new Int32Rect(300, 65, 1, 1), pixels, 4, 0); return pixels[3];
        }
        byte first = Alpha(); prefs.Opacity = 32; call("Theme", []); await Task.Delay(550); byte second = Alpha();
        Assert(first > second + 35 && first < 220, "alpha");
        Console.WriteLine($"surface alpha {first} -> {second}");
        prefs.Opacity = 56; call("Theme", []); await Task.Delay(550);
        Pointer(false); await Task.Delay(450); Pointer(true); await Task.Delay(600);
        Assert(Phase() == "Expanded", "cancel leave");
        call("MenuOpened", []); Pointer(false); await Task.Delay(1000); Assert(Phase() == "Expanded", "menu guard");
        call("MenuClosed", []); Frame(84); await Task.Delay(835); await Record(510);
        Assert(Phase() == "Compact", "collapse " + Phase() + " inside=" + field("inside") + " menus=" + field("menus") + " busy=" + widget.IsMouseCaptureWithin);
        Frame(55);
        SaveGif(gif, delays, "assets/motion.gif");
        Assert(sizes.Count > 8 && widths.Any(x => x > 280 && x < 355), "intermediate sizes");
        Console.WriteLine($"motion frames {gif.Frames.Count}, distinct widths {sizes.Count}");
        Assert(Math.Abs(widget.Left - x) < 1 && Math.Abs(widget.Top - y) < 1, "anchor");
        Assert(GetForegroundWindow() != new System.Windows.Interop.WindowInteropHelper(widget).Handle, "no activation");
        Console.WriteLine("foreground unchanged " + (GetForegroundWindow() == focus));
        prefs.Delay = 250;
        Pointer(true); await Task.Delay(550); Pointer(false); await Task.Delay(375); Pointer(true); await Task.Delay(450);
        Assert(Phase() == "Expanded", "reversal");
        prefs.Pin = true; call("Resize", [1]); Pointer(false); await Task.Delay(650); Assert(Phase() == "Pinned", "pin");
        prefs.Pin = false; prefs.Reduced = true; call("Resize", [0]); prefs.Flash = true; call("Flash", []);
        Assert(Phase() == "Expanded", "track flash"); await Task.Delay(400); Assert(Phase() == "Compact", "flash ended");
        prefs.Through = true; Pointer(true); await Task.Delay(250); Assert(Phase() == "Compact", "passive");
        prefs.Through = false; prefs.Hover = false; Pointer(true); await Task.Delay(250); Assert(Phase() == "Compact", "hover disabled");
        Console.WriteLine(count + " checks including motion passed");
    }
}
