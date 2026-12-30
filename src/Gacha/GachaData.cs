using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace SilverPalace.Plugin;

public static partial class GachaData
{
    public const int MaxRecords = 100000;

    public const int MaxImportChars = 20_000_000;
    private static readonly TimeSpan CnOffset = TimeSpan.FromHours(8);

    public sealed record PoolDef(int Id, string Name, string Kind, int HardPity, string Basis, bool HasUp);

    public static readonly int[] PoolOrder = [2001, 1001, 3001, 1002, 4001];

    private static readonly Dictionary<int, PoolDef> Pools = new()
    {
        [2001] = new(2001, "限时剧目", "character", 100, "up", true),
        [1001] = new(1001, "固定剧目", "character", 80, "any", false),
        [3001] = new(3001, "限时独白", "motive", 80, "up", true),
        [1002] = new(1002, "固定独白", "motive", 80, "any", false),
        [4001] = new(4001, "首演剧目", "character", 50, "any", false),
    };

    private static readonly Dictionary<string, string> Aliases = new(StringComparer.Ordinal)
    {
        ["2001"] = "2001", ["限时剧目"] = "2001", ["限時劇目"] = "2001",
        ["1001"] = "1001", ["固定剧目"] = "1001", ["固定劇目"] = "1001",
        ["3001"] = "3001", ["限时独白"] = "3001", ["限時獨白"] = "3001",
        ["1002"] = "1002", ["固定独白"] = "1002", ["固定獨白"] = "1002",
        ["4001"] = "4001", ["首演剧目"] = "4001", ["首演劇目"] = "4001",
    };

    public sealed record GachaEntry(
        string Id, string PoolId, string Name, string ItemType, string Time,
        int Level, int Rarity, bool IsUp, int SeenOrder);

    public sealed record FiveEvent(
        string Id, string PoolId, string PoolName, string Name, string ItemType, string Time,
        bool IsUp, int FivePity, int? UpPity, int PoolPull, bool Limited);

    public sealed record FourEvent(string Id, string PoolId, string Name, string ItemType, string Time, int Pity);

    public sealed record PoolStats(
        string PoolId, string PoolName, string Kind, bool HasUp, string Basis, int HardPity,
        int Pulls, int FourStars, int FiveStars, int UpFiveStars, int OffFiveStars,
        int CurrentPity, bool PityAnchor, string Status, double? AverageFiveStars,
        double? AverageUpFiveStars, List<FiveEvent> Events, List<FourEvent> FourEvents,
        double? FirstTime, double? LastTime);

    public sealed record Summary(
        int TotalPulls, int FourStars, int FiveStars, int LimitedUp, int LimitedOff,
        double? LimitedUpRate, double? AverageFiveStars, double? AverageUpFiveStars,
        double? AllPullsPerFive, List<PoolStats> Pools, List<FiveEvent> FiveStarEvents);

    [GeneratedRegex(@"^[0-9A-Za-z_-]{1,64}$")]
    internal static partial Regex UidRegex();

    public static bool IsValidLevel(int level) => level is >= 0 and <= 4;
    public static bool IsKnownPool(int id) => Pools.ContainsKey(id);
    public static string PoolName(int id) => Pools.TryGetValue(id, out var def) ? def.Name : id.ToString(CultureInfo.InvariantCulture);
    public static int RarityOf(int level) => level is 0 ? 3 : level is 1 or 2 ? 4 : 5;
    public static bool IsUpOf(int level) => level is 2 or 4;

