using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Glass;

public record Line(double Time, string Text);
public static class Lrc
{
    public static Line[] Parse(string input)
    {
        var lines = new List<Line>(); var plain = new List<Line>(); double offset = 0;
        foreach (string row in input.Replace("\r", "").Split('\n'))
        {
            var off = Regex.Match(row, @"\[offset:([+-]?\d+)\]", RegexOptions.IgnoreCase);
            if (off.Success && int.TryParse(off.Groups[1].Value, out int ms)) { offset = ms / 1000d; continue; }
            const string pattern = @"\[(\d{1,4}):([0-5]\d)(?:[.:](\d{1,3}))?\]";
            var times = Regex.Matches(row, pattern);
            string value = Regex.Replace(row, pattern, "").Trim();
            if (value.Length > 1000) value = value[..1000];
            if (times.Count == 0 && value.Length > 0 && !value.StartsWith('[')) plain.Add(new(-1, value));
            foreach (Match m in times)
            {
                double t = int.Parse(m.Groups[1].Value) * 60 + int.Parse(m.Groups[2].Value) + int.Parse(m.Groups[3].Value.PadRight(3, '0')) / 1000d;
                lines.Add(new(t, value));
            }
            if (lines.Count + plain.Count > 10000) throw new InvalidDataException();
        }
        return lines.Count == 0 ? plain.ToArray() : lines.Select(l => l with { Time = l.Time - offset }).OrderBy(l => l.Time).ToArray();
    }
    public static int At(Line[] lines, double time)
    {
        int lo = 0, hi = lines.Length;
        while (lo < hi) { int mid = (lo + hi) / 2; if (lines[mid].Time <= time) lo = mid + 1; else hi = mid; }
        return lo - 1;
    }
}
public partial class Widget
{
    Line[] lyrics = []; int lastLine = -2;
    string LyricsPath => Path.Combine(Options.Folder, "lyrics", Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(media.Artist + "\n" + media.Title))) + ".lrc");
    readonly ScrollViewer plain = new() { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
    void LyricsInit()
    {
        Lines.Children.Add(plain);
        Import.Click += (_, _) => ImportFile();
        Lyric.Click += (_, _) => ToggleLyrics();
    }
    void ToggleLyrics() { o.Lyrics = mode != 2 || !o.Lyrics; SetMode(o.Lyrics ? 2 : 1); }
    async void ImportFile()
    {
        if (string.IsNullOrWhiteSpace(media.Title)) { Notify(T("Select a track first", "Сначала выберите трек")); return; }
        var path = LyricsPath;
        var dialog = new Microsoft.Win32.OpenFileDialog { Filter = "LRC / TXT|*.lrc;*.txt", CheckFileExists = true };
        if (dialog.ShowDialog() != true) return;
        try
        {
            if (new FileInfo(dialog.FileName).Length > 524288) throw new InvalidDataException();
            var data = await File.ReadAllTextAsync(dialog.FileName, new UTF8Encoding(false, true));
            if (Lrc.Parse(data).Length == 0) throw new InvalidDataException();
            Directory.CreateDirectory(Path.GetDirectoryName(path)!); await File.WriteAllTextAsync(path, data);
            if (path == LyricsPath) { o.Lyrics = true; SetMode(2); LoadLyrics(); }
        }
        catch { Notify(T("Use UTF-8 LRC or TXT up to 512 KB", "Нужен LRC или TXT в UTF-8 до 512 КБ")); }
    }
    async void LoadLyrics()
    {
        lyrics = []; lastLine = -2; plain.Visibility = Visibility.Collapsed; Verse.Visibility = Visibility.Visible;
        var path = LyricsPath;
        try
        {
            if (!File.Exists(path) || new FileInfo(path).Length > 524288) return;
            var data = await File.ReadAllTextAsync(path);
            var parsed = await System.Threading.Tasks.Task.Run(() => Lrc.Parse(data));
            if (path != LyricsPath) return;
            lyrics = parsed; lastLine = -2;
            if (lyrics.Length > 0 && lyrics.All(l => l.Time == -1))
            {
                Verse.Visibility = Visibility.Collapsed; plain.Visibility = Visibility.Visible;
                plain.Content = new TextBlock { Text = string.Join("\n", lyrics.Select(l => l.Text)), TextWrapping = TextWrapping.Wrap, FontSize = o.Font, Foreground = Foreground };
                plain.ScrollToTop();
            }
            Progress();
        }
        catch { Notify(T("Cannot load lyrics", "Ошибка чтения текста")); }
    }
    void RenderLyrics(double seconds)
    {
        int i = Lrc.At(lyrics, seconds); if (i == lastLine) return; lastLine = i;
        string Row(int j) => j >= 0 && j < lyrics.Length ? lyrics[j].Text : "";
        Before.Text = Row(i - 1); After.Text = Row(i + 1);
        During.Text = lyrics.Length == 0 ? T("Import lyrics · LRC or TXT", "Добавьте текст · LRC или TXT") : Row(i);
        var slide = new TranslateTransform(); Verse.RenderTransform = slide; Animate(slide, TranslateTransform.YProperty, 12, 0);
    }
}
