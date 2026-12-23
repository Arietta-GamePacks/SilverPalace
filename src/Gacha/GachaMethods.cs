using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace SilverPalace.Plugin;

public static partial class GachaMethods
{
    public const int PoolLimitedChar = 2001;
    public const int PoolLimitedWeapon = 3001;
    public const int PoolStandardChar = 1001;
    public const int PoolStandardWeapon = 1002;
    public const int PoolDebut = 4001;

    private static readonly HttpClient Http = new(new HttpClientHandler { AllowAutoRedirect = false })
    {
        Timeout = TimeSpan.FromSeconds(15),
    };

    [GeneratedRegex(@"GACHA_ACCESS_TOKEN\s*=\s*[""']([^""']*)[""']")]
    private static partial Regex TokenRegex();

    [GeneratedRegex(@"^\s*[0-9a-fA-F]{32}\s*$")]
    private static partial Regex Hex32Regex();

    public static async Task<string> ExchangeTokenAsync(string redirectUrl, CancellationToken ct)
    {
        if (!Uri.TryCreate(redirectUrl, UriKind.Absolute, out var uri) || uri.Scheme != "https")
            throw new ProviderFailure(ProviderFailure.InvalidRequest, "链接格式不正确");
        string host = uri.Host;
        if (!host.EndsWith(".silverpalacegame.com", StringComparison.OrdinalIgnoreCase) &&
            !host.EndsWith(".happyelement.com.cn", StringComparison.OrdinalIgnoreCase))
            throw new ProviderFailure(ProviderFailure.InvalidRequest, "不是官方破幕记录链接");
        if (!uri.AbsolutePath.EndsWith("/gacha/redirect", StringComparison.OrdinalIgnoreCase))
            throw new ProviderFailure(ProviderFailure.InvalidRequest, "不是破幕记录跳转链接");

        using var req = new HttpRequestMessage(HttpMethod.Get, uri);
        using var resp = await Http.SendAsync(req, ct).ConfigureAwait(false);
        string body = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
        var m = TokenRegex().Match(body);
        string token = m.Success ? m.Groups[1].Value : "";
        if (token.Length == 0)
            throw new ProviderFailure(ProviderFailure.Credential, "链接已失效（ticket 被使用或超时），请重新截获");
        return token;
    }

    public sealed record GachaRecord(string Date, string ItemTypeName, string ItemName, int Level, string PoolTypeName);

    public sealed record GachaPage(IReadOnlyList<GachaRecord> Records, int TotalPage, string NextCursor);

    public static async Task<GachaPage> GetListAsync(string baseUrl, string token, int page, string cursor, CancellationToken ct)
    {
        string url = $"{baseUrl.TrimEnd('/')}/server/index.php/gacha/get_list?page={page}&cursor={Uri.EscapeDataString(cursor)}&t={DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}";
        using var req = new HttpRequestMessage(HttpMethod.Get, url);
        req.Headers.TryAddWithoutValidation("Authorization", $"Bearer {token}");
        req.Headers.TryAddWithoutValidation("Referer", $"{baseUrl.TrimEnd('/')}/c_en/gacha");
        req.Headers.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 Chrome/131.0 Safari/537.36");
        using var resp = await Http.SendAsync(req, ct).ConfigureAwait(false);
        string body = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
        using var doc = JsonDocument.Parse(body);
        var root = doc.RootElement;
        if (root.TryGetProperty("code", out var code) && code.GetInt32() != 0)
        {
            string msg = root.TryGetProperty("desc", out var d) ? d.GetString() ?? "" : "";
            throw new ProviderFailure(ProviderFailure.Credential, $"拉取记录失败：{msg}");
        }
        var data = root.GetProperty("data");
        var list = new List<GachaRecord>();
        foreach (var e in data.GetProperty("log_data").EnumerateArray())
        {
            list.Add(new GachaRecord(
                e.GetProperty("date").GetString() ?? "",
                e.GetProperty("item_type_name").GetString() ?? "",
                e.GetProperty("item_name").GetString() ?? "",
                e.GetProperty("level").GetInt32(),
                e.GetProperty("pool_type_name").GetString() ?? ""));
        }
        return new GachaPage(
            list,
            data.TryGetProperty("total_page", out var tp) ? tp.GetInt32() : 0,
            data.TryGetProperty("next_cursor", out var nc) ? nc.GetString() ?? "" : "");
    }

    public static string RepairEscapedUrl(string text)
    {
        if (string.IsNullOrEmpty(text)) return "";
        return text
            .Replace("®ion=", "&region=")
            .Replace("×tamp=", "&timestamp=")
            .Replace("&amp;", "&");
    }

    public static string ExtractRedirectUrl(string text)
    {
        var m = Regex.Match(text ?? "", @"https://[A-Za-z0-9.\-]+/(?:gacha/redirect\?|c_[a-z]+/gacha\?)[^\s""'<>]+");
        return m.Success ? RepairEscapedUrl(m.Value) : "";
    }
}