    public static DateTimeOffset ParseTime(string text)
    {
        string value = (text ?? "").Trim();
        if (value.Length == 0) throw new FormatException("缺少抽卡时间。");
        if (Regex.IsMatch(value, @"^\d{10,16}$") && long.TryParse(value, out long stamp))
        {
            if (stamp > 100000000000L) stamp /= 1000;
            return DateTimeOffset.FromUnixTimeSeconds(stamp).ToOffset(CnOffset);
        }
        bool hasZone = value.EndsWith("Z", StringComparison.OrdinalIgnoreCase)
            || Regex.IsMatch(value, @"[+-]\d{2}:?\d{2}$");
        if (hasZone)
        {
            string zoned = value.EndsWith("Z", StringComparison.OrdinalIgnoreCase)
                ? value[..^1] + "+00:00" : value;
            if (DateTimeOffset.TryParse(zoned, CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var parsed))
                return parsed.ToOffset(CnOffset);
        }
        else
        {
            string normalized = value.Replace("/", "-");
            foreach (string fmt in new[] { "yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd HH:mm", "yyyyMMddHHmmss" })
            {
                if (DateTime.TryParseExact(normalized, fmt, CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out var dt))
                    return new DateTimeOffset(dt, CnOffset);
            }

            if (DateTime.TryParse(normalized, CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var loose))
                return new DateTimeOffset(loose, CnOffset);
        }
        throw new FormatException($"抽卡时间格式无法识别：{value}");
    }

    private static string NormaliseTime(string text)
        => ParseTime(text).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

    private static string PoolIdOf(JsonObject row)
    {
        foreach (string key in new[] { "pool_id", "gacha_type", "gacha_id", "uigf_gacha_type" })
        {
            string v = Text(row[key]);
            if (v.Length > 0) return Aliases.GetValueOrDefault(v, v);
        }
        string name = FirstText(row, "pool_name", "poolName", "pool");
        return Aliases.GetValueOrDefault(name, name);
    }

    private static PoolDef DefinitionOf(string poolId, JsonObject? row = null)
    {
        if (int.TryParse(poolId, NumberStyles.Integer, CultureInfo.InvariantCulture, out int id)
            && Pools.TryGetValue(id, out var def))
        {
            return def;
        }
        string name = row is null ? "" : FirstText(row, "pool_name", "poolName", "card_pool_type");
        return new PoolDef(0, name.Length > 0 ? name : (poolId.Length > 0 ? poolId : "未知卡池"),
            "unknown", 0, "any", false);
    }

    private static int LevelOf(JsonObject row, PoolDef def)
    {
        int? rarity = null;
        string rawRarity = FirstText(row, "rarity", "rank_type", "quality_level");
        if (rawRarity.Length > 0)
        {
            if (!int.TryParse(rawRarity, NumberStyles.Integer, CultureInfo.InvariantCulture, out int r)
                || r is < 3 or > 5)
                throw new FormatException("稀有度必须是 3、4 或 5。");
            rarity = r;
        }
        bool? parsedUp = null;
        string up = FirstText(row, "is_up", "isUp", "up");
        if (up.Length > 0)
        {
            parsedUp = up.ToLowerInvariant() switch
            {
                "true" or "1" or "yes" or "y" or "是" or "up" => true,
                "false" or "0" or "no" or "n" or "否" or "非up" => false,
                _ => throw new FormatException("UP 标记无法识别。"),
            };
        }
        int level;
        string rawLevel = Text(row["level"]);
        if (rawLevel.Length > 0)
        {
            if (!int.TryParse(rawLevel, NumberStyles.Integer, CultureInfo.InvariantCulture, out level)
                || !IsValidLevel(level))
                throw new FormatException("记录等级超出范围。");
            if (rarity is not null && rarity.Value != RarityOf(level))
                throw new FormatException("稀有度与记录等级不一致。");
            if (parsedUp is not null && parsedUp.Value != IsUpOf(level))
                throw new FormatException("UP 标记与记录等级不一致。");
        }
        else if (rarity is not null)
        {
            level = (rarity.Value, parsedUp == true) switch
            {
                (3, _) => 0,
                (4, false) => 1,
                (4, true) => 2,
                (5, false) => 3,
                (5, true) => 4,
                _ => throw new FormatException("记录等级无法识别。"),
            };
        }
        else throw new FormatException("缺少稀有度或记录等级。");
        if (def.Kind != "unknown" && !def.HasUp && IsUpOf(level))
            throw new FormatException("该卡池不应出现 UP 标记。");
        return level;
    }

