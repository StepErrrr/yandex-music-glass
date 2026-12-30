using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using System.Linq;
namespace Glass;

public partial class Widget : Window
{
    Options o = Options.Load();
    readonly Media media;
    readonly DispatcherTimer timer = new(), collapse = new();
    int mode = -1;
    bool hidden, wasPlaying;
    readonly Geometry pauseSymbol = Geometry.Parse("M2,2 Q2,0 4,0 H5 Q7,0 7,2 V16 Q7,18 5,18 H4 Q2,18 2,16 Z M11,2 Q11,0 13,0 H14 Q16,0 16,2 V16 Q16,18 14,18 H13 Q11,18 11,16 Z");
    readonly Geometry playSymbol = Geometry.Parse("M2,2 Q2,0 4,1 L16,8 Q18,9 16,10 L4,17 Q2,18 2,16 Z");

    string track = "";
    readonly SolidColorBrush accent = new();
    readonly GradientStop left = new(), right = new() { Offset = 1 };
    string T(string en, string ru) => o.Russian ? ru : en;
    static Visibility ShowIf(bool value) => value ? Visibility.Visible : Visibility.Collapsed;
    bool Motion => !o.Reduced && !o.Game && o.Power != 0 && SystemParameters.ClientAreaAnimation && IsVisible;
    Duration Speed => TimeSpan.FromMilliseconds(33000d / o.Speed);
    void Animate(DependencyObject target, DependencyProperty property, double from, double to)
    {
        var a = new DoubleAnimation(from, to, Speed) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }, FillBehavior = FillBehavior.Stop };
        if (target is UIElement e) e.BeginAnimation(property, Motion ? a : null);
        else if (target is Animatable b) b.BeginAnimation(property, Motion ? a : null);
    }
    void ColorTo(Animatable b, DependencyProperty property, Color to)
    {
        var c = (Color)b.GetValue(property); b.SetValue(property, to); b.BeginAnimation(property, Motion ? new ColorAnimation(c, to, TimeSpan.FromMilliseconds(48000d / o.Speed)) { FillBehavior = FillBehavior.Stop } : null);
    }
    public Widget()
    {
        InitializeComponent();
        media = new(Dispatcher, Update, () => Notify(T("Media request failed", "Ошибка медиасессии"))) { Auto = o.AutoSource };
        var gradient = new LinearGradientBrush { StartPoint = new(0, 0), EndPoint = new(1, .75) }; gradient.GradientStops.Add(left); gradient.GradientStops.Add(right); Shell.Background = gradient;
        InitMotion();
        Fill.Background = Play.Background = accent;
        Play.Click += (_, _) => media.Command(Actions.Toggle); Prev.Click += (_, _) => media.Command(Actions.Previous); Next.Click += (_, _) => media.Command(Actions.Next);
        Small.Click += (_, _) => { o.Pin = false; SetMode(0); };
        Expand.Click += (_, _) => SetMode(mode == 2 ? 1 : 2);
        Pin.Click += (_, _) => { o.Pin = !o.Pin; SetMode(mode); };
        MouseRightButtonUp += (_, _) => Menu();
        Source.Click += (_, _) => Choose(Source);
        timer.Interval = TimeSpan.FromMilliseconds(250); timer.Tick += (_, _) => Progress();
        Loaded += async (_, _) => { Desktop(); Apply(); Place(false); Animate(Host, OpacityProperty, 0, 1); await media.Start(); };
        Closed += (_, _) => { timer.Stop(); StopLyrics(); CancelTimers(); media.Dispose(); Shutdown(); };
        IsVisibleChanged += (_, _) => { if (!IsVisible) { Notice.BeginAnimation(OpacityProperty, null); inside = false; CancelTimers(); if (IsLoaded) Resize(mode); } else Arm(); Activity(); };
        Resize(o.Game ? 0 : o.Mode); Theme();
    }
    void Theme()
    {
        Color baseColor = o.Light ? Color.FromRgb(246, 248, 255) : Color.FromRgb(13, 15, 25);
        var c = o.Theme switch { 1 => Color.FromRgb(73, 224, 198), 2 => Color.FromRgb(255, 154, 112), _ => Color.FromRgb(164, 150, 255) };
        var p = o.Colors && media.Art != null ? Palette.From(media.Art) : new Palette(c, Color.FromRgb(74, 114, 177), c);
        Color surface(Color a)
        {
            var x = Palette.Mix(baseColor, a, (o.Light ? .09 : .075) + o.Diffuse * .001);
            x.A = (byte)Math.Round(2.55 * o.Opacity); return x;
        }
        var glow = Palette.Mix(p.Main, p.Accent, .56); glow.A = 150;
        ColorTo(Aura, GradientStop.ColorProperty, glow);
        glow.A = 0; ColorTo(Edge, GradientStop.ColorProperty, glow);
        Bloom.Opacity = o.Glow / 110d;
        ColorTo(left, GradientStop.ColorProperty, surface(p.Main)); ColorTo(right, GradientStop.ColorProperty, surface(p.Second));
        ColorTo(accent, SolidColorBrush.ColorProperty, Palette.Mix(p.Accent, o.Light ? Colors.Black : Colors.White, o.Light ? .59 : .65));
        Foreground = o.Light ? new SolidColorBrush(Color.FromRgb(19, 22, 32)) : Brushes.White;
        Play.Foreground = o.Light ? Brushes.White : Brushes.Black; During.Foreground = Foreground; Pin.Foreground = o.Pin ? accent : Foreground;
        Gloss.Opacity = o.Shine / 100d;
    }
    void Update()
    {
        string key = media.Id + "\0" + media.Artist + "\0" + media.Title + "\0" + media.Album;
        if (key != track)
        {
            bool flash = track != "" && media.Title.Length > 0 && media.Selected;
            track = key; Animate(Names, OpacityProperty, 0, 1);
            var slide = new TranslateTransform(); Names.RenderTransform = slide; Animate(slide, TranslateTransform.YProperty, 6, 0);
            if (flash) Flash();
        }
        if ((Cover.Background as ImageBrush)?.ImageSource != media.Art || Cover.Background == null)
        {
            double oldAlpha = PreviousArt.Opacity;
            bool fading = media.Art != null && PreviousArt.Background is ImageBrush && oldAlpha > 0;
            if (!fading) PreviousArt.Background = Cover.Background;
            PreviousArt.Opacity = 0;
            Animate(PreviousArt, OpacityProperty, fading ? oldAlpha : 1, 0);
            Animate(coverScale, ScaleTransform.ScaleXProperty, .9, 1);
            Animate(coverScale, ScaleTransform.ScaleYProperty, .9, 1);
            Cover.Background = media.Art == null ? new SolidColorBrush(Color.FromArgb(42, 160, 160, 190)) : new ImageBrush(media.Art) { Stretch = Stretch.UniformToFill };
            Note.Visibility = ShowIf(media.Art == null); Animate(Cover, OpacityProperty, 0, 1); Theme();
        }
        EnsureLyrics();
        Song.Text = string.IsNullOrWhiteSpace(media.Title) ? "Yandex Music Glass" : media.Title;
        Artist.Text = ArtistLabel();
        Names.ToolTip = media.Album;
        if (wasPlaying != media.Playing) { Animate(Play, OpacityProperty, .55, 1); wasPlaying = media.Playing; }
        PlaybackGlyph.Data = media.Playing ? pauseSymbol : playSymbol;
        Mini.Visibility = ShowIf(media.Playing && o.Style is > 0 and < 4 && !o.Game);
        Play.IsEnabled = Sources.Toggle(media.Allowed, media.Playing);
        Prev.IsEnabled = media.Allowed.HasFlag(Actions.Previous); Next.IsEnabled = media.Allowed.HasFlag(Actions.Next);
        Seek.IsEnabled = media.Allowed.HasFlag(Actions.Seek);
        Source.Content = (media.Auto ? T("Auto", "Авто") : T("Manual", "Вручную")) + "  ·  " + (media.Selected ? media.Id : T("Choose source", "Выбрать источник"));
        if (hidden || o.HideIdle && !media.Playing) { if (IsVisible) Hide(); } else if (!IsVisible) Show();
        Activity(); Progress();
    }
    void Activity()
    {
        if (!IsLoaded || hwnd == IntPtr.Zero) return;
        timer.IsEnabled = IsVisible && media.Playing && (mode > 0 || (o.IslandLyrics && !o.Game && timed));
        var interval = TimeSpan.FromMilliseconds(timed && o.Lyrics && !o.Game ? (hasWords ? 65 : 140) : 250);
        if (timer.Interval != interval) timer.Interval = interval;
        AudioState();
    }
    void Progress()
    {
        double s = media.Position;
        string Stamp(double x) => $"{(int)x / 60}:{(int)x % 60:00}";
        Elapsed.Text = Stamp(s); Total.Text = media.Length > 0 ? Stamp(media.Length) : "–:––";
        if (!seeking)
        {
            double target = media.Length > 0 ? Seek.ActualWidth * s / media.Length : 0;
            double prior = Fill.Width; Fill.Width = target;
            if (Motion && double.IsFinite(prior) && Math.Abs(target - prior) < 5 && media.Playing)
                Fill.BeginAnimation(WidthProperty, new DoubleAnimation(prior, target, timer.Interval) { FillBehavior = FillBehavior.Stop });
            else Fill.BeginAnimation(WidthProperty, null);
        }
        if (o.Lyrics && !o.Game) RenderLyrics(s);
    }
    void Choose(Button b)
    {
        var menu = new ContextMenu();
        void Item(string title, Action click) { var entry = new MenuItem { Header = title.Replace("_", "__") }; entry.Click += (_, _) => click(); menu.Items.Add(entry); }
        Item(T("Automatic · Yandex Music", "Авто · Яндекс Музыка"), () => { o.AutoSource = true; media.Select(null, true); Save(); });
        int i = 0;
        foreach (var s in media.List)
        {
            string id = s.SourceAppUserModelId;
            Item($"{++i}   {id}", () => { o.AutoSource = false; media.Select(s, false); Save(); });
        }
        MenuOpened(); menu.Closed += (_, _) => MenuClosed(); menu.PlacementTarget = b; menu.IsOpen = true;
    }
}
