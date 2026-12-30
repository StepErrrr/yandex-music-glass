using Glass;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Reflection;
using System.Threading;
using Windows.Media.Control;

partial class Tests
{
    static void TestLyrics()
    {
        var track = new SongKey("Тест!", "Артист", "Альбом", 185);
        Assert(track.Match("тест", "Артист", 184.3) && !track.Match("тест", "Другой", 185) && !track.Match("тест", "Артист", 189), "track validation");
        Assert(track.SameAlbum("альбом"), "album match");
        var word = Lrc.Parse("[offset:200]\n[00:02.00]<00:02.00>One <00:02.80>two<00:03.10>")[0];
        Assert(word.Text == "One two" && word.Lit(1.7) == 0 && word.Lit(2) == 4 && word.Lit(3) == 7, "enhanced LRC");
        var yaml = Lrc.Karaoke("lines:\n  - text: One two\n    start_ms: 100\n    words:\n      - text: One\n        start_ms: 100\n      - text: two\n        start_ms: 800");
        Assert(yaml.Length == 1 && yaml[0].Lit(.2) == 4 && yaml[0].Lit(1) == 7, "lyricsfile");
        Assert(Lrc.Karaoke("lines: &a [*a]").Length == 0, "reject aliases");
        Assert(Lrc.Parse("[00:00.01]x")[0].Words == null, "no invented word timestamps");
        Assert(Lrc.Parse("[ar:Artist]\n[ti:Title]").Length == 0, "missing");
        Assert(!new SongKey("", "", "", 0).Searchable, "missing metadata");
        using var c = new CancellationTokenSource(); c.Cancel();
        try { LyricSource.Fetch(track, c.Token).GetAwaiter().GetResult(); Assert(false, "cancel"); } catch (OperationCanceledException) { Assert(true, "cancel"); }
    }
    static async Task LyricsTest(Widget widget, Func<string, object> field, Action<string, object[]> call, string[] args)
    {
        var m = field("media");
        object Get(string name) => m.GetType().GetField(name)!.GetValue(m)!;
        double Pos() => (double)m.GetType().GetProperty("Position")!.GetValue(m)!;
        Line[] Rows() => (Line[])field("lyrics");
        void Command(Actions action, double v = 0) => m.GetType().GetMethod("Command")!.Invoke(m, [action, v]);
        void Select(GlobalSystemMediaTransportControlsSession? session, bool auto) => m.GetType().GetMethod("Select")!.Invoke(m, [session, auto]);
        var prefs = (Options)field("o");
        if (args[0] == "browser")
        {
            var sessions = (GlobalSystemMediaTransportControlsSession[])Get("List");
            var tab = sessions.Single(s => s.SourceAppUserModelId == "Chrome" && s.GetPlaybackInfo().PlaybackStatus == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing);
            var info = await tab.TryGetMediaPropertiesAsync();
            Assert(args.Length == 2 && info.Title == args[1], "verify selected browser track");
            prefs.OnlineLyrics = true; Select(tab, false); await Task.Delay(750);
        }
        if (args[0] == "local")
        {
            // Generated timing markers only. No song lyrics are distributed with tests.
            string path = (string)typeof(Widget).GetMethod("LocalPath", BindingFlags.Static | BindingFlags.NonPublic)!.Invoke(null, [new SongKey("", "", "", 0), false])!;
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            await File.WriteAllTextAsync(path, string.Join("\n", Enumerable.Range(0, 40).Select(i => $"[00:{i:D2}.00]Marker {i:D2}")));
            m.GetType().GetField("Title")!.SetValue(m, "Timing test");
            var renamed = (string)typeof(Widget).GetMethod("LocalPath", BindingFlags.Static | BindingFlags.NonPublic)!.Invoke(null, [new SongKey("Timing test", "", "", 0), false])!;
            File.Move(path, renamed); call("EnsureLyrics", [true]);
        }
        if (args.Contains("previous") && args[0] == "lyrics")
        {
            var title = (string)Get("Title"); var original = Pos();
            try
            {
                Command(Actions.Previous); await Task.Delay(1700);
                if (title == (string)Get("Title")) { Command(Actions.Previous); await Task.Delay(1900); }
                Console.WriteLine("real track changed " + (title != (string)Get("Title")));
                await LyricsTest(widget, field, call, ["lyrics", "transport", "keep"]);
            }
            finally
            {
                if (title != (string)Get("Title")) { Command(Actions.Next); await Task.Delay(1800); }
                if (title == (string)Get("Title")) { Command(Actions.Seek, original); await Task.Delay(500); }
                Console.WriteLine("original track restored " + (title == (string)Get("Title")));
            }
            return;
        }
        call("SetMode", [2]);
        for (int i = 0; i < 100 && (bool)field("loading"); i++) await Task.Delay(150);
        await Task.Delay(650);
        Console.WriteLine($"timed {field("timed")} rows {Rows().Length}, active {field("lastLine")}, position {Pos():F1}");
        Assert((bool)field("timed") && Rows().Length >= 3, "timed lyrics");
        var scroll = (ScrollViewer)widget.FindName("Reader");
        Assert(scroll.IsVisible && scroll.ScrollableHeight > 0, "full document");
        if (args[0] == "local")
        {
            prefs.LyricOffset = 6000; call("Progress", []); await Task.Delay(500);
            Assert((int)field("lastLine") == 6 && scroll.VerticalOffset > 0, "offset and center");
            call("ManualScroll", []); scroll.ScrollToVerticalOffset(0); prefs.LyricOffset = 9500; call("Progress", []);
            await Task.Delay(500); Assert(scroll.VerticalOffset < 1, "manual hold");
            await Task.Delay(4200); Assert(scroll.VerticalOffset > 0, "auto return");
            if (args.Length > 1) Save(Render(widget), Path.Combine(args[1], "lyrics-layout.png"));
        }
        else if (args.Contains("transport") && args[0] == "lyrics")
        {
            var original = Pos(); bool playing = (bool)Get("Playing");
            string title = (string)Get("Title");
            try
            {
                if (playing) Command(Actions.Pause);
                for (int retry = 0; retry < 25 && (bool)Get("Playing"); retry++) await Task.Delay(120);
                await Task.Delay(650);
                var paused = Pos(); await Task.Delay(450);
                Console.WriteLine($"playing {Get("Playing")} pause delta {Pos() - paused:F2}");
                Assert(!(bool)Get("Playing") && Math.Abs(Pos() - paused) < .15, "pause");
                double target = Rows().First(l => l.Time > 15 && l.Time < 100).Time + .25;
                Command(Actions.Seek, target); await Task.Delay(1800);
                m.GetType().GetMethod("Sync")!.Invoke(m, null);
                await Task.Delay(250);
                Console.WriteLine($"seek error {Pos() - target:F2} line {field("lastLine")} expected {Lrc.At(Rows(), target)}");
                Assert(Math.Abs(Pos() - target) < 1 && (int)field("lastLine") == Lrc.At(Rows(), Pos()), "real seek");
                Command(Actions.Play); await Task.Delay(1100); var start = Pos(); await Task.Delay(1100);
                Assert((bool)Get("Playing") && Pos() > start + .45, "resume");
            }
            finally
            {
                if (title == (string)Get("Title"))
                {
                    Command(Actions.Seek, original); await Task.Delay(550);
                    if (playing != (bool)Get("Playing")) Command(playing ? Actions.Play : Actions.Pause);
                    await Task.Delay(500);
                }
            }
        }
        call("SetMode", [1]); await Task.Delay(650);
        Assert(((StackPanel)widget.FindName("PreviewLines")).IsVisible, "three lines");
        call("SetMode", [0]); await Task.Delay(550); call("Progress", []);
        if (Pos() > 0 || args[0] == "local")
        {
            var i = Lrc.At(Rows(), Pos() + prefs.LyricOffset / 1000d);
            if (i >= 0 && Rows()[i].Text != "") Assert(((TextBlock)widget.FindName("Artist")).Text == Rows()[i].Text, "compact line");
        }
        if (args[0] != "local" && !args.Contains("keep"))
        {
            Select(null, false); await Task.Delay(100);
            Assert(Rows().Length == 0 && ((StackPanel)widget.FindName("Book")).Children.Count == 0, "source cleared");
        }
        Console.WriteLine($"lyrics smoke OK ({count})");
    }
}