    public static List<GachaEntry> NormaliseRecords(string uid, IEnumerable<JsonObject> rows)
    {
        uid = uid.Trim();
        if (!UidRegex().IsMatch(uid)) throw new FormatException("UID 格式无效。");
        var list = rows.ToList();
        if (list.Count > MaxRecords) throw new FormatException($"记录数量超过 {MaxRecords} 条上限。");

        var prepared = new List<(GachaEntry Entry, double Instant, int Tie, int Index)>();
        for (int i = 0; i < list.Count; i++)
        {
            JsonObject row = list[i];
            string rowUid = Text(row["uid"]);
            if (rowUid.Length > 0 && rowUid != uid) throw new FormatException("记录 UID 与账号不一致。");
            string name = FirstText(row, "name", "item_name").Trim();
            if (name.Length == 0) throw new FormatException($"第 {i + 1} 条记录缺少物品名称。");
            if (name.Length > 100) throw new FormatException($"第 {i + 1} 条记录物品名称过长。");
            string poolId = PoolIdOf(row);
            if (poolId.Length == 0) throw new FormatException($"第 {i + 1} 条记录缺少卡池。");
            if (poolId.Length > 80) throw new FormatException($"第 {i + 1} 条记录卡池编号过长。");
            var def = DefinitionOf(poolId, row);
            int level = LevelOf(row, def);
            DateTimeOffset instant = ParseTime(FirstText(row, "time", "date", "pulled_at", "timestamp"));
            string seen = Text(row["seen_order"]);
            int tie = seen.Length > 0 && int.TryParse(seen, NumberStyles.Integer, CultureInfo.InvariantCulture, out int t)
                ? t : i;
            string itemType = FirstText(row, "item_type", "item_type_name").Trim();
            if (itemType.Length > 40) throw new FormatException($"第 {i + 1} 条记录物品类型过长。");
            prepared.Add((new GachaEntry("", poolId, name, itemType,
                instant.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                level, RarityOf(level), IsUpOf(level), 0), instant.ToUnixTimeSeconds(), tie, i));
        }
        prepared.Sort((a, b) =>
        {
            int c = a.Instant.CompareTo(b.Instant);
            if (c != 0) return c;
            c = a.Tie.CompareTo(b.Tie);
            return c != 0 ? c : a.Index.CompareTo(b.Index);
        });
        return FinaliseIds(uid, prepared.Select(p => p.Entry).ToList());
    }

    public static List<GachaEntry> FinaliseIds(string uid, IReadOnlyList<GachaEntry> records)
    {
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        var result = new List<GachaEntry>(records.Count);
        for (int i = 0; i < records.Count; i++)
        {
            GachaEntry source = records[i];
            string group = string.Join('|', source.PoolId, source.Time, source.Name, source.ItemType);
            int occurrence = counts.GetValueOrDefault(group, 0);
            counts[group] = occurrence + 1;
            byte[] hash = SHA1.HashData(Encoding.UTF8.GetBytes($"{uid}|{group}|{occurrence}"));
            string id = Convert.ToHexString(hash)[..20].ToLowerInvariant();
            result.Add(source with { Id = id, SeenOrder = i });
        }
        return result;
    }

    public static (List<GachaEntry> Merged, int Inserted) MergeRecords(
        IReadOnlyList<GachaEntry> existing, IReadOnlyList<GachaEntry> incoming)
    {
        var map = new Dictionary<string, GachaEntry>(StringComparer.Ordinal);
        foreach (var r in existing)
        {
            if (r.Id.Length > 0) map[r.Id] = r;
        }
        int inserted = 0;
        foreach (var r in incoming)
        {
            if (!map.ContainsKey(r.Id)) inserted++;
            map[r.Id] = r;
        }

        var ordered = map.Values.OrderBy(r => r.Time, StringComparer.Ordinal)
            .ThenBy(r => r.SeenOrder).ToList();
        return (ordered, inserted);
    }

