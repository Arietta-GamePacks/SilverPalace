using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Arietta;

namespace SilverPalace.Plugin;

public static partial class GameAccountStore
{
    private const string PackId = "silver-palace";
    private const string SnapshotDir = "account-snapshots";
    private const string MetaFile = "snapshot.json";
    private const string DataDir = "data";
    private const string SdkDataRel = @"SilverPalace\Saved\HeSDK\Data";
    private const string MmkvName = "HeSDK";
    private const string ExeConfigPrefix = "PackExePath_";

    private const string GlobalServerSlug = "global";

    private const string KeyGameUserId = "HeSDKUserInfo.HeSDKGameUserId";
    private const string KeyGameRoleId = "HeSDKUserInfo.HeSDKGameRoleId";

    private const string KeyNotifyId = "HeSDKUserInfo.HeSDKGameNotifyId";

    private static readonly string[] GameProcessNames =
        ["SilverPalaceClient-Win64-Shipping", "SilverPalaceClient"];

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
    };

    [GeneratedRegex(@"SilverPalacerPath""\s*:\s*""([^""]+)""")]
    private static partial Regex LauncherPathRegex();

    private sealed class Snapshot
    {
        [JsonPropertyName("version")] public int Version { get; set; } = 1;
        [JsonPropertyName("id")] public string Id { get; set; } = "";
        [JsonPropertyName("accountId")] public string AccountId { get; set; } = "";
        [JsonPropertyName("server")] public string Server { get; set; } = "";
        [JsonPropertyName("uid")] public string Uid { get; set; } = "";
        [JsonPropertyName("fingerprint")] public string Fingerprint { get; set; } = "";
        [JsonPropertyName("files")] public Dictionary<string, string> Files { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    }

    public static void RememberRoot(string server, string gameRoot)
    {
        if (string.IsNullOrWhiteSpace(gameRoot) || !Directory.Exists(gameRoot)) return;

        if (!ServerMatches(gameRoot, server)) return;
        string path = RootMapPath(server);
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, JsonSerializer.Serialize(new { gameRoot = Path.GetFullPath(gameRoot.Trim().Trim('"')) }));
        }
        catch { }
    }

    public static JsonObject List(string server, string lang, string? gameRoot = null)
    {
        string root = ResolveGameRoot(server, gameRoot);
        EnsureAutoSave(server, root, lang);
        return BuildList(server, root);
    }

    public static JsonObject Save(string server, string lang, string? gameRoot = null)
    {
        EnsureGameClosed(lang);
        string root = ResolveGameRoot(server, gameRoot);
        string active = SdkDataPath(root, server);
        if (active.Length == 0)
            throw new InvalidOperationException(PackLang.Text(lang, "provider.error.noActiveAccount"));
        CreateOrUpdateSnapshot(server, root, active, lang);
        return BuildList(server, root);
    }

    public static JsonObject Switch(string server, string id, string lang, string? gameRoot = null)
    {
        EnsureGameClosed(lang);
        if (string.IsNullOrWhiteSpace(id) || id is "." or ".."
            || id.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            throw new InvalidOperationException(PackLang.Text(lang, "provider.error.accountNotFound"));
        }
        string root = ResolveGameRoot(server, gameRoot);

        if (id == "current") return BuildList(server, root);

        string snapshotPath = Path.Combine(StoreRoot(server), id, MetaFile);
        if (!TryLoadSnapshot(snapshotPath, out Snapshot? snapshot) || snapshot is null
            || !string.Equals(snapshot.Server, server, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(PackLang.Text(lang, "provider.error.accountNotFound"));
        }
        string dataPath = Path.Combine(Path.GetDirectoryName(snapshotPath)!, DataDir);
        if (!Same(snapshot.Files, CaptureFiles(dataPath)))
        {
            throw new InvalidOperationException(PackLang.Text(lang, "provider.error.badSnapshot"));
        }

        string active = SdkDataPath(root, server);
        if (active.Length == 0)
            throw new InvalidOperationException(PackLang.Text(lang, "provider.error.noActiveAccount"));

        string staging = active + ".staging-" + Guid.NewGuid().ToString("N");
        try
        {
            Directory.CreateDirectory(staging);
            CopyFiles(dataPath, staging, snapshot.Files.Keys);
            if (!Same(snapshot.Files, CaptureFiles(staging)))
            {
                throw new InvalidOperationException(PackLang.Text(lang, "provider.error.badSnapshot"));
            }
            ReplaceDirectory(staging, active);
        }
        finally
        {
            if (Directory.Exists(staging)) Directory.Delete(staging, true);
        }
        return BuildList(server, root);
    }

    private static JsonObject BuildList(string server, string gameRoot)
    {
        string active = SdkDataPath(gameRoot, server);
        string activeFingerprint = active.Length > 0 ? Fingerprint(CaptureFiles(active)) : "";
        string activeAccountId = ReadAccountId(active);
        string activeUid = ReadUid(active);

        var accounts = new JsonArray();
        string root = StoreRoot(server);
        if (Directory.Exists(root))
        {
            foreach (string dir in Directory.GetDirectories(root).OrderBy(d => d, StringComparer.OrdinalIgnoreCase))
            {
                if (TryLoadSnapshot(Path.Combine(dir, MetaFile), out Snapshot? snapshot)
                    && snapshot is not null
                    && string.Equals(snapshot.Server, server, StringComparison.OrdinalIgnoreCase))
                {
                    bool current = (!string.IsNullOrEmpty(activeAccountId) && activeAccountId == snapshot.AccountId)
                        || (activeFingerprint.Length > 0 && activeFingerprint == snapshot.Fingerprint);
                    accounts.Add(new JsonObject
                    {
                        ["id"] = snapshot.Id,
                        ["uid"] = snapshot.Uid,
                        ["current"] = current,
                    });
                }
            }
        }

        if (accounts.Count == 0 && active.Length > 0 && activeUid.Length > 0)
        {
            accounts.Add(new JsonObject
            {
                ["id"] = "current",
                ["uid"] = activeUid,
                ["current"] = true,
            });
        }
        return new JsonObject { ["accounts"] = accounts };
    }

    private static void EnsureAutoSave(string server, string gameRoot, string lang)
    {
        if (IsGameRunning()) return;
        string active = SdkDataPath(gameRoot, server);
        if (active.Length == 0) return;
        try
        {
            CreateOrUpdateSnapshot(server, gameRoot, active, lang);
        }
        catch { }
    }

    private static void CreateOrUpdateSnapshot(string server, string gameRoot, string active, string lang)
    {
        string uid = ReadUid(active);
        string accountId = ReadAccountId(active);
        Dictionary<string, string> before = CaptureFiles(active);
        if (before.Count == 0)
            throw new InvalidOperationException(PackLang.Text(lang, "provider.error.noActiveAccount"));
        string fingerprint = Fingerprint(before);
        string id = Sanitize(accountId.Length > 0 ? accountId : fingerprint);

        string root = StoreRoot(server);
        string destination = Path.Combine(root, id);
        string metaPath = Path.Combine(destination, MetaFile);
        bool existing = TryLoadSnapshot(metaPath, out Snapshot? old) && old is not null;
        if (existing && old!.Fingerprint == fingerprint && Same(old.Files, before))
            return;

        string staging = destination + ".staging-" + Guid.NewGuid().ToString("N");
        try
        {
            Directory.CreateDirectory(staging);
            string data = Path.Combine(staging, DataDir);
            CopyFiles(active, data, before.Keys);
            Dictionary<string, string> copied = CaptureFiles(data);
            if (!Same(before, copied) || !Same(before, CaptureFiles(active)))
                throw new InvalidOperationException(PackLang.Text(lang, "provider.error.cacheChanging"));

            var snapshot = new Snapshot
            {
                Id = id,
                AccountId = accountId,
                Server = server,
                Uid = uid,
                Fingerprint = fingerprint,
                Files = copied,
            };
            File.WriteAllText(Path.Combine(staging, MetaFile), JsonSerializer.Serialize(snapshot, JsonOptions));
            if (existing)
            {

                ReplaceDirectory(Path.Combine(staging, DataDir), Path.Combine(destination, DataDir));
                File.Copy(Path.Combine(staging, MetaFile), metaPath, overwrite: true);
            }
            else
            {
                ReplaceDirectory(staging, destination);
            }
        }
        finally
        {
            if (Directory.Exists(staging)) Directory.Delete(staging, true);
        }
    }

    private static string StoreRoot(string server)
        => Path.Combine(AppConfig.LocalFolder, "gamepacks", PackId, SnapshotDir, Sanitize(server));

    private static string RootMapPath(string server)
        => Path.Combine(AppConfig.LocalFolder, "gamepacks", PackId, SnapshotDir, "roots", $"active-{Sanitize(server)}.json");

    private static string ExeConfigKey(string server)
        => ExeConfigPrefix + PackId + (IsGlobal(server) ? "-" + GlobalServerSlug : "");

    private static bool IsGlobal(string server)
        => server.Equals("GL", StringComparison.OrdinalIgnoreCase);

    public static string ResolveGameRoot(string server, string? explicitRoot = null)
    {
        string Accept(string? candidate)
        {
            if (string.IsNullOrWhiteSpace(candidate)) return "";
            try
            {
                string p = Path.GetFullPath(candidate.Trim().Trim('"'));
                return ServerMatches(p, server) ? p : "";
            }
            catch { return ""; }
        }

        string explicitHit = Accept(explicitRoot);
        if (explicitHit.Length > 0) return explicitHit;

        try
        {
            string map = RootMapPath(server);
            if (File.Exists(map))
            {
                string? saved = JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(map))
                    .TryGetProperty("gameRoot", out JsonElement g) ? g.GetString() : null;
                string hit = Accept(saved);
                if (hit.Length > 0) return hit;
            }
        }
        catch { }

        try
        {
            string? exe = AppConfig.GetConfig(ExeConfigKey(server));
            if (!string.IsNullOrWhiteSpace(exe) && File.Exists(exe))
            {
                string dir = Path.GetDirectoryName(exe)!;
                string hit = Accept(dir);
                if (hit.Length > 0) return hit;

                string? cur = dir;
                for (int i = 0; i < 4 && cur is not null; i++)
                {
                    hit = Accept(cur);
                    if (hit.Length > 0) return hit;
                    cur = Path.GetDirectoryName(cur);
                }
            }
        }
        catch { }

        string launcherFolder = IsGlobal(server) ? "SilverPalaceLauncherGlobal" : "SilverPalaceLauncherCN";
        string binding = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            launcherFolder, "game_install_binding.conf.dat");
        try
        {
            if (File.Exists(binding))
            {
                Match m = LauncherPathRegex().Match(File.ReadAllText(binding));
                string hit = m.Success ? Accept(m.Groups[1].Value) : "";
                if (hit.Length > 0) return hit;
            }
        }
        catch { }
        return "";
    }

    private static bool ServerMatches(string gameRoot, string server)
    {
        string sdk = Path.Combine(gameRoot, SdkDataRel);
        if (!Directory.Exists(sdk)) return false;

        string tag = ReadNotifyId(sdk);
        if (tag.Length > 0)
        {
            bool tagCn = tag.Contains("cn", StringComparison.OrdinalIgnoreCase);
            bool tagGlobal = tag.Contains("global", StringComparison.OrdinalIgnoreCase)
                || tag.Contains("glb", StringComparison.OrdinalIgnoreCase)
                || tag.Contains("oversea", StringComparison.OrdinalIgnoreCase);
            return IsGlobal(server)
                ? tagGlobal || (!tagCn && tag.StartsWith("prod_", StringComparison.OrdinalIgnoreCase))
                : tagCn && !tagGlobal;
        }
        bool pathGlobal = gameRoot.Contains("global", StringComparison.OrdinalIgnoreCase);
        return IsGlobal(server) ? pathGlobal : !pathGlobal;
    }

    private static string SdkDataPath(string gameRoot, string server)
    {
        if (string.IsNullOrEmpty(gameRoot) || !ServerMatches(gameRoot, server)) return "";
        string path = Path.Combine(gameRoot, SdkDataRel);
        return Directory.Exists(path) ? path : "";
    }

    private static string Sanitize(string value)
    {
        string s = Regex.Replace((value ?? "").ToLowerInvariant(), "[^a-z0-9-]", "-");
        return s.Trim('-') is { Length: > 0 } t ? t : "default";
    }

    private static string ReadNotifyId(string sdkData)
    {
        byte[] mmkv = ReadMmkv(sdkData);
        return mmkv.Length == 0 ? "" : ReadMmkvString(mmkv, KeyNotifyId);
    }

    private static string ReadAccountId(string sdkData)
    {
        byte[] mmkv = ReadMmkv(sdkData);
        return mmkv.Length == 0 ? "" : ReadMmkvString(mmkv, KeyGameUserId);
    }

    private static string ReadUid(string sdkData)
    {
        byte[] mmkv = ReadMmkv(sdkData);
        if (mmkv.Length == 0) return "";
        string role = ReadMmkvString(mmkv, KeyGameRoleId);
        return role.Length > 0 ? role : ReadMmkvString(mmkv, KeyGameUserId);
    }

    private static byte[] ReadMmkv(string sdkData)
    {
        if (sdkData.Length == 0) return [];
        string path = Path.Combine(sdkData, MmkvName);
        try { return File.Exists(path) ? File.ReadAllBytes(path) : []; }
        catch { return []; }
    }

    private static string ReadMmkvString(byte[] data, string key)
    {
        byte[] keyBytes = Encoding.UTF8.GetBytes(key);
        string result = "";
        int search = 0;
        while (search < data.Length)
        {
            int at = IndexOf(data, keyBytes, search);
            if (at < 0) break;
            search = at + keyBytes.Length;
            int pos = at + keyBytes.Length;
            if (!TryReadVarint(data, ref pos, out ulong valLen)) continue;
            int end = (int)Math.Min((ulong)data.Length, (ulong)pos + valLen);
            if (!TryReadVarint(data, ref pos, out ulong strLen)) continue;
            if (strLen == 0 || strLen > 256 || pos + (int)strLen > end) continue;
            result = Encoding.UTF8.GetString(data, pos, (int)strLen);
        }
        return result;
    }

    private static int IndexOf(byte[] data, byte[] needle, int start)
    {
        for (int i = start; i <= data.Length - needle.Length; i++)
        {
            bool match = true;
            for (int j = 0; j < needle.Length; j++)
            {
                if (data[i + j] != needle[j]) { match = false; break; }
            }
            if (match) return i;
        }
        return -1;
    }

    private static bool TryReadVarint(byte[] data, ref int pos, out ulong value)
    {
        value = 0;
        int shift = 0;
        for (int i = 0; i < 10 && pos < data.Length; i++)
        {
            byte b = data[pos++];
            value |= (ulong)(b & 0x7F) << shift;
            if ((b & 0x80) == 0) return true;
            shift += 7;
        }
        return false;
    }

    private static Dictionary<string, string> CaptureFiles(string directory)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (!Directory.Exists(directory)) return result;
        Capture(directory);
        return result;

        void Capture(string current)
        {
            if ((File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0)
                throw new InvalidOperationException("bad snapshot: reparse point");
            foreach (string path in Directory.GetFiles(current))
            {
                if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
                    throw new InvalidOperationException("bad snapshot: reparse point");
                result[Path.GetRelativePath(directory, path)] = Sha256(path);
            }
            foreach (string child in Directory.GetDirectories(current)) Capture(child);
        }
    }

    private static void CopyFiles(string source, string destination, IEnumerable<string> files)
    {
        foreach (string file in files)
        {
            string target = Path.Combine(destination, file);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(Path.Combine(source, file), target, overwrite: true);
        }
    }

    private static bool Same(Dictionary<string, string> left, Dictionary<string, string> right)
        => left.Count == right.Count && left.All(pair => right.TryGetValue(pair.Key, out string? v) && v == pair.Value);

    private static string Sha256(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        return Convert.ToHexString(SHA256.HashData(stream));
    }

    private static string Fingerprint(Dictionary<string, string> files)
    {
        var text = new StringBuilder();
        foreach (var pair in files.OrderBy(p => p.Key, StringComparer.OrdinalIgnoreCase))
            text.Append(pair.Key).Append(':').Append(pair.Value).Append(';');
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text.ToString())))[..16];
    }

    private static void ReplaceDirectory(string staging, string destination)
    {
        string rollback = destination + ".previous-" + Guid.NewGuid().ToString("N");
        bool existed = Directory.Exists(destination);
        if (existed) Directory.Move(destination, rollback);
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            Directory.Move(staging, destination);
        }
        catch
        {
            if (existed) Directory.Move(rollback, destination);
            throw;
        }
        if (existed)
        {
            try { Directory.Delete(rollback, true); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    private static bool TryLoadSnapshot(string path, out Snapshot? snapshot)
    {
        snapshot = null;
        try
        {
            if (!File.Exists(path)) return false;
            snapshot = JsonSerializer.Deserialize<Snapshot>(File.ReadAllText(path), JsonOptions);
            return snapshot?.Version == 1 && snapshot.Files is not null;
        }
        catch { return false; }
    }

    private static bool IsGameRunning()
    {
        foreach (string name in GameProcessNames)
        {
            Process[] processes = Process.GetProcessesByName(name);
            try { if (processes.Length > 0) return true; }
            finally { foreach (Process process in processes) process.Dispose(); }
        }
        return false;
    }

    private static void EnsureGameClosed(string lang)
    {
        if (IsGameRunning())
            throw new InvalidOperationException(PackLang.Text(lang, "provider.error.gameRunning"));
    }
}
