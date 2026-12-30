using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace SilverPalace.Plugin;

public static class GachaProviderMethods
{
    private const double CnOffsetHours = 8;

    private static readonly JsonSerializerOptions ExportJsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static JsonObject SyncDeclaration(string lang, string server)
    {
        bool isGl = server.Equals("GL", StringComparison.OrdinalIgnoreCase);
        return new JsonObject
        {
            ["log"] = false,
            ["paste"] = new JsonObject
            {
                ["label"] = PackLang.Text(lang, "gacha.sync.paste.label"),
                ["help"] = PackLang.Text(lang, isGl ? "gacha.sync.paste.help.gl" : "gacha.sync.paste.help"),
                ["placeholder"] = isGl
                    ? "https://pd-release-asia-gacha.silverpalacegame.com/gacha/redirect?..."
                    : "https://pd-release-cn-gacha.happyelement.com.cn/gacha/redirect?...",
            },
        };
    }

    public static JsonArray AvailableLanguages() =>
    [
        new JsonObject { ["code"] = "zh-Hans", ["label"] = "简体中文" },
        new JsonObject { ["code"] = "zh-Hant", ["label"] = "繁體中文" },
        new JsonObject { ["code"] = "en", ["label"] = "English" },
        new JsonObject { ["code"] = "ja", ["label"] = "日本語" },
        new JsonObject { ["code"] = "ko", ["label"] = "한국어" },
    ];

    public static Task<object> GachaUrl(JsonObject p, CancellationToken ct)
    {
        string url = GachaMethods.RepairEscapedUrl(GachaMethods.ExtractRedirectUrl(Param(p, "url")));
        if (url.Length == 0) return Task.FromResult<object>(new JsonObject());
        GachaMethods.ValidateRedirectUrl(url);
        return Task.FromResult<object>(new JsonObject
        {
            ["u8_token"] = url,
            ["server_id"] = ParamFromUrl(url, "role_id"),
            ["provider"] = "silverpalace-paste",
        });
    }

    private static string ParamFromUrl(string url, string key)
    {
        int q = url.IndexOf('?');
        if (q < 0) return "";
        foreach (string part in url[(q + 1)..].Split('&'))
        {
            int eq = part.IndexOf('=');
            if (eq <= 0) continue;
            if (part[..eq] == key) return Uri.UnescapeDataString(part[(eq + 1)..]);
        }
        return "";
    }