    private static PoolStats SummarisePool(PoolDef def, List<GachaEntry> records)
    {
        var orderedRows = records.OrderBy(r => r.Time, StringComparer.Ordinal)
            .ThenBy(r => r.SeenOrder).ToList();
        int anyCounter = 0, upCounter = 0, pulls = 0, fourStars = 0;
        int lastFivePosition = 0, lastUpPosition = 0;
        bool anyAnchor = false, upAnchor = false;
        var events = new List<FiveEvent>();
        var fourEvents = new List<FourEvent>();
        foreach (var r in orderedRows)
        {
            pulls++;
            anyCounter++;
            if (def.Basis == "up") upCounter++;
            if (r.Rarity == 4)
            {
                fourStars++;
                fourEvents.Add(new FourEvent(r.Id, def.Id.ToString(CultureInfo.InvariantCulture),
                    r.Name, r.ItemType, r.Time, anyCounter));
            }
            if (r.Rarity != 5) continue;
            string poolId = def.Id.ToString(CultureInfo.InvariantCulture);
            events.Add(new FiveEvent(r.Id, poolId, def.Name, r.Name, r.ItemType, r.Time,
                r.IsUp, anyCounter, def.Basis == "up" ? upCounter : null, pulls, def.HasUp));
            lastFivePosition = pulls;
            anyAnchor = true;
            anyCounter = 0;
            if (def.Basis == "up" && r.IsUp)
            {
                upAnchor = true;
                lastUpPosition = pulls;
                upCounter = 0;
            }
        }
        int current = def.Basis == "up" ? upCounter : anyCounter;
        bool anchor = def.Basis == "up" ? upAnchor : anyAnchor;
        bool invalid = false;
        if (def.HardPity > 0)
        {

            int fiveStarCap = def.Basis == "up" ? Math.Min(80, def.HardPity) : def.HardPity;

            invalid = events.Any(e =>
                e.FivePity > fiveStarCap
                || (e.UpPity is not null && e.UpPity > def.HardPity)
                || (e.UpPity is not null && e.UpPity == def.HardPity && !e.IsUp))
                || current >= def.HardPity;
        }
        string status = invalid ? "invalid"
            : def.Id == 4001 && def.HardPity > 0 && pulls >= def.HardPity ? "debut_limit"
            : !anchor ? (records.Count > 0 ? "lower_bound" : "empty")
            : "ok";
        int upFive = events.Count(e => e.IsUp);
        double? first = records.Count > 0 ? ParseTime(records[0].Time).ToUnixTimeSeconds() : null;
        double? last = records.Count > 0 ? ParseTime(records[^1].Time).ToUnixTimeSeconds() : null;
        return new PoolStats(
            def.Id.ToString(CultureInfo.InvariantCulture), def.Name, def.Kind, def.HasUp, def.Basis, def.HardPity,
            pulls, fourStars, events.Count, upFive, events.Count - upFive,
            current, anchor, status,
            events.Count > 0 ? (double)lastFivePosition / events.Count : null,
            def.Basis == "up" && upFive > 0 ? (double)lastUpPosition / upFive : null,
            events, fourEvents, first, last);
    }

