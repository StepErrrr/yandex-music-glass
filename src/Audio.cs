using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using NAudio.Dsp;

namespace Glass;

public sealed class Analyzer
{
    const int N = 2048;
    readonly Complex[] fft = new Complex[N];
    int index;
    readonly float[] levels = new float[36];
    readonly float[] samples = new float[96];
    public void Push(float x, int hz)
    {
        fft[index].X = (float)(x * FastFourierTransform.HannWindow(index, N)); fft[index].Y = 0;
        if (++index < N) return;
        index = 0;
        lock (levels)
        {
            for (int i = 0; i < samples.Length; i++) samples[i] = fft[N / 2 - 48 + i].X;
            FastFourierTransform.FFT(true, 11, fft);
            for (int i = 0; i < levels.Length; i++)
            {
                int bin(double j) => Math.Clamp((int)(45 * Math.Pow(340, j / levels.Length) * N / hz), 1, N / 2 - 2);
                float peak = 0;
                for (int k = bin(i); k < Math.Max(bin(i) + 1, bin(i + 1)); k++) peak = Math.Max(peak, fft[k].X * fft[k].X + fft[k].Y * fft[k].Y);
                levels[i] = Math.Min(1, MathF.Pow(peak, .22f) * 3.2f);
            }
        }
    }
    public void Read(float[] bars, float[] wave)
    {
        lock (levels) { levels.CopyTo(bars, 0); samples.CopyTo(wave, 0); Array.Clear(levels); Array.Clear(samples); }
    }
}
sealed class Scope : FrameworkElement
{
    public float[] Bars = new float[36], Wave = new float[96];
    public int StyleId;
    public Brush Ink = Brushes.White;
    protected override void OnRender(DrawingContext dc)
    {
        double w = ActualWidth, h = ActualHeight;
        if (h < 1 || w < 1 || StyleId == 0) return;
        if (StyleId == 2)
        {
            var path = new StreamGeometry();
            using (var g = path.Open())
            {
                g.BeginFigure(new(0, h / 2), false, false);
                for (int i = 0; i < Wave.Length; i++) g.LineTo(new(i * w / 95, h * (.5 - .46 * Wave[i])), true, false);
            }
            path.Freeze(); dc.DrawGeometry(null, new Pen(Ink, 1.7), path); return;
        }
        int n = w < 60 ? 7 : StyleId == 3 ? 12 : 36;
        for (int i = 0; i < n; i++)
        {
            double step = w / n, size = Math.Min(6, step * .57), height = Math.Max(2, Bars[i * 36 / n] * h);
            dc.DrawRoundedRectangle(Ink, null, new(i * step + (step - size) / 2, (h - height) / 2, size, height), size / 2, size / 2);
        }
    }
}
public partial class Widget
{
    readonly Scope scope = new(), miniScope = new();
    readonly DispatcherTimer frames = new(), devices = new();
    WasapiLoopbackCapture? capture;
    MMDevice? output;
    Analyzer analyzer = new();
    readonly float[] bins = new float[36], wave = new float[96];
    int failures;
    bool Wanted => IsVisible && o.Style != 0 && !o.Game && media.Playing && mode != 1;
    void AudioInit()
    {
        Mini.Children.Add(miniScope); Large.Children.Add(scope); scope.Ink = miniScope.Ink = accent;
        frames.Tick += (_, _) => Frame();
        devices.Interval = TimeSpan.FromSeconds(5);
        devices.Tick += (_, _) =>
        {
            try
            {
                using var enumerator = new MMDeviceEnumerator(); using var device = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
                if (output?.ID != device.ID) { StopAudio(); AudioState(); }
            }
            catch { StopAudio(); Retry(); }
        };
        Vol.PreviewMouseWheel += (_, e) => ChangeVolume(Math.Sign(e.Delta) * .02f);
        Vol.Click += (_, _) =>
        {
            var menu = new System.Windows.Controls.ContextMenu();
            foreach (int x in new[] { -5, 5 })
            {
                var item = new System.Windows.Controls.MenuItem { Header = T("System volume ", "Громкость системы ") + (x > 0 ? "+" : "") + x + "%" };
                item.Click += (_, _) => ChangeVolume(x / 100f); menu.Items.Add(item);
            }
            menu.PlacementTarget = Vol; menu.IsOpen = true;
        };
    }
    void ChangeVolume(float delta)
    {
        if (!o.Volume) return;
        try
        {
            using var en = new MMDeviceEnumerator(); using var dev = en.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
            var v = dev.AudioEndpointVolume; v.MasterVolumeLevelScalar = Math.Clamp(v.MasterVolumeLevelScalar + delta, 0, 1);
            Vol.ToolTip = T("System volume ", "Громкость системы ") + Math.Round(v.MasterVolumeLevelScalar * 100) + "%";
        }
        catch { Notify(T("No audio output", "Нет устройства вывода")); }
    }
    void StopAudio()
    {
        var c = capture; capture = null; frames.Stop(); devices.Stop();
        try { c?.StopRecording(); c?.Dispose(); } catch { }
        output?.Dispose(); output = null;
        Array.Clear(scope.Bars); Array.Clear(scope.Wave); scope.InvalidateVisual(); miniScope.InvalidateVisual(); Gloss.Opacity = o.Shine / 100d;
    }
    void Retry()
    {
        if (++failures < 5 && Wanted) devices.Start();
        else Notify(T("Audio unavailable", "Аудио недоступно"));
    }
    void AudioState()
    {
        if (!Wanted) { if (capture != null || devices.IsEnabled) StopAudio(); failures = 0; return; }
        frames.Interval = TimeSpan.FromSeconds(1d / (o.Power == 0 ? 10 : Math.Min(o.Fps, o.Power == 1 ? 30 : 60)));
        if (capture != null || devices.IsEnabled || failures >= 5) return;
        try
        {
            using var en = new MMDeviceEnumerator(); output = en.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
            var c = capture = new WasapiLoopbackCapture(output);
            var f = c.WaveFormat; int step = f.BitsPerSample / 8;
            bool ieee = f.Encoding == WaveFormatEncoding.IeeeFloat || f is WaveFormatExtensible ex && ex.SubFormat == new Guid("00000003-0000-0010-8000-00aa00389b71");
            if (!(step == 2 || ieee && step == 4)) throw new NotSupportedException();
            var analysis = analyzer = new();
            c.DataAvailable += (_, e) =>
            {
                for (int i = 0; i + f.BlockAlign <= e.BytesRecorded; i += f.BlockAlign)
                {
                    float sample = 0;
                    for (int j = 0; j < Math.Min(2, (int)f.Channels); j++) sample += ieee ? BitConverter.ToSingle(e.Buffer, i + j * step) : BitConverter.ToInt16(e.Buffer, i + j * step) / 32768f;
                    if (float.IsFinite(sample)) analysis.Push(Math.Clamp(sample / Math.Min(2, (int)f.Channels), -1, 1), f.SampleRate);
                }
            };
            c.RecordingStopped += (_, _) => Dispatcher.InvokeAsync(() => { if (capture == c) { StopAudio(); Retry(); } });
            c.StartRecording(); devices.Start(); frames.Start();
        }
        catch { StopAudio(); Retry(); }
    }
    void Frame()
    {
        failures = 0; analyzer.Read(bins, wave);
        float gain = o.Sensitivity * o.Intensity / 10000f, peak = 0;
        for (int i = 0; i < bins.Length; i++)
        {
            float target = Math.Min(1, bins[i] * gain); ref float b = ref scope.Bars[i]; b += (target - b) * (target > b ? .68f : .16f); peak = Math.Max(peak, b);
        }
        for (int i = 0; i < wave.Length; i++) scope.Wave[i] = Math.Clamp(wave[i] * gain * 3, -1, 1) * .7f + scope.Wave[i] * .3f;
        miniScope.Bars = scope.Bars; miniScope.Wave = scope.Wave;
        scope.StyleId = miniScope.StyleId = o.Style == 4 ? 0 : o.Style;
        if (o.Style == 4) Gloss.Opacity = Math.Min(1, o.Shine / 150d + peak * .65);
        (mode == 0 ? miniScope : scope).InvalidateVisual();
    }
}

