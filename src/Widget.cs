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
    bool temporary, hidden, dragged;

    string track = "";
    readonly SolidColorBrush accent = new();
    readonly GradientStop left = new(), right = new() { Offset = 1 };
    string T(string en, string ru) => o.Russian ? ru : en;
    static Visibility ShowIf(bool value) => value ? Visibility.Visible : Visibility.Collapsed;
    bool Motion => !o.Reduced && !o.Game && o.Power != 0 && SystemParameters.ClientAreaAnimation && IsVisible;
    Duration Speed => TimeSpan.FromMilliseconds(22000d / o.Speed);
    void Animate(DependencyObject target, DependencyProperty property, double from, double to)
    {
        var a = new DoubleAnimation(from, to, Speed) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }, FillBehavior = FillBehavior.Stop };
        if (target is UIElement e) e.BeginAnimation(property, Motion ? a : null);
        else if (target is Animatable b) b.BeginAnimation(property, Motion ? a : null);
    }
    void ColorTo(Animatable b, DependencyProperty property, Color to)
    {
        var c = (Color)b.GetValue(property); b.SetValue(property, to); b.BeginAnimation(property, Motion ? new ColorAnimation(c, to, Speed) { FillBehavior = FillBehavior.Stop } : null);
    }
    public Widget()
    {
        InitializeComponent();
        media = new(Dispatcher, Update, () => Notify(T("Media request failed", "Ошибка медиасессии"))) { Auto = o.AutoSource };
        var gradient = new LinearGradientBrush { StartPoint = new(0, 0), EndPoint = new(1, .75) }; gradient.GradientStops.Add(left); gradient.GradientStops.Add(right); Shell.Background = gradient;
        Shell.BorderBrush = new LinearGradientBrush(Colors.White, Colors.Transparent, 75) { GradientStops = new() { new(Colors.White, 0), new(Color.FromArgb(55, 255, 255, 255), .48), new(Color.FromArgb(135, 255, 255, 255), 1) } };
        Fill.Background = Play.Background = accent;
        Play.Click += (_, _) => media.Command(Actions.Toggle); Prev.Click += (_, _) => media.Command(Actions.Previous); Next.Click += (_, _) => media.Command(Actions.Next);
        Seek.MouseLeftButtonDown += (_, e) => { if (Seek.ActualWidth > 0) media.Command(Actions.Seek, e.GetPosition(Seek).X / Seek.ActualWidth * media.Length); e.Handled = true; };
        Small.Click += (_, _) => SetMode(0); Expand.Click += (_, _) => SetMode(mode == 2 ? 1 : 2);
        Pin.Click += (_, _) => { o.Pin = !o.Pin; SetMode(mode); };
        MouseEnter += (_, _) => { collapse.Stop(); if (mode == 0 && o.Hover && !o.Pin && !o.Game) { temporary = true; Resize(1); } };
        MouseLeave += (_, _) => { if (temporary) collapse.Start(); };
        collapse.Tick += (_, _) => { collapse.Stop(); if (temporary && !IsMouseOver) { temporary = false; Resize(o.Mode); } };
        Header.MouseLeftButtonDown += (_, e) =>
        {
            dragged = false;
            if (!o.Lock) { var old = new Point(Left, Top); try { DragMove(); } catch (InvalidOperationException) { } dragged = (new Point(Left, Top) - old).Length > 3; if (dragged) Place(true); }
            if (!dragged && mode == 0 && !o.Game) SetMode(1);
        };
        MouseRightButtonUp += (_, _) => Menu();
        Source.Click += (_, _) => Choose(Source);
        timer.Interval = TimeSpan.FromMilliseconds(250); timer.Tick += (_, _) => Progress();
        Loaded += async (_, _) => { Desktop(); Apply(); Place(false); Animate(Host, OpacityProperty, 0, 1); await media.Start(); };
        Closed += (_, _) => { timer.Stop(); collapse.Stop(); media.Dispose(); Shutdown(); };
        IsVisibleChanged += (_, _) => Activity();
        Resize(o.Game ? 0 : o.Mode); Theme();
    }
    void SetMode(int n) { temporary = false; collapse.Stop(); o.Mode = n; Resize(o.Game ? 0 : n); Save(); }
    void Resize(int n)
    {
        int old = mode; mode = n; bool mini = n == 0;
        double scale = o.Scale / 100d, w = (mini ? 300 : n == 1 ? 366 : 412) * scale + 10, h = (mini ? 60 : n == 1 ? 158 : 360) * scale + 10;
        double ow = Width, oh = Height; Width = w; Height = h;
        if (old >= 0 && old != mode && Motion) { Animate(this, WidthProperty, ow, w); Animate(this, HeightProperty, oh, h); Animate(Body, OpacityProperty, .45, 1); }
        Shell.LayoutTransform = new ScaleTransform(scale, scale);
        Shell.CornerRadius = Gloss.CornerRadius = new(mini ? 30 : o.Radius);
        Body.Margin = mini ? new(10, 8, 15, 8) : new(16, 12, 16, 10);
        Cover.Width = Cover.Height = Header.Height = mini ? 42 : 52;
        Cover.CornerRadius = new(mini ? 21 : 14);
        Controls.Visibility = Fav.Visibility = Prefs.Visibility = Expand.Visibility = ShowIf(!mini); Mini.Visibility = ShowIf(mini);
        More.Visibility = ShowIf(n == 2); Lines.Visibility = ShowIf(o.Lyrics); During.FontSize = o.Font;
        Expand.Content = n == 2 ? "\uE70E" : "\uE70D"; Pin.Opacity = o.Pin ? 1 : .55;
        collapse.Interval = TimeSpan.FromMilliseconds(o.Delay);
        if (IsLoaded) { Place(false); Activity(); Progress(); }
    }
    void Theme()
    {
        Color baseColor = o.Light ? Color.FromRgb(246, 248, 255) : Color.FromRgb(13, 15, 25);
        var c = o.Theme switch { 1 => Color.FromRgb(73, 224, 198), 2 => Color.FromRgb(255, 154, 112), _ => Color.FromRgb(164, 150, 255) };
        var p = o.Colors && media.Art != null ? Palette.From(media.Art) : new Palette(c, Color.FromRgb(74, 114, 177), c);
        Color surface(Color a) { var x = Palette.Mix(baseColor, a, o.Light ? .16 : .23); x.A = (byte)Math.Min(255, 2.55 * (o.Opacity + (100 - o.Opacity) * o.Diffuse / 120)); return x; }
        ColorTo(left, GradientStop.ColorProperty, surface(p.Main)); ColorTo(right, GradientStop.ColorProperty, surface(p.Second));
        ColorTo(accent, SolidColorBrush.ColorProperty, Palette.Mix(p.Accent, o.Light ? Colors.Black : Colors.White, o.Light ? .49 : .54));
        Foreground = o.Light ? new SolidColorBrush(Color.FromRgb(19, 22, 32)) : Brushes.White;
        Play.Foreground = o.Light ? Brushes.White : Brushes.Black; During.Foreground = accent;
        Gloss.Opacity = o.Shine / 100d;
    }
    void Update()
    {
        string key = media.Id + "|" + media.Artist + "|" + media.Title;
        if (key != track)
        {
            bool flash = track != "" && o.Flash && o.Mode == 0 && !o.Game && !o.Pin && media.Selected;
            track = key; LoadLyrics(); Animate(Names, OpacityProperty, 0, 1);
            if (flash) { temporary = true; Resize(1); collapse.Stop(); collapse.Start(); }
        }
        if ((Cover.Background as ImageBrush)?.ImageSource != media.Art || Cover.Background == null)
        {
            Cover.Background = media.Art == null ? new SolidColorBrush(Color.FromArgb(42, 160, 160, 190)) : new ImageBrush(media.Art) { Stretch = Stretch.UniformToFill };
            Note.Visibility = ShowIf(media.Art == null); Animate(Cover, OpacityProperty, .2, 1); Theme();
        }
        Song.Text = string.IsNullOrWhiteSpace(media.Title) ? "Yandex Music Glass" : media.Title;
        Artist.Text = media.Selected ? (media.Playing ? "▶  " : "Ⅱ  ") + media.Artist : T("Waiting for music", "Ожидание музыки");
        Names.ToolTip = media.Album;
        Play.Content = media.Playing ? "\uE769" : "\uE768";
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
        timer.IsEnabled = IsVisible && media.Playing && mode > 0;
        AudioState();
    }
    void Progress()
    {
        double s = media.Position;
        string Stamp(double x) => $"{(int)x / 60}:{(int)x % 60:00}";
        Elapsed.Text = Stamp(s); Total.Text = media.Length > 0 ? Stamp(media.Length) : "–:––";
        Fill.Width = media.Length > 0 ? Seek.ActualWidth * s / media.Length : 0;
        if (mode == 2 && o.Lyrics) RenderLyrics(s);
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
        menu.PlacementTarget = b; menu.IsOpen = true;
    }
}

