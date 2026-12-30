using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace SilverPalace.Plugin;

public static partial class UpdateMethods
{
    public static async Task InvokeRepairStreamAsync(string method, string paramsJson,
        CancellationToken ct, Action<string> onLine)
    {
        JsonObject p;
        try
        {
            p = JsonNode.Parse(paramsJson) as JsonObject ?? new JsonObject();
        }
        catch
        {
            p = new JsonObject();
        }

        string server = (p["server"]?.GetValue<string>() ?? "CN").Trim().ToUpperInvariant();
        string gameDir = (p["dir"]?.GetValue<string>() ?? p["game_dir"]?.GetValue<string>() ?? "").Trim();
        bool dryRun = p["dry_run"] is JsonValue dv && dv.TryGetValue<bool>(out bool d) && d;

        LysCrypto.Context ctx = BuildContext(server, gameDir);
        string gameDataJson = await RequestDecrypted(ctx, LysCrypto.ApiGetGameDataV7,
            LysCrypto.BuildGameDataV7Body(ctx), ct).ConfigureAwait(false);
        using JsonDocument doc = JsonDocument.Parse(gameDataJson);
        JsonElement root = doc.RootElement;

        string latest = GetStr(root, "version", "current");
        string[] nodes = root.TryGetProperty("mainPackageCdnNodes", out var nEl)
            && nEl.ValueKind == JsonValueKind.Array
            ? nEl.EnumerateArray().Select(x => x.GetString() ?? "").Where(x => x.Length > 0).ToArray()
            : [];
        if (nodes.Length == 0) nodes = ["https://sppkgprod.silverpalacegame.com/"];

        string fileListUrl = GetStr(root, "fileListManifest", "manifestFileUrl");
        if (fileListUrl.Length == 0)
        {
            throw new InvalidOperationException("白银之城官方响应缺少 fileListManifest。");
        }
        string filesPlain = await FetchTextAsync(JoinUrl(nodes[0], fileListUrl), ct).ConfigureAwait(false);
        string filesJson = LysCrypto.DecryptManifest(filesPlain);
        using JsonDocument fdoc = JsonDocument.Parse(filesJson);

        var repairFiles = new List<object>();
        long totalSize = 0;
        foreach (JsonElement f in fdoc.RootElement.GetProperty("files").EnumerateArray())
        {
            string path = GetStr(f, "file_path");
            string md5 = GetStr(f, "full_md5");
            string url = GetStr(f, "url");
            long size = f.TryGetProperty("size", out var sEl) && sEl.TryGetInt64(out var sv) ? sv : 0;
            if (path.Length == 0 || url.Length == 0 || md5.Length == 0) continue;
            repairFiles.Add(new { path, size, md5, url = JoinUrl(nodes[0], url) });
            totalSize += size;
        }
        if (repairFiles.Count == 0)
        {
            throw new InvalidOperationException("白银之城修复文件清单为空。");
        }
        Debug.WriteLine($"[silver-repair] m61 files={repairFiles.Count} total={totalSize} latest={latest}");

        var exeParams = new JsonObject
        {
            ["game_dir"] = gameDir,
            ["latest"] = latest,
            ["base_url"] = nodes[0].TrimEnd('/') + "/",
            ["dry_run"] = dryRun,
            ["repair_files"] = JsonSerializer.SerializeToNode(repairFiles),
        };
        foreach (string key in new[] { "pack_dir", "ui_lang", "download_options" })
        {
            if (p[key] is JsonNode node) exeParams[key] = node.DeepClone();
        }

        await InvokeUpdateStreamAsync(method, exeParams.ToJsonString(), ct, onLine).ConfigureAwait(false);
    }
}