    public static Summary Summarise(IReadOnlyList<GachaEntry> records)
    {
        var grouped = new Dictionary<string, List<GachaEntry>>(StringComparer.Ordinal);
        foreach (var r in records)
        {
            if (!grouped.TryGetValue(r.PoolId, out var bucket))
                grouped[r.PoolId] = bucket = [];
            bucket.Add(r);
        }
        var ids = PoolOrder.Select(id => id.ToString(CultureInfo.InvariantCulture))
            .Where(grouped.ContainsKey).ToList();
        ids.AddRange(grouped.Keys.Where(k => !int.TryParse(k, out int n) || !Pools.ContainsKey(n)).OrderBy(k => k, StringComparer.Ordinal));

        var poolStats = new List<PoolStats>();
        var events = new List<FiveEvent>();
        foreach (string poolId in ids)
        {
            var def = DefinitionOf(poolId);
            var stat = SummarisePool(def, grouped[poolId]);
            poolStats.Add(stat);
            events.AddRange(stat.Events);
        }
        events.Sort((a, b) =>
        {
            int c = string.CompareOrdinal(b.Time, a.Time);
            return c != 0 ? c : b.PoolPull.CompareTo(a.PoolPull);
        });
        int fiveStars = poolStats.Sum(p => p.FiveStars);
        int totalPulls = poolStats.Sum(p => p.Pulls);
        double completedPulls = poolStats.Where(p => p.AverageFiveStars is not null)
            .Sum(p => p.AverageFiveStars!.Value * p.FiveStars);
        double completedUpPulls = poolStats.Where(p => p.AverageUpFiveStars is not null)
            .Sum(p => p.AverageUpFiveStars!.Value * p.UpFiveStars);
        var limited = events.Where(e => e.Limited).ToList();
        int limitedUp = limited.Count(e => e.IsUp);
        return new Summary(
            totalPulls, poolStats.Sum(p => p.FourStars), fiveStars,
            limitedUp, limited.Count - limitedUp,
            limited.Count > 0 ? (double)limitedUp / limited.Count : null,
            fiveStars > 0 ? completedPulls / fiveStars : null,
            limitedUp > 0 && completedUpPulls > 0 ? completedUpPulls / limitedUp : null,
            fiveStars > 0 ? (double)totalPulls / fiveStars : null,
            poolStats, events);
    }

    public const string UgfGameId = "silver-palace";

    public static JsonObject BuildUgf(string uid, IReadOnlyList<GachaEntry> records)
    {
        var ordered = records.OrderBy(r => r.Time, StringComparer.Ordinal).ThenBy(r => r.SeenOrder).ToList();
        var now = DateTimeOffset.UtcNow.ToOffset(CnOffset);
        var list = new JsonArray();
        foreach (var r in ordered)
        {
            list.Add(new JsonObject
            {
                ["pool"] = r.PoolId,
                ["time"] = r.Time.Replace(' ', 'T') + "+08:00",
                ["item_id"] = "",
                ["name"] = r.Name,
                ["item_type"] = r.ItemType,
                ["rarity"] = r.Rarity,
                ["count"] = 1,
                ["id"] = r.Id,
                ["x_silverpalace"] = new JsonObject
                {
                    ["level"] = r.Level,
                    ["is_up"] = r.IsUp,
                    ["pool_name"] = DefinitionOf(r.PoolId).Name,
                    ["seen_order"] = r.SeenOrder,
                },
            });
        }
        return new JsonObject
        {
            ["format"] = "UGF",
            ["version"] = "1.3",
            ["exporter"] = new JsonObject
            {
                ["name"] = "Arietta-SilverPalace GamePacks",
                ["version"] = "1.0.0",
                ["exported_at"] = now.ToString("yyyy-MM-dd'T'HH:mm:sszzz", CultureInfo.InvariantCulture),
            },
            ["accounts"] = new JsonArray
            {
                new JsonObject
                {
                    ["game"] = UgfGameId,
                    ["uid"] = uid,
                    ["timezone"] = "+08:00",
                    ["lang"] = "zh-Hans",
                    ["records"] = list,
                },
            },
        };
    }

