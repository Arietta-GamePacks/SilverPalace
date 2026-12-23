using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace SilverPalace.Plugin;

public static class NoticeMethods
{
    private const string CnBase = "https://silverpalace.leyuansu.com";
    private const string GlobalBase = "https://silverpalace.elementagames.com";
    private const string NewsListPath = "/server/index.php/home/news_list";
    private const string CnLang = "zh-cn";

    private static readonly HttpClient Client = new()
    {
        Timeout = TimeSpan.FromSeconds(12),
    };

    private static readonly Dictionary<string, string> LangMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["zh-Hans"] = "zh-cn",
        ["zh-Hant"] = "zh-tw",
        ["en"] = "en-us",
        ["ja"] = "ja-jp",
        ["ko"] = "ko-kr",
        ["fr"] = "fr-fr",
        ["de"] = "de-de",
        ["es"] = "es-la",
        ["th"] = "th-th",
        ["pt-BR"] = "pt-br",
    };

    private static readonly (string Category, string Sid)[] Groups =
    [
        ("announcements", "notice.group.announcements"),
        ("news", "notice.group.news"),
        ("events", "notice.group.events"),
    ];

    public static async Task<object> Notice(JsonObject p, CancellationToken ct)
    {
        string hostLang = p["lang"]?.GetValue<string>() ?? p["ui_lang"]?.GetValue<string>() ?? "en";
        string server = p["server"]?.GetValue<string>() ?? "CN";
        bool isCn = server.Equals("CN", StringComparison.OrdinalIgnoreCase);

        string baseUrl = isCn ? CnBase : GlobalBase;
        string cmsLang = isCn ? CnLang : MapLang(hostLang);

        string titleLang = isCn ? "zh-Hans" : hostLang;

        JsonElement list = await FetchList(baseUrl, cmsLang, ct).ConfigureAwait(false);
        var banners = new JsonArray();
        var groupMap = new Dictionary<string, JsonArray>(StringComparer.Ordinal);

        foreach (var item in list.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object) continue;
            string id = Get(item, "id");
            string title = Get(item, "title");
            string cover = Get(item, "cover");
            string bannerImg = Get(item, "banner_img");
            string category = Get(item, "category");
            string date = Get(item, "publish_date");
            if (id.Length == 0 || title.Length == 0) continue;

            string link = $"{baseUrl}/{cmsLang}/newsDetail?id={Uri.EscapeDataString(id)}";

            string img = bannerImg.Length > 0 ? bannerImg : cover;
            if (banners.Count < 5 && img.Length > 0)
            {
                banners.Add(new JsonObject { ["url"] = img, ["jump_url"] = link });
            }

            if (!groupMap.TryGetValue(category, out var arr))
            {
                arr = new JsonArray();
                groupMap[category] = arr;
            }

            if (arr.Count >= 15) continue;
            arr.Add(new JsonObject
            {
                ["title"] = title,
                ["date"] = date,
                ["link"] = link,
            });
        }

        var groups = new JsonArray();
        foreach (var (category, sid) in Groups)
        {
            if (!groupMap.TryGetValue(category, out var items) || items.Count == 0) continue;
            groups.Add(new JsonObject
            {
                ["header"] = PackLang.Text(titleLang, sid),
                ["items"] = items,
            });
        }

        return new JsonObject { ["banners"] = banners, ["groups"] = groups };
    }

    private static async Task<JsonElement> FetchList(string baseUrl, string cmsLang, CancellationToken ct)
    {
        string url = $"{baseUrl}{NewsListPath}?lang={Uri.EscapeDataString(cmsLang)}&page=1&size=50";
        using var req = new HttpRequestMessage(HttpMethod.Get, url);
        req.Headers.UserAgent.ParseAdd(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0 Safari/537.36");
        req.Headers.TryAddWithoutValidation("Accept", "application/json");
        using var resp = await Client.SendAsync(req, ct).ConfigureAwait(false);
        resp.EnsureSuccessStatusCode();
        string body = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
        using var doc = JsonDocument.Parse(body);
        var root = doc.RootElement;
        if (root.ValueKind == JsonValueKind.Object
            && root.TryGetProperty("code", out var code)
            && code.ValueKind == JsonValueKind.Number
            && code.GetInt32() == 0
            && root.TryGetProperty("data", out var data)
            && data.ValueKind == JsonValueKind.Object
            && data.TryGetProperty("list", out var list)
            && list.ValueKind == JsonValueKind.Array)
        {
            return list.Clone();
        }
        return default;
    }

    private static string MapLang(string lang)
        => LangMap.TryGetValue(lang, out var mapped) ? mapped : "en-us";

    private static string Get(JsonElement obj, string key)
        => obj.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String
            ? v.GetString() ?? ""
            : "";
}
