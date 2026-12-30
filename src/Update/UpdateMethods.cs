using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace SilverPalace.Plugin;

public static partial class UpdateMethods
{
    private const string UpdaterExe = "bin/update-provider.exe";
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(25) };

    private static string ReadLocalVersion(string gameDir)
    {
        string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string[] candidates =
        [
            Path.Combine(localAppData, "SilverPalace", "Saved", "Version", "Version.txt"),
            Path.Combine(gameDir, "SilverPalace", "Saved", "Version", "Version.txt"),
        ];
        foreach (string path in candidates)
        {
            try
            {
                if (File.Exists(path))
                {
                    string text = File.ReadAllText(path);
                    return new string(text.Where(c => !char.IsWhiteSpace(c)).ToArray());
                }
            }
            catch (IOException) { }
        }
        return "";
    }

    public static async Task<object> Update(JsonObject p, CancellationToken ct)
    {
        string server = (p["server"]?.GetValue<string>() ?? "CN").Trim().ToUpperInvariant();
        string gameDir = (p["dir"]?.GetValue<string>() ?? "").Trim();
        LysCrypto.Context ctx = BuildContext(server, gameDir);

        string gameDataJson = await RequestDecrypted(ctx, LysCrypto.ApiGetGameDataV7,
            LysCrypto.BuildGameDataV7Body(ctx), ct).ConfigureAwait(false);
        using JsonDocument doc = JsonDocument.Parse(gameDataJson);
        JsonElement root = doc.RootElement;

        string latest = GetStr(root, "version", "current");
        if (latest.Length == 0)
        {
            throw new InvalidOperationException("白银之城官方响应缺少 version.current。");
        }
        string local = ReadLocalVersion(gameDir);
        long requiredDisk = root.TryGetProperty("requiredDiskSpace", out var dEl) && dEl.TryGetInt64(out var dv)
            ? dv : 0;

        bool hasLocalInstall = local.Length > 0 && gameDir.Length > 0
            && File.Exists(Path.Combine(gameDir, "SilverPalaceClient.exe"));
        string kind = !hasLocalInstall
            ? "install"
            : CompareVersions(local, latest) < 0 ? "update" : "up-to-date";

        JsonElement cdnNodes = default;
        string[] nodes = root.TryGetProperty("mainPackageCdnNodes", out cdnNodes)
            && cdnNodes.ValueKind == JsonValueKind.Array
            ? cdnNodes.EnumerateArray().Select(x => x.GetString() ?? "").Where(x => x.Length > 0).ToArray()
            : [];
        if (nodes.Length == 0) nodes = ["https://sppkgprod.silverpalacegame.com/"];

        if (kind == "up-to-date")
        {
            return new { kind, version = local, latest, total_bytes = 0L };
        }

        string fullUrl = GetStr(root, "fullPackageManifest", "manifestFileUrl");
        if (fullUrl.Length == 0)
        {
            throw new InvalidOperationException("白银之城官方响应缺少 fullPackageManifest。");
        }
        string manifestPlain = await FetchTextAsync(JoinUrl(nodes[0], fullUrl), ct).ConfigureAwait(false);
        string chunksJson = LysCrypto.DecryptManifest(manifestPlain);
        using JsonDocument cdoc = JsonDocument.Parse(chunksJson);
        JsonElement chunks = cdoc.RootElement.GetProperty("full_package").GetProperty("chunks");

        var parts = new List<object>();
        long downloadBytes = 0;
        foreach (JsonElement chunk in chunks.EnumerateArray())
        {
            string url = GetStr(chunk, "url");
            string md5 = GetStr(chunk, "full_md5");
            long size = chunk.TryGetProperty("size", out var sEl) && sEl.TryGetInt64(out var sv) ? sv : 0;
            if (url.Length == 0) continue;
            parts.Add(new { url = JoinUrl(nodes[0], url), md5, size });
            downloadBytes += size;
        }
        if (parts.Count == 0)
        {
            throw new InvalidOperationException("白银之城全量包清单为空。");
        }

        long extractedBytes = 0;
        string fileListUrl = GetStr(root, "fileListManifest", "manifestFileUrl");
        if (fileListUrl.Length > 0)
        {
            try
            {
                string filesPlain = await FetchTextAsync(JoinUrl(nodes[0], fileListUrl), ct).ConfigureAwait(false);
                string filesJson = LysCrypto.DecryptManifest(filesPlain);
                using JsonDocument fdoc = JsonDocument.Parse(filesJson);
                JsonElement files = fdoc.RootElement.GetProperty("files");
                foreach (JsonElement f in files.EnumerateArray())
                {
                    if (f.TryGetProperty("size", out var sEl) && sEl.TryGetInt64(out var sv))
                    {
                        extractedBytes += sv;
                    }
                }
            }
            catch (Exception ex) when (ex is HttpRequestException or JsonException
                or System.Security.Cryptography.CryptographicException or KeyNotFoundException)
            {

                extractedBytes = 0;
            }
        }
        if (extractedBytes <= 0) extractedBytes = downloadBytes;
        long totalBytes = downloadBytes + extractedBytes;

        var manifest = new
        {
            url = JoinUrl(nodes[0], fullUrl),
            cipher = "aes-192-cbc",
            key_b64 = LysCrypto.PubKeyAesKeyB64,
            iv_b64 = LysCrypto.PubKeyAesIvB64,
            format = "sp-full-zip-chunks",
            base_url = nodes[0].TrimEnd('/') + "/",
        };
        var delta = new
        {
            password = (string?)null,
            parts,
            download_bytes = downloadBytes,
            staging_bytes = extractedBytes,
        };
        return new
        {
            kind,
            version = local.Length == 0 ? null : local,
            latest,
            total_bytes = totalBytes,
            manifest,
            delta,
        };
    }

    public static bool SelfTestServerPubKey()
        => string.Equals(LysCrypto.DecryptServerPubKey(), LysCrypto.ServerPubKeySpkiB64,
            StringComparison.Ordinal);

    public static async Task InvokeUpdateStreamAsync(string method, string paramsJson,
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
        string packDir = (p["pack_dir"]?.GetValue<string>() ?? "").Trim();
        if (packDir.Length == 0)
        {
            throw new InvalidOperationException("白银之城更新缺少 pack_dir。");
        }
        string exe = Path.Combine(packDir, UpdaterExe);
        if (!File.Exists(exe))
        {
            throw new InvalidOperationException($"缺少更新执行体：{exe}");
        }

        var psi = new ProcessStartInfo
        {
            FileName = exe,
            WorkingDirectory = packDir,
            UseShellExecute = false,
            CreateNoWindow = true,
            WindowStyle = ProcessWindowStyle.Hidden,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = new UTF8Encoding(false),
            StandardErrorEncoding = new UTF8Encoding(false),
        };
        using Process process = Process.Start(psi)
            ?? throw new InvalidOperationException("无法启动白银之城更新执行体。");
        using CancellationTokenRegistration reg = ct.Register(() =>
        {
            try { process.Kill(entireProcessTree: true); } catch { }
        });

        Task stderr = Task.Run(async () =>
        {
            try
            {
                while (await process.StandardError.ReadLineAsync().ConfigureAwait(false) is { } line)
                {
                    Debug.WriteLine($"[silver-updater] {line}");
                }
            }
            catch { }
        }, CancellationToken.None);

        try
        {
            string request = new JsonObject
            {
                ["id"] = 1,
                ["method"] = method,
                ["params"] = p.DeepClone(),
            }.ToJsonString();
            try
            {
                await process.StandardInput.WriteLineAsync(request.AsMemory(), ct).ConfigureAwait(false);
                await process.StandardInput.FlushAsync(ct).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is IOException or ObjectDisposedException or OperationCanceledException)
            {

            }

            while (await process.StandardOutput.ReadLineAsync(ct).ConfigureAwait(false) is { } line)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                ct.ThrowIfCancellationRequested();
                onLine(line);
            }
            await process.WaitForExitAsync(ct).ConfigureAwait(false);
            ct.ThrowIfCancellationRequested();
            if (process.ExitCode != 0)
            {
                throw new InvalidOperationException($"白银之城更新执行体退出码 {process.ExitCode}。");
            }
        }
        finally
        {
            try { process.StandardInput.Close(); } catch { }
            await stderr.ConfigureAwait(false);
        }
    }

    private static LysCrypto.Context BuildContext(string server, string gameDir)
    {
        bool gl = server.Equals("GL", StringComparison.OrdinalIgnoreCase);
        return new LysCrypto.Context(
            Server: server,
            Env: gl ? "official_global_release" : "official_cn_release",
            Region: gl ? "glb_release" : "cn_release",
            LaunchVersion: gl ? "1.2.8.2345" : "1.2.8.2416",
            GameVersion: ReadLocalVersion(gameDir),
            ClientIp: "127.0.0.1",
            Udid: "");
    }

    private static async Task<string> RequestDecrypted(LysCrypto.Context ctx, string api,
        byte[] plainBody, CancellationToken ct)
    {
        foreach (string baseUrl in LysCrypto.ServersFor(ctx.Server))
        {
            try
            {
                using var req = new HttpRequestMessage(HttpMethod.Post, baseUrl + api);
                req.Headers.TryAddWithoutValidation("X-Launch-Version", ctx.LaunchVersion);
                req.Headers.TryAddWithoutValidation("X-Game-Version", ctx.GameVersion);
                req.Headers.TryAddWithoutValidation("X-Game-Region", ctx.Region);
                req.Headers.TryAddWithoutValidation("X-Game-Env", ctx.Env);

                LysCrypto.Session session = LysCrypto.PreparePost(req, plainBody);
                using HttpResponseMessage resp = await Http.SendAsync(req, ct).ConfigureAwait(false);
                if (!resp.IsSuccessStatusCode) continue;
                string text = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
                using JsonDocument doc = JsonDocument.Parse(text);
                int code = doc.RootElement.TryGetProperty("code", out var cEl) && cEl.TryGetInt32(out var cv)
                    ? cv : -1;
                if (code != 0 || !doc.RootElement.TryGetProperty("data", out var dataEl)
                    || dataEl.ValueKind != JsonValueKind.String)
                {
                    continue;
                }
                return session.DecryptResponse(dataEl.GetString()!);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex) when (ex is HttpRequestException or JsonException
                or InvalidOperationException or System.Security.Cryptography.CryptographicException)
            {

            }
        }
        throw new InvalidOperationException("白银之城官方更新服务器均不可达或响应无法解密。");
    }

    private static async Task<string> FetchTextAsync(string url, CancellationToken ct)
    {
        try
        {
            return await Http.GetStringAsync(url, ct).ConfigureAwait(false);
        }
        catch (HttpRequestException)
        {
            using var proxy = new HttpClient(new HttpClientHandler
            {
                Proxy = new System.Net.WebProxy("http://127.0.0.1:7897"),
                UseProxy = true,
            }) { Timeout = TimeSpan.FromSeconds(25) };
            return await proxy.GetStringAsync(url, ct).ConfigureAwait(false);
        }
    }

    private static string JoinUrl(string baseUrl, string rel)
    {
        string b = baseUrl.TrimEnd('/');
        string r = rel.TrimStart('/');
        return b + "/" + r;
    }

    private static string GetStr(JsonElement obj, params string[] path)
    {
        JsonElement cur = obj;
        foreach (string key in path)
        {
            if (cur.ValueKind != JsonValueKind.Object || !cur.TryGetProperty(key, out cur))
            {
                return "";
            }
        }
        return cur.ValueKind == JsonValueKind.String ? cur.GetString() ?? "" : "";
    }

    private static int CompareVersions(string a, string b)
    {
        int[] pa = a.Split('.').Select(x => int.TryParse(x, out var n) ? n : 0).ToArray();
        int[] pb = b.Split('.').Select(x => int.TryParse(x, out var n) ? n : 0).ToArray();
        int len = Math.Max(pa.Length, pb.Length);
        for (int i = 0; i < len; i++)
        {
            int x = i < pa.Length ? pa[i] : 0;
            int y = i < pb.Length ? pb[i] : 0;
            if (x != y) return x < y ? -1 : 1;
        }
        return 0;
    }
}
