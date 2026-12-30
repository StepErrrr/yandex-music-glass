using System;
using System.IO;
using System.Text.Json;
using System.Globalization;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Linq;
using System.Collections.Generic;

namespace Glass;

public sealed class Options
{
    public static string Folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YandexMusicGlass");
    public bool Russian = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ru", Top = true, Hover = true, Pin, Lock, Through, Game, Light, Reduced, Colors = true, Remember = true, HideIdle, Lyrics = true, Flash = true, AutoCollapse = true, Check, AutoSource = true, Volume = true;
    public int Mode = 0, Scale = 100, Opacity = 56, Radius = 24, Diffuse = 42, Glow = 48, Shine = 52, OpenDelay = 125, Speed = 100, Delay = 900, Font = 17, Style = 1, Sensitivity = 100, Intensity = 85, Fps = 30, Power = 1, Theme = 0, Interval = 7;
    public bool OnlineLyrics, IslandLyrics, StandardLyrics = true;
    public int LyricOffset, LyricOpacity = 96;
    public int? X, Y;
    public bool AnchorRight, AnchorBottom;
    public string Skip = "";
    public string[] Keys = ["Ctrl+Alt+P", "Ctrl+Alt+Right", "Ctrl+Alt+Left", "Ctrl+Alt+L", "Ctrl+Alt+Shift+M", "Ctrl+Alt+D", "Ctrl+Alt+T", "Ctrl+Alt+G"];
    public DateTime Last;
    static readonly JsonSerializerOptions json = new() { IncludeFields = true, WriteIndented = true };
    public static Options Load(string? file = null)
    {
        try
        {
            var path = file ?? Path.Combine(Folder, "settings.json");
            if (new FileInfo(path).Length > 65536) return new();
            var o = JsonSerializer.Deserialize<Options>(File.ReadAllText(path), json)!;
            if (o.Keys.Length != 8 || o.Keys.Any(k => k == null || k.Length > 60)) o.Keys = new Options().Keys;
            o.Mode = Math.Clamp(o.Mode, 0, 2); o.Scale = Math.Clamp(o.Scale, 65, 180); o.Style = Math.Clamp(o.Style, 0, 4);
            o.Opacity = Math.Clamp(o.Opacity, 25, 92); o.Radius = Math.Clamp(o.Radius, 4, 36); o.Speed = Math.Clamp(o.Speed, 50, 200);
            o.OpenDelay = Math.Clamp(o.OpenDelay, 50, 750); o.Glow = Math.Clamp(o.Glow, 0, 100);
            o.LyricOffset = Math.Clamp(o.LyricOffset, -10000, 10000);
            o.LyricOpacity = Math.Clamp(o.LyricOpacity, 40, 100);
            o.Delay = Math.Clamp(o.Delay, 250, 10000); o.Font = Math.Clamp(o.Font, 12, 24); o.Fps = Math.Clamp(o.Fps, 10, 60);
            o.Theme = Math.Clamp(o.Theme, 0, 2); o.Power = Math.Clamp(o.Power, 0, 2); o.Interval = Math.Clamp(o.Interval, 1, 30);
            o.Shine = Math.Clamp(o.Shine, 0, 100); o.Diffuse = Math.Clamp(o.Diffuse, 0, 100);
            o.Sensitivity = Math.Clamp(o.Sensitivity, 10, 300); o.Intensity = Math.Clamp(o.Intensity, 0, 100);
            return o;
        }
        catch { return new(); }
    }
    public bool Save(string? file = null)
    {
        try
        {
            string path = file ?? Path.Combine(Folder, "settings.json");
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path + ".tmp", JsonSerializer.Serialize(this, json)); File.Move(path + ".tmp", path, true); return true;
        }
        catch { return false; }
    }
}
public record Palette(Color Main, Color Second, Color Accent)
{
    static readonly Dictionary<BitmapSource, Palette> cache = new();
    public static Color Mix(Color a, Color b, double x) => Color.FromRgb((byte)(a.R * (1 - x) + b.R * x), (byte)(a.G * (1 - x) + b.G * x), (byte)(a.B * (1 - x) + b.B * x));
    public static Palette From(BitmapSource image)
    {
        if (cache.TryGetValue(image, out var hit)) return hit;
        var b = new FormatConvertedBitmap(image, PixelFormats.Bgra32, null, 0);
        var bytes = new byte[b.PixelWidth * b.PixelHeight * 4]; b.CopyPixels(bytes, b.PixelWidth * 4, 0);
        var buckets = new Dictionary<int, List<Color>>();
        for (int i = 0; i < bytes.Length; i += 16)
        {
            var c = Color.FromRgb(bytes[i + 2], bytes[i + 1], bytes[i]); int key = (c.R >> 5) * 64 + (c.G >> 5) * 8 + (c.B >> 5);
            if (!buckets.TryGetValue(key, out var list)) buckets[key] = list = [];
            list.Add(c);
        }
        var colors = buckets.Values.OrderByDescending(g => g.Count).Take(16).Select(g => Color.FromRgb((byte)g.Average(c => c.R), (byte)g.Average(c => c.G), (byte)g.Average(c => c.B))).ToArray();
        var main = colors[0];
        var second = colors.Take(8).MaxBy(c => Math.Abs(main.R - c.R) + Math.Abs(main.G - c.G) + Math.Abs(main.B - c.B));
        var accent = colors.MaxBy(c => Math.Max(c.R, Math.Max(c.G, c.B)) - Math.Min(c.R, Math.Min(c.G, c.B)));
        if (cache.Count >= 8) cache.Clear();
        return cache[image] = new(main, Mix(main, second, .45), Mix(accent, main, .2));
    }
}
