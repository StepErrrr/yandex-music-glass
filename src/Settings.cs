using System;
using System.IO;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;

namespace Glass;

public partial class Widget
{
    Window? settings;
    const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    static bool Startup() => Registry.CurrentUser.OpenSubKey(RunKey)?.GetValue("YandexMusicGlass") != null;
    void Startup(bool on)
    {
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(RunKey);
            if (on) key.SetValue("YandexMusicGlass", "\"" + Environment.ProcessPath + "\""); else key.DeleteValue("YandexMusicGlass", false);
        }
        catch { Notify(T("Could not change startup", "Не удалось изменить автозапуск")); }
    }
    static void Open(string target) => Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
    void Settings()
    {
        if (settings != null) { settings.Activate(); return; }
        CancelTimers();
        var win = settings = new Window { Title = T("Glass settings", "Настройки Glass"), Width = 650, Height = 590, MinWidth = 540, MinHeight = 400, WindowStartupLocation = WindowStartupLocation.CenterScreen, Background = new SolidColorBrush(Color.FromRgb(22, 23, 35)), Foreground = Brushes.White, FontFamily = FontFamily, FontSize = 14 };
        win.Background = new LinearGradientBrush(Color.FromRgb(39, 40, 65), Color.FromRgb(16, 18, 29), 62);
        var layout = new DockPanel { Margin = new(25) };
        var title = new TextBlock { Text = "Yandex Music Glass", FontSize = 23, FontWeight = FontWeights.SemiBold, Margin = new(0, 0, 0, 20) };
        DockPanel.SetDock(title, Dock.Top); layout.Children.Add(title);
        var nav = new ListBox { Width = 158, Background = Brushes.Transparent, BorderThickness = new(0), Foreground = Brushes.White };
        DockPanel.SetDock(nav, Dock.Left); layout.Children.Add(nav);
        var pane = new StackPanel { Margin = new(22, 0, 12, 16) };
        var scroll = new ScrollViewer { Content = pane, VerticalScrollBarVisibility = ScrollBarVisibility.Auto }; var rail = new Style(typeof(System.Windows.Controls.Primitives.ScrollBar));
        rail.Setters.Add(new Setter(Control.TemplateProperty, FindResource("ScrollRail")));
        scroll.Resources.Add(typeof(System.Windows.Controls.Primitives.ScrollBar), rail);
        layout.Children.Add(scroll); win.Content = layout;
        foreach (string label in new[] { T("Appearance", "Внешний вид"), T("Behavior", "Поведение"), T("Music", "Музыка"), T("Visualizer", "Визуализатор"), T("Performance", "Нагрузка"), T("Hotkeys", "Клавиши"), T("About", "О программе") })
            nav.Items.Add(new ListBoxItem { Content = label, Margin = new(0, 2, 0, 2), Padding = new(12, 10, 12, 10), Template = (ControlTemplate)FindResource("NavItem") });
        void Label(string s) => pane.Children.Add(new TextBlock { Text = s, TextWrapping = TextWrapping.Wrap, Margin = new(0, 8, 0, 7), Opacity = .84 });
        void ButtonRow(string name, Action action)
        {
            var b = new Button { Content = name, Template = (ControlTemplate)FindResource("ActionButton"), Padding = new(12, 7, 12, 7), Margin = new(0, 4, 0, 4), HorizontalAlignment = HorizontalAlignment.Stretch, Background = new SolidColorBrush(Color.FromRgb(207, 201, 255)), BorderThickness = new(0) };
            b.Click += (_, _) => action(); pane.Children.Add(b);
        }
        void Commit() { Apply(); Save(); }
        void Flag(string name, bool value, Action<bool> set)
        {
            var c = new CheckBox { Content = name, IsChecked = value, Template = (ControlTemplate)FindResource("Switch"), Margin = new(0, 7, 0, 7), Foreground = Brushes.White };
            c.Click += (_, _) => { set(c.IsChecked == true); Commit(); }; pane.Children.Add(c);
        }
        void Pick(string name, string[] items, int value, Action<int> set)
        {
            Label(name); var c = new ComboBox { Foreground = Brushes.White, Template = (ControlTemplate)FindResource("Picker"), ItemsSource = items, SelectedIndex = value, Padding = new(8, 5, 8, 5) };
            var itemStyle = new Style(typeof(ComboBoxItem));
            itemStyle.Setters.Add(new Setter(Control.TemplateProperty, FindResource("PickItem")));
            c.ItemContainerStyle = itemStyle;
            c.SelectionChanged += (_, _) => { set(c.SelectedIndex); Commit(); }; pane.Children.Add(c);
        }
        void Range(string name, int value, int min, int max, Action<int> set)
        {
            var text = new TextBlock { Text = name + "   " + value, Margin = new(0, 10, 0, 3) }; pane.Children.Add(text);
            var slider = new Slider { Template = (ControlTemplate)FindResource("Level"), IsMoveToPointEnabled = true, Minimum = min, Maximum = max, Value = value, IsSnapToTickEnabled = true, TickFrequency = max > 500 ? 25 : 1 };
            slider.ValueChanged += (_, _) => { set((int)slider.Value); text.Text = name + "   " + (int)slider.Value; Resize(o.Game ? 0 : mode); Theme(); StyleLyrics(); };
            slider.LostMouseCapture += (_, _) => Save(); pane.Children.Add(slider);
        }
        void Page()
        {
            pane.Children.Clear(); scroll.ScrollToTop();
            switch (nav.SelectedIndex)
            {
                case 0:
                    Pick("Language / Язык", ["English", "Русский"], o.Russian ? 1 : 0, i => { o.Russian = i == 1; Dispatcher.InvokeAsync(() => { win.Close(); Settings(); }); });
                    Flag(T("Light surface", "Светлая тема"), o.Light, v => o.Light = v);
                    Flag(T("Use artwork colors", "Цвета обложки"), o.Colors, v => o.Colors = v);
                    Pick(T("Accent", "Акцент"), [T("Iris", "Ирис"), T("Lagoon", "Лагуна"), T("Peach", "Персик")], o.Theme, i => o.Theme = i);
                    Range(T("Scale %", "Масштаб %"), o.Scale, 65, 180, v => o.Scale = v);
                    Range(T("Opacity %", "Непрозрачность %"), o.Opacity, 25, 92, v => o.Opacity = v);
                    Range(T("Corner radius", "Радиус углов"), o.Radius, 4, 36, v => o.Radius = v);
                    Range(T("Glass tint", "Оттенок стекла"), o.Diffuse, 0, 100, v => o.Diffuse = v);
                    Range(T("Highlight", "Блик"), o.Shine, 0, 100, v => o.Shine = v);
                    Range(T("Ambient glow", "Свечение обложки"), o.Glow, 0, 100, v => o.Glow = v);
                    Label(T("Per-pixel transparency · no desktop blur", "Прозрачное окно без размытия рабочего стола"));
                    Range(T("Animation speed %", "Скорость анимации %"), o.Speed, 50, 200, v => o.Speed = v);
                    Flag(T("Reduce motion", "Меньше движения"), o.Reduced, v => o.Reduced = v); break;
                case 1:
                    Flag(T("Start with Windows", "Запускать с Windows"), Startup(), Startup);
                    Pick(T("Layout · restored at startup", "Режим при запуске"), [T("Island", "Островок"), T("Standard", "Обычный"), T("Expanded", "Расширенный")], o.Mode, i => o.Mode = i);
                    Flag(T("Always on top", "Поверх окон"), o.Top, v => o.Top = v);
                    Flag(T("Pin layout", "Закрепить режим"), o.Pin, v => o.Pin = v);
                    Flag(T("Expand on hover", "Раскрывать при наведении"), o.Hover, v => o.Hover = v);
                    Range(T("Hover delay, ms", "Задержка раскрытия, мс"), o.OpenDelay, 50, 750, v => o.OpenDelay = v);
                    Flag(T("Collapse automatically", "Сворачивать автоматически"), o.AutoCollapse, v => o.AutoCollapse = v);
                    Flag(T("Expand on track change", "Раскрывать при смене трека"), o.Flash, v => o.Flash = v);
                    Range(T("Collapse delay, ms", "Задержка сворачивания, мс"), o.Delay, 250, 10000, v => o.Delay = v);
                    Flag(T("Hide when paused", "Скрывать на паузе"), o.HideIdle, v => o.HideIdle = v);
                    Flag(T("Remember position", "Запоминать положение"), o.Remember, v => o.Remember = v);
                    Flag(T("Lock position", "Запретить перемещение"), o.Lock, v => o.Lock = v);
                    Flag(T("Click through · restore via tray", "Пропуск кликов · вернуть через трей"), o.Through, v => o.Through = v); break;
                case 2:
                    Label(T("Select the browser session manually. Windows cannot identify the active tab. Verify the track before using controls.", "Выберите браузер вручную. Windows не сообщает адрес вкладки. Сверьте трек перед управлением."));
                    var source = new Button { Content = T("Choose session", "Выбрать сеанс"), Padding = new(7) }; source.Click += (_, _) => Choose(source); pane.Children.Add(source);
                    Flag(T("System volume control", "Управление системной громкостью"), o.Volume, v => o.Volume = v);
                    Flag(T("Show lyrics", "Показывать текст"), o.Lyrics, v => o.Lyrics = v);
                    Label(T("Online lookup sends the selected session’s title, artist, album and duration to LRCLIB, including manually selected browsers. Results stay in memory.", "Онлайн-поиск отправляет LRCLIB название, исполнителя, альбом и длительность выбранного трека, в том числе из браузера. Текст остаётся в памяти."));
                    Flag(T("Look up automatically · LRCLIB", "Искать автоматически · LRCLIB"), o.OnlineLyrics, v => o.OnlineLyrics = v);
                    Flag(T("Island · current line", "Островок · текущая строка"), o.IslandLyrics, v => o.IslandLyrics = v);
                    Flag(T("Standard · three lines", "Обычный режим · три строки"), o.StandardLyrics, v => o.StandardLyrics = v);
                    Range(T("Timing, ms (+ earlier)", "Сдвиг, мс (+ раньше)"), o.LyricOffset, -10000, 10000, v => o.LyricOffset = v);
                    Range(T("Lyric opacity %", "Непрозрачность текста %"), o.LyricOpacity, 40, 100, v => o.LyricOpacity = v);
                    Range(T("Text size", "Размер текста"), o.Font, 12, 24, v => o.Font = v);
                    ButtonRow(T("Import LRC or TXT", "Загрузить LRC или TXT"), ImportFile);
                    Label(T("Likes are unavailable via Windows media controls.", "Управление лайками недоступно через Windows.")); break;
                case 3:
                    Label(T("Analyzes all sound on the default output while visible and playing. Audio stays in memory.", "При воспроизведении анализируется весь звук устройства по умолчанию, пока виджет виден. Звук остаётся в памяти."));
                    Pick(T("Style", "Стиль"), [T("Off", "Выключен"), T("Spectrum", "Спектр"), T("Wave", "Волна"), T("Equalizer", "Эквалайзер"), T("Glow", "Свечение")], o.Style, i => { StopAudio(); o.Style = i; });
                    Range(T("Sensitivity", "Чувствительность"), o.Sensitivity, 10, 300, v => o.Sensitivity = v);
                    Range(T("Intensity", "Интенсивность"), o.Intensity, 0, 100, v => o.Intensity = v);
                    Range(T("Frame limit", "Кадры в секунду"), o.Fps, 10, 60, v => o.Fps = v); break;
                case 4:
                    Pick(T("Power profile", "Профиль"), [T("Economy", "Экономия"), T("Balanced", "Баланс"), T("Quality", "Качество")], o.Power, v => o.Power = v);
                    Flag(T("Gaming mode", "Игровой режим"), o.Game, v => o.Game = v);
                    Label(T("Compact, topmost, no visualizer or mouse input. Use the tray or hotkey to leave.", "Компактный режим поверх окон, без визуализации и кликов. Выход через трей или горячую клавишу.")); break;
                case 5:
                    Label(T("Example: Ctrl+Alt+P. Leave blank to disable.", "Пример Ctrl+Alt+P. Пустое поле отключает команду."));
                    for (int i = 0; i < 8; i++)
                    {
                        if (i == 3) continue;
                        int j = i; var box = new TextBox { Text = o.Keys[j], Padding = new(6), Width = 164, MaxLength = 60, HorizontalAlignment = HorizontalAlignment.Right };
                        var row = new DockPanel { Margin = new(0, 4, 0, 4) }; DockPanel.SetDock(box, Dock.Right); row.Children.Add(box);
                        row.Children.Add(new TextBlock { Text = T(en[j], ru[j]), VerticalAlignment = VerticalAlignment.Center }); pane.Children.Add(row);
                        box.LostFocus += (_, _) => { o.Keys[j] = box.Text.Trim(); Commit(); };
                    }
                    ButtonRow(T("Restore shortcuts", "Вернуть сочетания"), () => { o.Keys = new Options().Keys; Commit(); Page(); });
                    if (conflicts != "") Label(T("Unavailable: ", "Заняты или неверны: ") + conflicts); break;
                default:
                    Label("Yandex Music Glass  ·  " + Updates.Version + "\nMIT  ·  NAudio (MIT)  ·  .NET 10\n" + T("Independent of Yandex and Apple.", "Независимый проект, не связан с Яндексом и Apple."));
                    ButtonRow("GitHub", () => Open(Updates.Repo)); ButtonRow(T("Check releases", "Проверить обновления"), () => Check(true));
                    Flag(T("Automatic checks", "Проверять автоматически"), o.Check, v => o.Check = v);
                    Range(T("Interval in days", "Интервал в днях"), o.Interval, 1, 30, v => o.Interval = v);
                    Label(T("Sessions", "Сеансы") + " · " + media.List.Length + "     GPU tier · " + (RenderCapability.Tier >> 16) + "     WASAPI · " + (capture != null ? "ON" : "OFF"));
                    ButtonRow(T("Open data folder", "Папка данных"), () => { Save(); Open(Options.Folder); });
                    ButtonRow(T("Reset preferences", "Сбросить настройки"), () => { if (MessageBox.Show(win, T("Reset preferences?", "Сбросить настройки?"), Title, MessageBoxButton.YesNo) == MessageBoxResult.Yes) { o = new(); media.Select(null, true); Startup(false); Commit(); win.Close(); } }); break;
            }
        }
        nav.SelectionChanged += (_, e) => { if (e.OriginalSource == nav) Page(); }; nav.SelectedIndex = 0;
        win.Closed += (_, _) => { settings = null; Arm(); Save(); }; win.Show();
    }
}