    public static async Task<object> GachaModel(JsonObject p, CancellationToken ct)
    {
        string mode = Param(p, "mode").ToLowerInvariant();
        string server = Param(p, "server");
        string lang = Param(p, "lang", "ui_lang");
        string canonical = GachaCatalog.Canonical(lang);
        string credential = Param(p, "credential");
        string pasteUrl = Param(p, "u8_token");
        string provider = Param(p, "provider");
        string serverId = Param(p, "server_id");

        string? uid = GachaStore.UidFromCredential(credential);
        if (uid is null && serverId.Length > 0 && GachaData.UidRegex().IsMatch(serverId)) uid = serverId;
        if (uid is null) uid = GachaStore.Accounts().FirstOrDefault().Uid;

        bool isGl = server.Equals("GL", StringComparison.OrdinalIgnoreCase);
        JsonArray? syncErrors = null;
        string? glNotice = null;
        if (mode != "cache")
        {
            if (provider.Equals("silverpalace-paste", StringComparison.OrdinalIgnoreCase) && pasteUrl.Length > 0)
            {
                var pasted = await GachaMethods.FetchPastedAsync(pasteUrl, ct).ConfigureAwait(false);
                if (pasted.Uid.Length > 0 && GachaData.UidRegex().IsMatch(pasted.Uid))
                {
                    uid = pasted.Uid;
                    var rows = GachaData.NormaliseRecords(uid, ToJsonRows(pasted.Rows));
                    GachaStore.Merge(uid, rows);
                    GachaStore.RegisterAccount(uid, pasted.Nickname);
                }
            }
            else if (isGl)
            {

                glNotice = PackLang.Text(lang, "gacha.sync.glGuide");
            }
            else
            {
                GachaMethods.LoginSession session;
                try
                {
                    session = GachaMethods.LoadSession();
                }
                catch (GachaMethods.GachaApiException ex)
                {
                    throw new ProviderFailure(ProviderFailure.Credential, ex.Message);
                }
                var synced = await GachaMethods.SyncAllAsync(session, ct).ConfigureAwait(false);
                uid = synced.Uid;
                if (synced.Rows.Count > 0)
                {
                    var rows = GachaData.NormaliseRecords(uid, ToJsonRows(synced.Rows));

                    if (mode == "full") GachaStore.Save(uid, rows);
                    else GachaStore.Merge(uid, rows);
                }
                else if (mode == "full")
                {
                    GachaStore.Delete(uid);
                }
                GachaStore.RegisterAccount(uid, synced.Nickname);
                if (synced.Errors.Count > 0)
                {
                    syncErrors = new JsonArray();
                    foreach (var error in synced.Errors)
                        syncErrors.Add(new JsonObject { ["pool_id"] = error.PoolId, ["message"] = error.Message });
                    if (synced.Rows.Count == 0)
                        throw new ProviderFailure(ProviderFailure.ProviderError, synced.Errors[0].Message);
                }
            }
        }

        var records = string.IsNullOrEmpty(uid) ? [] : GachaStore.Load(uid);
        var model = BuildModel(uid ?? "", records, lang, canonical, server, syncErrors);
        if (records.Count == 0)
        {
            model["needsSync"] = true;
            model["syncHint"] = PackLang.Text(lang, isGl ? "gacha.sync.hint.gl" : "gacha.sync.hint");
        }
        if (glNotice is not null)
        {
            model["toast"] = new JsonObject
            {
                ["message"] = glNotice,
                ["severity"] = "warning",
            };
        }
        else if (syncErrors is { Count: > 0 })
        {
            model["toast"] = new JsonObject
            {
                ["message"] = PackLang.Text(lang, "gacha.sync.partialError", syncErrors.Count),
                ["severity"] = "warning",
            };
        }
        return model;
    }

    private static IEnumerable<JsonObject> ToJsonRows(IEnumerable<GachaMethods.RawPoolRow> rows)
    {
        foreach (var r in rows)
        {
            yield return new JsonObject
            {
                ["pool_id"] = r.PoolId,
                ["pool_name"] = r.PoolName,
                ["name"] = r.Name,
                ["item_type"] = r.ItemType,
                ["time"] = r.Time,
                ["level"] = r.Level,
            };
        }
    }

