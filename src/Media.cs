using System;
using System.Linq;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Windows.Media.Control;
using Session = Windows.Media.Control.GlobalSystemMediaTransportControlsSession;
using Manager = Windows.Media.Control.GlobalSystemMediaTransportControlsSessionManager;
using Status = Windows.Media.Control.GlobalSystemMediaTransportControlsSessionPlaybackStatus;

namespace Glass;

[Flags] public enum Actions { None = 0, Play = 1, Pause = 2, Toggle = 4, Previous = 8, Next = 16, Seek = 32 }
public static class Sources
{
    public static bool Known(string id) => id.ToLowerInvariant() is "ru.yandex.desktop.music" or "ru.yandex.desktop.music.mod" or "yandexmusic.exe" or "яндекс музыка.exe";
    public static bool Toggle(Actions a, bool playing) => (a & (Actions.Toggle | (playing ? Actions.Pause : Actions.Play))) != 0;
}
sealed class Media(Dispatcher ui, Action changed, Action failed) : IDisposable
{
    Manager? manager;
    Session? current, manual;
    bool closed;
    int revision;
    public Session[] List = [];
    public string Title = "", Artist = "", Album = "";
    public BitmapSource? Art;
    public bool Playing, Auto = true;
    public Actions Allowed;
    public double Length, Min, Max;
    public string Id => current?.SourceAppUserModelId ?? "";
    public bool Selected => current != null;
    double start, rate = 1;
    long tick;
    public double Position => Math.Clamp(start + (Playing ? (Environment.TickCount64 - tick) * rate / 1000 : 0), 0, Length);
    public async Task Start()
    {
        try
        {
            var m = await Manager.RequestAsync();
            if (closed) return;
            manager = m; m.SessionsChanged += Sessions; Refresh();
        }
        catch { failed(); }
    }
    void Sessions(Manager s, SessionsChangedEventArgs a) => ui.InvokeAsync(Refresh);
    public void Select(Session? s, bool auto) { manual = s; Auto = auto; Refresh(); }
    public void Refresh()
    {
        if (manager == null || closed) return;
        try
        {
            List = manager.GetSessions().ToArray();
            if (!List.Contains(manual)) manual = null;
            var next = Auto ? List.FirstOrDefault(x => Sources.Known(x.SourceAppUserModelId)) : manual;
            if (next == current) { if (next == null) changed(); else Sync(); return; }
            Detach(); current = next;
            if (next != null)
            {
                next.MediaPropertiesChanged += Meta; next.PlaybackInfoChanged += State; next.TimelinePropertiesChanged += Time;
                Sync(); Read(next);
            }
            changed();
        }
        catch { Detach(); changed(); failed(); }
    }
    void Detach()
    {
        revision++;
        if (current is { } s) try { s.MediaPropertiesChanged -= Meta; s.PlaybackInfoChanged -= State; s.TimelinePropertiesChanged -= Time; } catch { }
        current = null; Title = Artist = Album = ""; Art = null; Length = Min = Max = start = 0; Playing = false; Allowed = 0;
    }
    void Meta(Session s, MediaPropertiesChangedEventArgs a) => ui.InvokeAsync(() => { if (s == current) Read(s); });
    void State(Session s, PlaybackInfoChangedEventArgs a) => ui.InvokeAsync(Sync);
    void Time(Session s, TimelinePropertiesChangedEventArgs a) => ui.InvokeAsync(Sync);
    async void Read(Session s)
    {
        int token = ++revision;
        try
        {
            var p = await s.TryGetMediaPropertiesAsync();
            if (token != revision || p == null) return;
            Title = p.Title; Artist = p.Artist; Album = p.AlbumTitle; Art = null; Sync();
            if (p.Thumbnail == null) return;
            using var stream = await p.Thumbnail.OpenReadAsync();
            if (stream.Size > 8 * 1024 * 1024 || stream.Size == 0) return;
            using var input = stream.AsStreamForRead();
            using var buffer = new MemoryStream();
            byte[] bytes = new byte[(int)stream.Size]; await input.ReadExactlyAsync(bytes); buffer.Write(bytes);
            var image = await Task.Run(() =>
            {
                buffer.Position = 0; var b = new BitmapImage(); b.BeginInit(); b.CacheOption = BitmapCacheOption.OnLoad;
                b.DecodePixelWidth = 160; b.DecodePixelHeight = 160; b.StreamSource = buffer; b.EndInit(); b.Freeze(); return b;
            });
            if (token == revision) { Art = image; changed(); }
        }
        catch { if (token == revision) failed(); }
    }
    public void Sync()
    {
        if (current is not { } s) return;
        try
        {
            var p = s.GetPlaybackInfo(); var t = s.GetTimelineProperties(); var c = p.Controls;
            Playing = p.PlaybackStatus == Status.Playing; rate = p.PlaybackRate ?? 1;
            Length = Math.Max(0, t.EndTime.TotalSeconds); Min = Math.Max(0, t.MinSeekTime.TotalSeconds);
            Max = t.MaxSeekTime.TotalSeconds > 0 ? Math.Min(Length, t.MaxSeekTime.TotalSeconds) : Length;
            start = t.Position.TotalSeconds; tick = Environment.TickCount64;
            if (Playing) start += Math.Clamp((DateTimeOffset.UtcNow - t.LastUpdatedTime).TotalSeconds, 0, 86400) * rate;
            Allowed = (c.IsPlayEnabled ? Actions.Play : 0) | (c.IsPauseEnabled ? Actions.Pause : 0) | (c.IsPlayPauseToggleEnabled ? Actions.Toggle : 0) |
             (c.IsPreviousEnabled ? Actions.Previous : 0) | (c.IsNextEnabled ? Actions.Next : 0) | (c.IsPlaybackPositionEnabled && Max > Min ? Actions.Seek : 0);
            changed();
        }
        catch { Allowed = 0; Playing = false; changed(); }
    }
    public async void Command(Actions a, double seconds = 0)
    {
        if (current is not { } s) return;
        if (a == Actions.Toggle && !Allowed.HasFlag(a)) a = Playing ? Actions.Pause : Actions.Play;
        if (!Allowed.HasFlag(a)) return;
        try
        {
            bool ok = a switch
            {
                Actions.Play => await s.TryPlayAsync(),
                Actions.Pause => await s.TryPauseAsync(),
                Actions.Toggle => await s.TryTogglePlayPauseAsync(),
                Actions.Next => await s.TrySkipNextAsync(),
                Actions.Previous => await s.TrySkipPreviousAsync(),
                Actions.Seek => await s.TryChangePlaybackPositionAsync(TimeSpan.FromSeconds(Math.Clamp(seconds, Min, Max)).Ticks),
                _ => false
            };
            if (!ok) failed();
            if (s == current && ok && a == Actions.Seek) { start = seconds; tick = Environment.TickCount64; changed(); }
        }
        catch { failed(); }
    }
    public void Dispose() { closed = true; if (manager != null) manager.SessionsChanged -= Sessions; Detach(); }
}