    public static (string Uid, List<GachaEntry> Rows) ParseImport(JsonNode? raw, string? fallbackUid)
    {
        if (raw is JsonValue str && str.GetValueKind() == JsonValueKind.String)
        {
            string text = str.GetValue<string>() ?? "";
            if (text.Length > MaxImportChars)
                throw new FormatException("导入文件过大，请拆分后再导入。");
            try { raw = JsonNode.Parse(text); }
            catch { throw new FormatException("导入文件不是有效的 JSON。"); }
        }
        if (raw is not JsonObject doc)
            throw new FormatException("文件内容不是有效的抽卡记录。");

        JsonArray? rows = null;
        string uid = "";
        if (doc["accounts"] is JsonArray ugfAccounts)
        {

            var candidates = ugfAccounts.OfType<JsonObject>().ToList();
            JsonObject? chosen = candidates.FirstOrDefault(a =>
                Text(a["game"]).Equals(UgfGameId, StringComparison.OrdinalIgnoreCase)
                && (fallbackUid is null || Text(a["uid"]) == fallbackUid.Trim()));
            chosen ??= candidates.FirstOrDefault(a => Text(a["game"]).Equals(UgfGameId, StringComparison.OrdinalIgnoreCase));
            chosen ??= candidates.FirstOrDefault(a => Text(a["game"]).Length == 0 && Text(a["uid"]).Length > 0);
            if (chosen is null) throw new FormatException("导入文件没有白银之城的账号记录。");
            uid = Text(chosen["uid"]);
            rows = TakeRows(chosen, "records", "list");
        }
        else
        {
            JsonObject? section = null;
            foreach (string key in new[] { "silverpalace", "silver_palace", "silver", "sp" })
            {
                if (doc[key] is not JsonNode node) continue;
                if (node is JsonObject obj)
                {
                    section = obj;
                }
                else if (node is JsonArray accounts)
                {
                    JsonObject? chosen = null;
                    if (fallbackUid is not null)
                        chosen = accounts.OfType<JsonObject>()
                            .FirstOrDefault(a => Text(a["uid"]) == fallbackUid.Trim());
                    chosen ??= accounts.OfType<JsonObject>().FirstOrDefault();
                    if (chosen is null) throw new FormatException("导入文件没有可用的账号记录。");
                    section = chosen;
                }
                else throw new FormatException("白银之城区段格式无效。");
                break;
            }
            if (section is not null)
            {
                uid = Text(section["uid"]);
                rows = TakeRows(section, "list", "records");
            }
            if (rows is null)
            {
                rows = TakeRows(doc, "list", "records", "log_data");
                if (rows is null && doc["data"] is JsonObject data)
                    rows = TakeRows(data, "log_data", "list", "records");
                if (uid.Length == 0) uid = Text(doc["uid"]);
            }
        }
        if (rows is null || rows.Count == 0)
            throw new FormatException("导入文件里没有抽卡记录。");
        if (uid.Length == 0) uid = fallbackUid?.Trim() ?? "";
        if (uid.Length == 0) throw new FormatException("导入文件没有 UID，无法确定账号。");

        var prepared = new List<JsonObject>();
        foreach (var item in rows)
        {
            if (item is not JsonObject row) throw new FormatException("第 " + (prepared.Count + 1) + " 条记录不是对象。");
            var mapped = new JsonObject();
            foreach (var kv in row) mapped[kv.Key] = kv.Value?.DeepClone();
            CopyAlias(mapped, "item_name", "name");
            CopyAlias(mapped, "item_type_name", "item_type");
            CopyAlias(mapped, "rank_type", "rarity");
            CopyAlias(mapped, "pulled_at", "time");
            CopyAlias(mapped, "date", "time");
            CopyAlias(mapped, "timestamp", "time");
            CopyAlias(mapped, "pool", "pool_id");

            if (mapped["x_silverpalace"] is JsonObject extra)
                foreach (var kv in extra)
                    if (mapped[kv.Key] is null) mapped[kv.Key] = kv.Value?.DeepClone();
            prepared.Add(mapped);
        }
        return (uid, NormaliseRecords(uid, prepared));
    }

    private static void CopyAlias(JsonObject row, string from, string to)
    {
        if (row[from] is not null && row[to] is null) row[to] = row[from]?.DeepClone();
    }

    private static JsonArray? TakeRows(JsonObject obj, params string[] keys)
    {
        JsonArray? found = null;
        foreach (string key in keys)
        {
            if (obj[key] is not JsonArray arr) continue;
            if (found is not null && arr.ToJsonString() != found.ToJsonString())
                throw new FormatException("导入文件里存在多个不一致的记录列表。");
            found = arr;
        }
        return found;
    }

    public static string Text(JsonNode? node)
        => node is null ? "" : node.GetValueKind() == JsonValueKind.String
            ? node.GetValue<string>() ?? "" : node.ToJsonString().Trim('"');

    private static string FirstText(JsonObject obj, params string[] keys)
    {
        foreach (string key in keys)
        {
            string value = Text(obj[key]);
            if (value.Length > 0) return value;
        }
        return "";
    }
}