    private static JsonObject BuildModel(string uid, List<GachaData.GachaEntry> records, string lang,
        string canonical, string server, JsonArray? syncErrors)
    {
        var summary = GachaData.Summarise(records);
        string updated = uid.Length > 0 ? GachaStore.UpdatedAt(uid) : "";
        var chrome = ChromeFor(lang);
        var pools = new JsonArray();
        const string UpColor = "#FFD751";
        const string OffColor = "#9AA4B2";

        foreach (var stat in summary.Pools)
        {
            string poolName = PackLang.Text(lang, "gacha.pool." + stat.PoolId);
            if (poolName.StartsWith("gacha.pool.", StringComparison.Ordinal)) poolName = stat.PoolName;
            string range = stat.FirstTime is null ? "" :
                $"{CstDate(stat.FirstTime.Value)} - {CstDate(stat.LastTime!.Value)}";
            string pityText = PityText(stat, lang);
            int guarantee = stat.HardPity > 0 ? stat.HardPity : 80;
            int point = Math.Max(1, (int)(guarantee * 0.8));

            var rows = new JsonArray
            {
                new JsonObject
                {
                    ["label"] = chrome["pity"],
                    ["value"] = pityText,
                    ["color"] = stat.Status == "invalid" || stat.CurrentPity >= guarantee - 20 ? "s6" : "",
                },
                new JsonObject
                {
                    ["label"] = chrome["avgFive"],
                    ["value"] = stat.AverageFiveStars?.ToString("F1", CultureInfo.InvariantCulture) ?? "—",
                    ["color"] = "avg",
                },
                new JsonObject
                {
                    ["label"] = chrome["five"],
                    ["value"] = Pct(stat.FiveStars, stat.Pulls),
                    ["color"] = "s5",
                },
                new JsonObject
                {
                    ["label"] = chrome["four"],
                    ["value"] = Pct(stat.FourStars, stat.Pulls),
                    ["color"] = "s4",
                },
            };
            if (stat.HasUp)
            {
                rows.Add(new JsonObject
                {
                    ["label"] = chrome["upFive"],
                    ["value"] = $"{stat.UpFiveStars} [{Pct(stat.UpFiveStars, stat.FiveStars)}]",
                    ["color"] = "s6",
                });
            }

            var fiveItems = new JsonArray();
            fiveItems.Add(new JsonObject
            {
                ["name"] = chrome["pity"],
                ["pity"] = stat.CurrentPity,
                ["current"] = true,
                ["time"] = pityText,
                ["mark"] = "",
                ["markColor"] = "",
            });
            foreach (var e in stat.Events)
            {
                string mark = "";
                string markColor = "";
                if (stat.HasUp)
                {
                    mark = e.IsUp ? chrome["up"] : chrome["offUp"];
                    markColor = e.IsUp ? UpColor : OffColor;
                }
                fiveItems.Add(new JsonObject
                {
                    ["name"] = GachaCatalog.Translate(e.Name, canonical),
                    ["pity"] = e.FivePity,
                    ["mark"] = mark,
                    ["markColor"] = markColor,
                    ["time"] = e.Time,
                    ["current"] = false,
                });
            }

            var fourItems = new JsonArray();
            foreach (var e in stat.FourEvents.AsEnumerable().Reverse().Take(60))
            {
                fourItems.Add(new JsonObject
                {
                    ["name"] = GachaCatalog.Translate(e.Name, canonical),
                    ["pity"] = e.Pity,
                    ["mark"] = "",
                    ["markColor"] = "",
                    ["time"] = e.Time,
                    ["current"] = false,
                });
            }

            pools.Add(new JsonObject
            {
                ["id"] = stat.PoolId,
                ["name"] = poolName,
                ["range"] = range,
                ["total"] = stat.Pulls.ToString(CultureInfo.InvariantCulture),
                ["rows"] = rows,
                ["tabs"] = new JsonArray
                {
                    new JsonObject { ["label"] = chrome["five"], ["items"] = fiveItems },
                    new JsonObject { ["label"] = chrome["four"], ["items"] = fourItems },
                },
                ["pityPoint"] = point,
                ["pityGuarantee"] = guarantee,
            });
        }

        var itemIndex = new Dictionary<string, (int Count, int Quality)>(StringComparer.Ordinal);
        foreach (var r in records)
        {
            if (r.Rarity is not (4 or 5) || r.Name.Length == 0) continue;
            itemIndex.TryGetValue(r.Name, out var old);
            itemIndex[r.Name] = (old.Count + 1, Math.Max(old.Quality, r.Rarity));
        }
        var itemCards = new JsonArray();
        foreach (var (name, info) in itemIndex.OrderByDescending(kv => kv.Value.Quality)
                     .ThenByDescending(kv => kv.Value.Count)
                     .ThenBy(kv => kv.Key, StringComparer.Ordinal))
        {
            itemCards.Add(new JsonObject
            {
                ["name"] = GachaCatalog.Translate(name, canonical),
                ["count"] = chrome["count"].Replace("{n}", info.Count.ToString(CultureInfo.InvariantCulture)),
                ["quality"] = info.Quality,
            });
        }

        var model = new JsonObject
        {
            ["language"] = canonical,
            ["account"] = new JsonObject
            {
                ["uid"] = uid,
                ["display"] = uid.Length > 0 ? uid : "—",
                ["subtitle"] = updated.Length > 0 ? $"{server} · {updated}" : server,
            },
            ["pools"] = pools,
            ["items"] = itemCards,
            ["languages"] = AvailableLanguages(),
            ["sync"] = SyncDeclaration(lang, server),
        };
        if (updated.Length > 0) model["cachedAt"] = updated;
        if (syncErrors is not null) model["syncErrors"] = syncErrors;
        return model;
    }

