using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Arietta.Features.GamePacks;

namespace SilverPalace.Plugin;

public static class GachaStore
{
    public const string PackId = "silver-palace";
    public const string CredentialPrefix = "sp-uid:";
    private const string CachePrefix = "gacha-";
    private const int Version = 1;

    private static string Key(string uid) => CachePrefix + uid + ".json";

    public static string CredentialFor(string uid) => CredentialPrefix + uid;

    public static string? UidFromCredential(string? credential)
    {
        string text = (credential ?? "").Trim();
        return text.StartsWith(CredentialPrefix, StringComparison.Ordinal)
            && text.Length > CredentialPrefix.Length
            ? text[CredentialPrefix.Length..] : null;
    }

    public static List<(string Uid, string UpdatedAt)> Accounts()
    {
        var result = new List<(string Uid, string UpdatedAt)>();
        foreach (string name in PackDataStore.List(PackId, CachePrefix))
        {
            if (!name.EndsWith(".json", StringComparison.OrdinalIgnoreCase)) continue;
            string uid = name[CachePrefix.Length..^5];
            if (!GachaData.UidRegex().IsMatch(uid)) continue;
            string? text = PackDataStore.GetText(PackId, name);
            string updated = "";
            try
            {
                if (JsonNode.Parse(text ?? "") is JsonObject obj)
                    updated = GachaData.Text(obj["updated_at"]);
            }
            catch { }
            result.Add((uid, updated));
        }
        result.Sort((a, b) => string.CompareOrdinal(b.UpdatedAt, a.UpdatedAt));
        return result;
    }

    public static List<GachaData.GachaEntry> Load(string uid)
    {
        if (!GachaData.UidRegex().IsMatch(uid.Trim())) return [];
        string? text = PackDataStore.GetText(PackId, Key(uid.Trim()));
        if (string.IsNullOrEmpty(text)) return [];
        try
        {
            if (JsonNode.Parse(text) is not JsonObject obj) return [];
            if (GachaData.Text(obj["uid"]) != uid.Trim()) return [];
            if (obj["records"] is not JsonArray array) return [];
            var rows = new List<JsonObject>();
            foreach (var item in array)
            {
                if (item is JsonObject row) rows.Add(row);
            }
            return GachaData.NormaliseRecords(uid.Trim(), rows);
        }
        catch
        {
            return [];
        }
    }

    public static string UpdatedAt(string uid)
    {
        string? text = PackDataStore.GetText(PackId, Key(uid.Trim()));
        try
        {
            return text is not null && JsonNode.Parse(text) is JsonObject obj
                ? GachaData.Text(obj["updated_at"]) : "";
        }
        catch { return ""; }
    }

    public static void Save(string uid, IReadOnlyList<GachaData.GachaEntry> records)
    {
        uid = uid.Trim();
        if (!GachaData.UidRegex().IsMatch(uid)) return;
        var array = new JsonArray();
        foreach (var r in records)
        {
            array.Add(new JsonObject
            {
                ["id"] = r.Id,
                ["pool_id"] = r.PoolId,
                ["name"] = r.Name,
                ["item_type"] = r.ItemType,
                ["time"] = r.Time,
                ["level"] = r.Level,
                ["rarity"] = r.Rarity,
                ["is_up"] = r.IsUp,
                ["seen_order"] = r.SeenOrder,
            });
        }
        var doc = new JsonObject
        {
            ["version"] = Version,
            ["uid"] = uid,
            ["updated_at"] = DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
            ["records"] = array,
        };
        PackDataStore.SetText(PackId, Key(uid), doc.ToJsonString());
    }

    public static (int Inserted, int Total) Merge(string uid, IReadOnlyList<GachaData.GachaEntry> incoming)
    {
        uid = uid.Trim();
        var existing = Load(uid);
        if (incoming.Count == 0) return (0, existing.Count);
        var (merged, inserted) = GachaData.MergeRecords(existing, incoming);
        if (inserted > 0 || existing.Count == 0) Save(uid, merged);
        return (inserted, merged.Count);
    }

    public static void Delete(string uid)
    {
        if (GachaData.UidRegex().IsMatch(uid.Trim())) PackDataStore.Delete(PackId, Key(uid.Trim()));
    }

    public static void RegisterAccount(string uid, string nickname)
    {
        uid = uid.Trim();
        if (!GachaData.UidRegex().IsMatch(uid)) return;
        string credential = CredentialFor(uid);
        string existing = PackDataStore.GetText(PackId, PackDataStore.CommunityCredentialName) ?? "";
        if (string.IsNullOrEmpty(existing) || existing.StartsWith(CredentialPrefix, StringComparison.Ordinal))
        {
            PackDataStore.SetText(PackId, PackDataStore.CommunityCredentialName, credential);
        }
        var entry = new PackAccountEntry
        {
            Credential = credential,
            Uid = uid,
            Name = nickname ?? "",
        };
        PackDataStore.SetText(PackId, PackDataStore.CommunityAccountPrefix + PackDataStore.AccountKey(entry),
            JsonSerializer.Serialize(entry));
    }
}
