using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Glass;

public partial class Widget
{
    enum Phase { Compact, Expanding, Expanded, Collapsing, Pinned }
    Phase phase;
    bool inside, moving, seeking;
    int menus;
    readonly DispatcherTimer opening = new();
    readonly TranslateTransform lift = new();
    readonly ScaleTransform zoom = new();
    readonly ScaleTransform coverScale = new();
    static readonly DependencyProperty RevealProperty = DependencyProperty.Register(
        "Reveal", typeof(double), typeof(Widget), new PropertyMetadata(0d, (d, e) => ((Widget)d).ArrangeGlass((double)e.NewValue)));
    bool Passive => o.Through || o.Game || !IsVisible;
    bool Busy => resume.IsEnabled || moving || seeking || menus > 0 || settings != null || IsMouseCaptureWithin;

    void InitMotion()
    {
        Shell.LayoutTransform = zoom;
        Tile.RenderTransform = coverScale; Transport.RenderTransform = lift;
        Host.MouseEnter += (_, _) => Pointer(true);
        Host.MouseLeave += (_, _) => Pointer(false);
        opening.Tick += (_, _) =>
        {
            opening.Stop();
            if (inside && !Passive && o.Hover && !o.Pin && mode == 0 && !Busy) Resize(1);
        };
        collapse.Tick += (_, _) =>
        {
            collapse.Stop();
            if (CanCollapse) Resize(0);
        };
        LostMouseCapture += (_, _) => Dispatcher.InvokeAsync(Arm);
        Header.MouseLeftButtonDown += (_, e) =>
        {
            if (e.Handled || Passive) return;
            moving = true; CancelTimers();
            var old = new Point(Left, Top);
            try { if (!o.Lock) DragMove(); }
            catch (InvalidOperationException) { }
            finally { moving = false; }
            if ((new Point(Left, Top) - old).Length > 3) Place(true);
            else if (mode == 0) SetMode(1);
            Arm();
        };
        Seek.MouseLeftButtonDown += (_, e) =>
        {
            if (!Seek.IsEnabled) return;
            seeking = Seek.CaptureMouse(); CancelTimers(); Scrub(e.GetPosition(Seek).X); e.Handled = true;
        };
        Seek.MouseMove += (_, e) => { if (seeking) Scrub(e.GetPosition(Seek).X); };
        Seek.MouseLeftButtonUp += (_, e) =>
        {
            if (!seeking) return;
            var ratio = Scrub(e.GetPosition(Seek).X);
            seeking = false; Seek.ReleaseMouseCapture();
            media.Command(Actions.Seek, ratio * media.Length); Arm(); e.Handled = true;
        };
        Seek.LostMouseCapture += (_, _) => { seeking = false; Arm(); };
        foreach (var b in new[] { Play, Next, Prev, Pin, Lyric, Small, Vol, Expand, Prefs, Source, Import })
        {
            b.MouseEnter += (_, _) => Feedback(b, .13, 1.04);
            b.MouseLeave += (_, _) => Feedback(b, 0, 1);
            b.PreviewMouseLeftButtonDown += (_, _) => Feedback(b, .22, .93);
            b.PreviewMouseLeftButtonUp += (_, _) => Feedback(b, b.IsMouseOver ? .13 : 0, 1);
        }
    }
    void Feedback(Button b, double alpha, double scale)
    {
        if (b.Template?.FindName("halo", b) is Border halo)
        {
            var old = halo.Opacity; halo.Opacity = alpha;
            halo.BeginAnimation(OpacityProperty, Motion ? new DoubleAnimation(old, alpha, TimeSpan.FromMilliseconds(115)) { FillBehavior = FillBehavior.Stop } : null);
        }
        if (b.Template?.FindName("press", b) is ScaleTransform t && !t.IsFrozen)
        {
            foreach (var dp in new[] { ScaleTransform.ScaleXProperty, ScaleTransform.ScaleYProperty })
            {
                var old = (double)t.GetValue(dp); t.SetValue(dp, scale);
                t.BeginAnimation(dp, Motion ? new DoubleAnimation(old, scale, TimeSpan.FromMilliseconds(115)) { FillBehavior = FillBehavior.Stop } : null);
            }
        }
    }
    double Scrub(double x)
    {
        var ratio = Math.Clamp(x / Math.Max(1, Seek.ActualWidth), 0, 1);
        Fill.BeginAnimation(WidthProperty, null); Fill.Width = ratio * Seek.ActualWidth;
        return ratio;
    }
    bool CanCollapse => mode > 0 && !inside && !Busy && !Passive && !o.Pin && o.AutoCollapse;
    void CancelTimers() { opening.Stop(); collapse.Stop(); }
    void Pointer(bool entered)
    {
        inside = entered; CancelTimers();
        if (Passive) return;
        if (!inside) { Arm(); return; }
        if (mode == 0 && o.Hover && !o.Pin && !Busy)
        {
            if (phase == Phase.Collapsing) Resize(1);
            else { opening.Interval = TimeSpan.FromMilliseconds(o.OpenDelay); opening.Start(); }
        }
    }
    void Arm()
    {
        collapse.Stop();
        if (!CanCollapse) return;
        collapse.Interval = TimeSpan.FromMilliseconds(o.Delay); collapse.Start();
    }
    void MenuOpened() { menus++; CancelTimers(); }
    void MenuClosed() { menus = Math.Max(0, menus - 1); Arm(); }
    void Flash()
    {
        if (Passive || !o.Flash || o.Pin || !o.AutoCollapse || Busy || mode != 0) return;
        Resize(1); Arm();
    }
    void SetMode(int n)
    {
        o.Mode = n; Resize(o.Game ? 0 : n); Save();
    }
    void Resize(int n)
    {
        CancelTimers();
        double current = (double)GetValue(RevealProperty);
        int old = mode; mode = n;
        zoom.ScaleX = zoom.ScaleY = o.Scale / 100d;
        Lines.Visibility = ShowIf(o.Lyrics); During.FontSize = Math.Min(20, o.Font);
        Expand.Content = n == 2 ? "\uE70E" : "\uE70D"; Pin.Opacity = o.Pin ? 1 : .6;
        Pin.Foreground = o.Pin ? accent : Foreground;
        bool animate = old >= 0 && Motion && Math.Abs(current - n) > .001;
        Host.HorizontalAlignment = o.AnchorRight ? HorizontalAlignment.Right : HorizontalAlignment.Left;
        Host.VerticalAlignment = o.AnchorBottom ? VerticalAlignment.Bottom : VerticalAlignment.Top;
        if (!animate)
        {
            BeginAnimation(RevealProperty, null); SetValue(RevealProperty, (double)n); ArrangeGlass(n);
        }
        else
        {
            var target = SizeFor(n);
            Width = Math.Max(Width, target.Width + 14);
            Height = Math.Max(Height, target.Height + 14);
            phase = n > current ? Phase.Expanding : Phase.Collapsing;
            var animation = new DoubleAnimation(current, n, TimeSpan.FromMilliseconds((n > current ? 350 : 285) * 100d / o.Speed))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut },
                FillBehavior = FillBehavior.HoldEnd
            };
            animation.Completed += (_, _) =>
            {
                if (mode != n) return;
                SetValue(RevealProperty, (double)n); BeginAnimation(RevealProperty, null);
                FinishPhase();
            };
            BeginAnimation(RevealProperty, animation, HandoffBehavior.SnapshotAndReplace);
        }
        if (!animate) FinishPhase();
        if (IsLoaded) { Activity(); Progress(); }
    }
    void FinishPhase()
    {
        if (mode == 0 || mode == 1) Artist.Text = ArtistLabel();
        if (mode == 2) _ = Dispatcher.InvokeAsync(() => Center(false), DispatcherPriority.Loaded);
        Width = Host.Width + 14; Height = Host.Height + 14;
        phase = mode == 0 ? Phase.Compact : o.Pin ? Phase.Pinned : Phase.Expanded;
        Arm(); Progress();
    }
    Size SizeFor(double value)
    {
        double t = Math.Clamp(value, 0, 1), lyrics = Math.Clamp(value - 1, 0, 1);
        return new((274 + 90 * t + 36 * lyrics) * o.Scale / 100d, (52 + 103 * t + (o.Lyrics ? 315 : 90) * lyrics + PreviewHeight * t * (1 - lyrics)) * o.Scale / 100d);
    }
    void ArrangeGlass(double value)
    {
        double t = Math.Clamp(value, 0, 1), lyrics = Math.Clamp(value - 1, 0, 1);
        var size = SizeFor(value);
        Host.Width = size.Width; Host.Height = size.Height;
        double radius = 26 + (o.Radius - 26) * t;
        Shell.CornerRadius = new(radius); Gloss.CornerRadius = Bloom.CornerRadius = new(radius - .8);
        Body.Margin = new(8 + 9 * t, 7 + 6 * t, 12 + 4 * t, 6 + 3 * t);
        Tile.Width = Tile.Height = Header.Height = 36 + 13 * t;
        Cover.CornerRadius = PreviousArt.CornerRadius = new(12 + 2 * t);
        Song.FontSize = 13.4 + 2 * t; Artist.FontSize = 11.4 + 1 * t;
        ActionsBar.Width = 90 * t;
        ActionsBar.ClipToBounds = true;
        ActionsBar.Opacity = Math.Clamp((t - .52) * 2.1, 0, 1);
        Controls.Opacity = Math.Clamp((t - .24) * 1.32, 0, 1);
        Controls.Visibility = ShowIf(t > 0);
        lift.Y = -Math.Min(26, 90 * (1 - t));
        Transport.Opacity = Math.Clamp((t - .72) / .28, 0, 1); Controls.IsHitTestVisible = t > .9;
        Mini.Width = 54 - 12 * t;
        Mini.Opacity = 1 - lyrics;
        PreviewLines.Visibility = ShowIf(PreviewHeight > 0 && t > .7 && lyrics < 1);
        PreviewLines.Height = Math.Max(0, PreviewHeight * t * (1 - lyrics) - 6);
        PreviewLines.Opacity = o.LyricOpacity / 100d * (1 - lyrics);
        More.Visibility = ShowIf(lyrics > 0);
        More.Opacity = lyrics; More.IsHitTestVisible = lyrics > .9;
        Gloss.Opacity = Math.Clamp(o.Shine / 100d * (1 + .35 * Math.Sin(t * Math.PI)), 0, 1);
    }
}