    private static string CstDate(double unixSeconds)
        => DateTimeOffset.FromUnixTimeSeconds((long)unixSeconds).ToOffset(TimeSpan.FromHours(CnOffsetHours))
            .ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);

    private static string Pct(int value, int total)
        => total > 0
            ? $"{value} [{(value / (double)total * 100).ToString("F2", CultureInfo.InvariantCulture)}%]"
            : "0 [0.00%]";

    private static string PityText(GachaData.PoolStats stat, string lang)
    {
        string n = stat.CurrentPity.ToString(CultureInfo.InvariantCulture);
        return stat.Status switch
        {
            "invalid" => PackLang.Text(lang, "gacha.pity.invalid"),
            "lower_bound" => PackLang.Text(lang, "gacha.pity.lowerBound", n),
            "debut_limit" => PackLang.Text(lang, "gacha.pity.debutLimit", n),
            "empty" => "0",
            _ => n,
        };
    }

    private static Dictionary<string, string> ChromeFor(string lang) => new(StringComparer.Ordinal)
    {
        ["pity"] = PackLang.Text(lang, "gacha.label.pity"),
        ["avgFive"] = PackLang.Text(lang, "gacha.label.avgFive"),
        ["five"] = PackLang.Text(lang, "gacha.label.five"),
        ["four"] = PackLang.Text(lang, "gacha.label.four"),
        ["upFive"] = PackLang.Text(lang, "gacha.label.upFive"),
        ["up"] = PackLang.Text(lang, "gacha.label.up"),
        ["offUp"] = PackLang.Text(lang, "gacha.label.offUp"),
        ["count"] = PackLang.Text(lang, "gacha.label.count"),
    };

    public static Task<object> GachaExport(JsonObject p, CancellationToken ct)
    {
        string lang = Param(p, "ui_lang");
        string uid = ResolveUid(p) ?? "";
        var records = uid.Length > 0 ? GachaStore.Load(uid) : [];
        if (records.Count == 0)
            throw new ProviderFailure(ProviderFailure.InvalidRequest, PackLang.Text(lang, "provider.error.gachaExportEmpty"));
        return Task.FromResult<object>(new JsonObject
        {
            ["uid"] = uid,
            ["records"] = records.Count,

            ["ugf"] = GachaData.BuildUgf(uid, records).ToJsonString(ExportJsonOptions),
        });
    }

    public static Task<object> GachaImport(JsonObject p, CancellationToken ct)
    {
        string lang = Param(p, "ui_lang");
        string? fallback = ResolveUid(p);
        string uid;
        List<GachaData.GachaEntry> rows;
        try
        {
            (uid, rows) = GachaData.ParseImport(p["ugf"], fallback);
        }
        catch (FormatException ex)
        {
            throw new ProviderFailure(ProviderFailure.InvalidRequest, ex.Message);
        }
        if (fallback is not null && fallback.Length > 0 && uid != fallback)
            throw new ProviderFailure(ProviderFailure.InvalidRequest,
                PackLang.Text(lang, "provider.error.gachaUidMismatch", uid, fallback));

        var (added, total) = GachaStore.Merge(uid, rows);
        GachaStore.RegisterAccount(uid, "");
        return Task.FromResult<object>(new JsonObject
        {
            ["added"] = added,
            ["records"] = total,
            ["message"] = PackLang.Text(lang, "provider.ok.gachaImport", added, total),
        });
    }

    private static string? ResolveUid(JsonObject p)
    {
        string? uid = GachaStore.UidFromCredential(Param(p, "credential"));
        if (uid is not null) return uid;
        return GachaStore.Accounts().FirstOrDefault().Uid;
    }

    private static string Param(JsonObject p, params string[] keys)
    {
        foreach (string key in keys)
        {
            if (p[key] is JsonNode node && node.GetValueKind() == JsonValueKind.String)
            {
                string value = node.GetValue<string>()?.Trim() ?? "";
                if (value.Length > 0) return value;
            }
        }
        return "";
    }
}
