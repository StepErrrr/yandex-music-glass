using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Globalization;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;
using YamlDotNet.RepresentationModel;

namespace Glass;

public sealed record SongKey(string Title, string Artist, string Album, int Duration)
{
    public bool Searchable => Title.Length is > 0 and <= 300 && Artist.Length is > 0 and <= 300 &&
        Album.Length <= 300 && Duration is > 0 and <= 3600;
    static string Norm(string text) => Regex.Replace(text.Normalize().ToLowerInvariant().Replace('ё', 'е'), @"[^\p{L}\p{Nd}]", "");
    public bool Match(string title, string artist, double duration) =>
        Norm(Title).Length > 0 && Norm(Artist).Length > 0 && Norm(Title) == Norm(title) &&
        Norm(Artist) == Norm(artist) && Math.Abs(Duration - duration) <= 3;
    public string Query => "track_name=" + Uri.EscapeDataString(Title) + "&artist_name=" + Uri.EscapeDataString(Artist);
    public bool SameAlbum(string album) => Album.Length > 0 && Norm(Album) == Norm(album);
}
public record Word(double Time, int Index);
public record Line(double Time, string Text, Word[]? Words = null)
{
    public int Lit(double now)
    {
        if (Words == null) return Text.Length;
        int n = Array.FindLastIndex(Words, w => w.Time <= now);
        return n < 0 ? 0 : n + 1 < Words.Length ? Words[n + 1].Index : Text.Length;
    }
}
public static class Lrc
{
    const string Clock = @"(\d{1,4}):([0-5]\d)(?:[.:](\d{1,3}))?";
    const string Row = @"\[" + Clock + @"\]", Token = "<" + Clock + ">";
    static double Time(Match m) => int.Parse(m.Groups[1].Value) * 60 + int.Parse(m.Groups[2].Value) + int.Parse(m.Groups[3].Value.PadRight(3, '0')) / 1000d;
    public static Line[] Parse(string input)
    {
        if (input.Length > 524288) throw new InvalidDataException();
        var rows = new List<Line>(); var plain = new List<Line>(); double offset = 0;
        foreach (var raw in input.Replace("\r", "").Split('\n'))
        {
            var off = Regex.Match(raw, @"\[offset:([+-]?\d+)\]", RegexOptions.IgnoreCase);
            if (off.Success && int.TryParse(off.Groups[1].Value, out int ms)) { offset = ms / 1000d; continue; }
            if (raw.Length > 4096) throw new InvalidDataException();
            var times = Regex.Matches(raw, Row);
            var body = Regex.Replace(raw, Row, "").Trim();
            if (times.Count == 0)
            {
                if (body.Length > 0 && !Regex.IsMatch(body, @"^\[\w+:.*\]$")) plain.Add(new(double.NaN, body));
                continue;
            }
            var tokens = new List<Word>(); int removed = 0;
            string text = Regex.Replace(body, Token, m => { tokens.Add(new(Time(m), m.Index - removed)); removed += m.Length; return ""; });
            if (text.Length > 1000 || times.Count > 32) throw new InvalidDataException();
            var words = tokens.Where(w => w.Index < text.Length).ToArray();
            foreach (Match m in times)
            {
                double t = Time(m);
                rows.Add(new(t, text, times.Count == 1 && Valid(words, t) ? words : null));
            }
            if (rows.Count > 1500) throw new InvalidDataException();
        }
        if (rows.Count == 0) return plain.ToArray();
        return rows.Select(l => new Line(l.Time - offset, l.Text, l.Words?.Select(w => w with { Time = w.Time - offset }).ToArray())).OrderBy(l => l.Time).ToArray();
    }
    static bool Valid(Word[] words, double start) => words.Length is > 0 and <= 180 && words[0].Time >= start - .1 &&
        words.Zip(words.Skip(1)).All(p => p.First.Time <= p.Second.Time && p.First.Index < p.Second.Index);
    public static int At(Line[] lines, double time)
    {
        int lo = 0, hi = lines.Length;
        while (lo < hi) { int mid = (lo + hi) / 2; if (lines[mid].Time <= time) lo = mid + 1; else hi = mid; }
        return lo - 1;
    }
    public static Line[] Karaoke(string yaml)
    {
        if (yaml.Length > 524288) return [];
        var parser = new Parser(new StringReader(yaml)); int depth = 0, events = 0;
        while (parser.MoveNext())
        {
            if (++events > 100000 || parser.Current is AnchorAlias) return [];
            depth += parser.Current?.NestingIncrease ?? 0; if (depth > 16) return [];
        }
        var doc = new YamlStream(); doc.Load(new StringReader(yaml));
        if (doc.Documents.Count != 1 || doc.Documents[0].RootNode is not YamlMappingNode root ||
            !root.Children.TryGetValue("lines", out var list) || list is not YamlSequenceNode lines || lines.Children.Count > 1500) return [];
        var result = new List<Line>();
        static string Value(YamlMappingNode map, string key) => map.Children.TryGetValue(key, out var n) && n is YamlScalarNode s ? s.Value ?? "" : "";
        foreach (var line in lines.Children.OfType<YamlMappingNode>())
        {
            var text = Value(line, "text");
            if (text.Length > 1000 || !int.TryParse(Value(line, "start_ms"), out int start)) return [];
            var marks = new List<Word>(); int pos = 0;
            if (line.Children.TryGetValue("words", out var node) && node is YamlSequenceNode words)
            {
                foreach (var item in words.Children.OfType<YamlMappingNode>())
                {
                    string part = Value(item, "text").Trim();
                    int index = text.IndexOf(part, pos, StringComparison.Ordinal);
                    if (part.Length == 0 || index < 0 || !int.TryParse(Value(item, "start_ms"), out var time)) { marks.Clear(); break; }
                    marks.Add(new(time / 1000d, index)); pos = index + part.Length;
                }
            }
            var points = marks.ToArray(); result.Add(new(start / 1000d, text, Valid(points, start / 1000d) ? points : null));
        }
        return result.OrderBy(x => x.Time).ToArray();
    }
}
public static class LyricSource
{
    static readonly HttpClient client = new(new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false })
    {
        BaseAddress = new("https://lrclib.net/api/"),
        Timeout = TimeSpan.FromSeconds(10),
        MaxResponseContentBufferSize = 2_097_152
    };
    static readonly SemaphoreSlim gate = new(1, 1);
    static long next;
    static async Task<JsonDocument?> Request(string route, CancellationToken cancel)
    {
        await gate.WaitAsync(cancel);
        try
        {
            var wait = next - Environment.TickCount64;
            if (wait > 2000) throw new HttpRequestException();
            if (wait > 0) await Task.Delay((int)wait, cancel);
            using var request = new HttpRequestMessage(HttpMethod.Get, route);
            request.Headers.UserAgent.ParseAdd($"YandexMusicGlass/{Updates.Version} ({Updates.Repo})");
            next = Environment.TickCount64 + 750;
            using var response = await client.SendAsync(request, cancel);
            if (response.StatusCode == HttpStatusCode.NotFound) return null;
            if (response.StatusCode == HttpStatusCode.TooManyRequests)
                next = Environment.TickCount64 + (long)Math.Clamp(response.Headers.RetryAfter?.Delta?.TotalMilliseconds ?? 60000, 30000, 3600000);
            response.EnsureSuccessStatusCode();
            return JsonDocument.Parse(await response.Content.ReadAsByteArrayAsync(cancel));
        }
        finally { next = Math.Max(next, Environment.TickCount64 + 300); gate.Release(); }
    }
    public static async Task<Line[]> Fetch(SongKey song, CancellationToken cancel)
    {
        if (!song.Searchable) return [];
        string query = song.Query;
        if (song.Album.Length > 0) query += "&album_name=" + Uri.EscapeDataString(song.Album);
        using var direct = await Request("get?" + query + "&duration=" + song.Duration.ToString(CultureInfo.InvariantCulture), cancel);
        Line[] fallback = [];
        if (direct != null && Score(direct.RootElement, song) > 0 && (song.Album.Length == 0 || song.SameAlbum(Field(direct.RootElement, "albumName"))))
        {
            fallback = Decode(direct.RootElement);
            if (fallback.Length > 0 && !double.IsNaN(fallback[0].Time)) return fallback;
        }
        try
        {
            using var search = await Request("search?" + song.Query, cancel);
            if (search == null) return fallback;
            var best = search.RootElement.EnumerateArray().Take(50).Where(r => Score(r, song) > 0).OrderByDescending(r => Score(r, song)).FirstOrDefault();
            return best.ValueKind == JsonValueKind.Object ? Decode(best) : fallback;
        }
        catch (HttpRequestException) when (fallback.Length > 0) { return fallback; }
    }
    static string Field(JsonElement r, string name) => r.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString()! : "";
    static double Score(JsonElement r, SongKey song)
    {
        if (r.ValueKind != JsonValueKind.Object || !r.TryGetProperty("duration", out var value) || !value.TryGetDouble(out double duration) ||
            !song.Match(Field(r, "trackName"), Field(r, "artistName"), duration)) return 0;
        return 5 - Math.Abs(song.Duration - duration) + (song.SameAlbum(Field(r, "albumName")) ? 10 : 0) + (Field(r, "syncedLyrics").Length > 0 ? 4 : 0);
    }
    static Line[] Decode(JsonElement r)
    {
        if (r.TryGetProperty("instrumental", out var inst) && inst.ValueKind == JsonValueKind.True) return [];
        if (r.TryGetProperty("hasWordSync", out var word) && word.ValueKind == JsonValueKind.True)
        {
            try
            {
                var lines = Lrc.Karaoke(Field(r, "lyricsfile")); if (lines.Any(x => x.Words != null)) return lines;
            }
            catch (Exception e) when (e is YamlException or ArgumentException or InvalidOperationException or InvalidDataException) { }
        }
        var synced = Field(r, "syncedLyrics"); return Lrc.Parse(string.IsNullOrWhiteSpace(synced) ? Field(r, "plainLyrics") : synced);
    }
}
