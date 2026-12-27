using System;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows;
namespace Glass;

public static class Updates
{
    public const string Repo = "https://github.com/StepErrrr/yandex-music-glass", Version = "0.1.0-beta.2";
    public static bool Newer(string tag, string url)
    {
        if (url != Repo + "/releases/tag/" + tag || !Regex.IsMatch(tag, @"^v\d{1,6}\.\d{1,6}\.\d{1,6}(-beta\.\d{1,6})?\z")) return false;
        var parts = tag[1..].Split('-'); var candidate = System.Version.Parse(parts[0]);
        var current = System.Version.Parse(Version.Split('-')[0]);
        return candidate > current || candidate == current && (parts.Length == 1 || int.Parse(parts[1][5..]) > int.Parse(Version.Split('-')[1][5..]));
    }
}
public partial class Widget
{
    bool checking;
    void CheckDue() { if (o.Check && !o.Game && DateTime.UtcNow - o.Last >= TimeSpan.FromDays(o.Interval)) Check(false); }
    async void Check(bool manual)
    {
        if (checking) return; checking = true;
        try
        {
            o.Last = DateTime.UtcNow; Save();
            using var client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromSeconds(10), MaxResponseContentBufferSize = 1048576 };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("YandexMusicGlass/" + Updates.Version);
            using var doc = JsonDocument.Parse(await client.GetStringAsync("https://api.github.com/repos/StepErrrr/yandex-music-glass/releases?per_page=5"));
            foreach (var release in doc.RootElement.EnumerateArray())
            {
                if (release.GetProperty("draft").GetBoolean()) continue;
                var tag = release.GetProperty("tag_name").GetString()!;
                var url = release.GetProperty("html_url").GetString()!;
                if (!Updates.Newer(tag, url) || !manual && tag == o.Skip) continue;
                var result = MessageBox.Show(tag + "\n" + T("Open release notes and downloads? No skips this version.", "Открыть описание и загрузки? «Нет» пропустит эту версию."), Title, MessageBoxButton.YesNoCancel);
                if (result == MessageBoxResult.Yes) Open(url); else if (result == MessageBoxResult.No) { o.Skip = tag; Save(); }
                return;
            }
            if (manual) Notify(T("No newer release", "Обновлений нет"));
        }
        catch { if (manual) Notify(T("Release check failed", "Ошибка проверки обновлений")); }
        finally { checking = false; }
    }
}
