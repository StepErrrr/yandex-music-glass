using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Glass;

public partial class Widget
{
    Line[] lyrics = [];
    int lastLine = -2, lit = -1;
    bool timed, hasWords, loading;
    CancellationTokenSource? lookup;
    (string Source, SongKey Song, bool Enabled, bool Online, bool Russian)? request;
    readonly DispatcherTimer resume = new() { Interval = TimeSpan.FromSeconds(4) };
    double PreviewHeight => timed && o.Lyrics && o.StandardLyrics ? 74 : 0;
    SongKey CurrentSong => new(media.Title, media.Artist, media.Album, (int)Math.Round(media.Length));
    static string LocalPath(SongKey song, bool legacy = false)
    {
        string identity = song.Artist + "\n" + song.Title + (legacy ? "" : "\n" + song.Album + "\n" + song.Duration);
        return Path.Combine(Options.Folder, "lyrics", Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(identity))) + ".lrc");
    }
    void LyricsInit()
    {
        Import.Click += (_, _) => ImportFile();
        Lyric.Click += (_, _) => ToggleLyrics();
        Lookup.Click += (_, _) =>
        {
            if (!o.OnlineLyrics)
            {
                MenuOpened();
                try
                {
                    if (MessageBox.Show(T("Automatically send the selected track’s title, artist, album and duration to LRCLIB? This includes manually selected browser sessions. No lyrics are saved.",
                        "Автоматически отправлять LRCLIB название, исполнителя, альбом и длительность трека? Это касается и выбранных вручную браузеров. Полученные тексты не сохраняются."), Title, MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
                    o.OnlineLyrics = true; Save();
                }
                finally { MenuClosed(); }
            }
            EnsureLyrics(true);
        };
        Reader.PreviewMouseWheel += (_, _) => ManualScroll();
        Reader.PreviewTouchDown += (_, _) => ManualScroll();
        Reader.SizeChanged += (_, _) =>
        {
            if (timed && Reader.ActualHeight > 0)
            {
                Book.Margin = new(9, Reader.ActualHeight * .4, 9, Reader.ActualHeight * .4);
                _ = Dispatcher.InvokeAsync(() => Center(false), DispatcherPriority.Loaded);
            }
        };
        resume.Tick += (_, _) => { resume.Stop(); Center(true); Arm(); };
    }
    void ToggleLyrics() { o.Lyrics = mode != 2 || !o.Lyrics; SetMode(o.Lyrics ? 2 : 1); EnsureLyrics(); }
    async void ImportFile()
    {
        if (string.IsNullOrWhiteSpace(media.Title)) { Notify(T("Select a track first", "Сначала выберите трек")); return; }
        var key = CurrentSong;
        var dialog = new Microsoft.Win32.OpenFileDialog { Filter = "LRC / TXT|*.lrc;*.txt", CheckFileExists = true };
        MenuOpened();
        try
        {
            if (dialog.ShowDialog() != true) return;
            var data = await ReadLocal(dialog.FileName, CancellationToken.None);
            if ((await Task.Run(() => Lrc.Parse(data))).Length == 0) throw new InvalidDataException();
            var path = LocalPath(key); Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            await File.WriteAllTextAsync(path, data);
            if (key == CurrentSong) { o.Lyrics = true; SetMode(2); EnsureLyrics(true); }
        }
        catch { Notify(T("Use UTF-8 LRC or TXT up to 512 KB", "Нужен LRC или TXT в UTF-8 до 512 КБ")); }
        finally { MenuClosed(); }
    }
    static async Task<string> ReadLocal(string path, CancellationToken token)
    {
        await using var file = File.OpenRead(path);
        if (file.Length > 524288) throw new InvalidDataException();
        byte[] bytes = new byte[file.Length]; await file.ReadExactlyAsync(bytes, token);
        return new UTF8Encoding(false, true).GetString(bytes).TrimStart('\uFEFF');
    }
    void StopLyrics()
    {
        lookup?.Cancel(); lookup?.Dispose(); lookup = null; resume.Stop();
        BeginAnimation(ScrollPositionProperty, null);
        Notice.BeginAnimation(OpacityProperty, null);
    }
    void Status(string text, bool retry = false, bool pending = false)
    {
        loading = pending; Notice.Text = text; Verse.Visibility = Visibility.Visible;
        Lookup.Visibility = ShowIf(retry);
        Lookup.Content = o.OnlineLyrics ? T("Retry · LRCLIB", "Повторить · LRCLIB") : T("Enable online lyrics · LRCLIB", "Включить поиск · LRCLIB");
        Notice.BeginAnimation(OpacityProperty, pending && Motion ? new DoubleAnimation(.47, 1, TimeSpan.FromMilliseconds(680)) { AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever } : null);
    }
    async void EnsureLyrics(bool force = false)
    {
        var song = CurrentSong;
        var key = (media.Id, song, o.Lyrics, o.OnlineLyrics, o.Russian);
        if (!force && request == key) return;
        request = key; StopLyrics();
        bool hadPreview = PreviewHeight > 0;
        lyrics = []; timed = hasWords = false; lastLine = -2; lit = -1;
        Book.Children.Clear(); Book.Margin = new(9, 0, 9, 0);
        Reader.ScrollToTop(); Before.Text = During.Text = After.Text = "";
        Artist.Text = ArtistLabel(); loading = false;
        if (hadPreview && mode == 1) Resize(mode);
        if (!o.Lyrics || string.IsNullOrWhiteSpace(song.Title))
        {
            Status(T("Select a track for lyrics", "Выберите трек для показа текста")); return;
        }
        var cancel = lookup = new CancellationTokenSource(); var token = cancel.Token;
        Status(T("Looking for lyrics…", "Ищем текст…"), false, true);
        try
        {
            string path = LocalPath(song);
            if (!File.Exists(path)) path = LocalPath(song, true);
            Line[] rows = [];
            if (File.Exists(path))
            {
                var input = await ReadLocal(path, token);
                rows = await Task.Run(() => Lrc.Parse(input), token);
            }
            if (rows.Length == 0)
            {
                if (!o.OnlineLyrics) { Status(T("Import LRC or try online lookup", "Добавьте LRC или включите поиск"), true); return; }
                if (!song.Searchable) { Status(T("Missing track details · import LRC", "Недостаточно данных · добавьте LRC")); return; }
                await Task.Delay(350, token);
                rows = await Task.Run(() => LyricSource.Fetch(song, token), token);
            }
            token.ThrowIfCancellationRequested();
            if (rows.Length == 0) { Status(T("No match · import LRC", "Текст не найден · добавьте LRC"), true); return; }
            Status(""); Verse.Visibility = Visibility.Collapsed;
            lyrics = rows; timed = !double.IsNaN(rows[0].Time); hasWords = rows.Any(x => x.Words != null);
            if (timed)
            {
                foreach (var row in rows) Book.Children.Add(new TextBlock
                {
                    Text = row.Text,
                    TextWrapping = TextWrapping.Wrap,
                    TextTrimming = TextTrimming.None,
                    Margin = new(4, 6, 4, 6),
                    FontWeight = FontWeights.SemiBold,
                    Opacity = .38,
                    RenderTransformOrigin = new(0, .5)
                });
            }
            else Book.Children.Add(new TextBlock { Text = string.Join("\n", rows.Select(l => l.Text)), TextTrimming = TextTrimming.None, TextWrapping = TextWrapping.Wrap });
            StyleLyrics();
            if (mode == 1 && PreviewHeight > 0) Resize(mode);
            Activity(); Progress();
            _ = Dispatcher.InvokeAsync(() => Center(false), DispatcherPriority.Loaded);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch
        {
            if (!token.IsCancellationRequested) Status(T("Lyrics unavailable · check connection or file", "Не удалось загрузить текст · проверьте сеть или файл"), true);
        }
    }
    string ArtistLabel() => media.Selected ? (media.Playing ? "▶  " : "Ⅱ  ") + media.Artist : T("Waiting for music", "Ожидание музыки");
    void StyleLyrics()
    {
        Lines.Opacity = o.LyricOpacity / 100d;
        foreach (TextBlock row in Book.Children) row.FontSize = o.Font + 2;
        if (timed) Book.Margin = new(9, Reader.ActualHeight * .4, 9, Reader.ActualHeight * .4);
        lastLine = -2; lit = -1;
        if (IsLoaded) Progress();
    }
    static readonly DependencyProperty ScrollPositionProperty = DependencyProperty.Register("ScrollPosition", typeof(double), typeof(Widget),
        new PropertyMetadata(0d, (d, e) => ((Widget)d).Reader.ScrollToVerticalOffset((double)e.NewValue)));
    void ManualScroll()
    {
        if (!timed) return;
        double pos = Reader.VerticalOffset;
        SetValue(ScrollPositionProperty, pos); BeginAnimation(ScrollPositionProperty, null);
        resume.Stop(); resume.Start(); CancelTimers();
    }
    void Center(bool animate)
    {
        if (!timed || mode != 2 || resume.IsEnabled || lastLine < 0 || lastLine >= Book.Children.Count || Reader.ViewportHeight <= 0) return;
        var row = (TextBlock)Book.Children[lastLine];
        double target = Math.Clamp(row.TranslatePoint(new Point(0, row.ActualHeight / 2), Book).Y + Book.Margin.Top - Reader.ViewportHeight / 2, 0, Reader.ScrollableHeight);
        var current = Reader.VerticalOffset;
        SetValue(ScrollPositionProperty, target);
        BeginAnimation(ScrollPositionProperty, Motion && animate ? new DoubleAnimation(current, target, Speed) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }, FillBehavior = FillBehavior.Stop } : null);
        if (!Motion || !animate) Reader.ScrollToVerticalOffset(target);
    }
    void Highlight(TextBlock row, Line line, int n)
    {
        if (line.Words == null) { row.Text = line.Text; return; }
        row.Inlines.Clear(); row.Inlines.Add(new Run(line.Text[..n]) { Foreground = accent });
        row.Inlines.Add(new Run(line.Text[n..]) { Foreground = Foreground.CloneCurrentValue() });
        row.Inlines.LastInline!.Foreground.Opacity = .52;
    }
    void RenderLyrics(double position)
    {
        if (!timed) return;
        double now = position + o.LyricOffset / 1000d;
        int i = Lrc.At(lyrics, now);
        string Row(int j) => j >= 0 && j < lyrics.Length ? lyrics[j].Text : "";
        if (mode == 0)
        {
            Artist.Text = o.IslandLyrics && Row(i).Length > 0 ? Row(i) : ArtistLabel();
            return;
        }
        if (mode != 0 && Artist.Text != ArtistLabel()) Artist.Text = ArtistLabel();
        if (i != lastLine)
        {
            int old = lastLine; lastLine = i; lit = -1;
            Before.Text = Row(i - 1); During.Text = Row(i); After.Text = Row(i + 1);
            if (mode == 1)
            {
                var slide = new TranslateTransform(); PreviewLines.RenderTransform = slide;
                Animate(slide, TranslateTransform.YProperty, 9, 0);
            }
            for (int j = 0; j < Book.Children.Count; j++)
            {
                var block = (TextBlock)Book.Children[j];
                if (j == old || lyrics[j].Words != null && j != i) block.Text = Row(j);
                double opacity = j == i ? 1 : Math.Abs(i - j) == 1 ? .67 : .38;
                if (block.Opacity != opacity)
                {
                    double was = block.Opacity; block.Opacity = opacity; Animate(block, OpacityProperty, was, opacity);
                }
                if (j == old) block.RenderTransform = Transform.Identity;
                if (j == i)
                {
                    var scale = new ScaleTransform(); block.RenderTransform = scale;
                    Animate(scale, ScaleTransform.ScaleXProperty, .956, 1); Animate(scale, ScaleTransform.ScaleYProperty, .956, 1);
                }
            }
            if (i < 0) { BeginAnimation(ScrollPositionProperty, null); Reader.ScrollToTop(); }
            else Center(true);
        }
        if (i >= 0 && lyrics[i].Words != null)
        {
            int n = lyrics[i].Lit(now); if (n == lit) return; lit = n;
            Highlight(During, lyrics[i], n); Highlight((TextBlock)Book.Children[i], lyrics[i], n);
        }
    }
}
