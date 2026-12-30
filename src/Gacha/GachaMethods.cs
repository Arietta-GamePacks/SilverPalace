using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace SilverPalace.Plugin;

public static partial class GachaMethods
{
    public const int PoolLimitedChar = 2001;
    public const int PoolLimitedWeapon = 3001;
    public const int PoolStandardChar = 1001;
    public const int PoolStandardWeapon = 1002;
    public const int PoolDebut = 4001;

    private const string SdkAuthorizeUrl = "https://loginapi.leyuansu.com/v3/api/v3/passport/authorize";
    private const string SdkDcAppId = "silver_pccn_prod";
    private const string CnGachaHost = "pd-release-cn-gacha.happyelement.com.cn";
    private const string GachaListPath = "/server/index.php/gacha/get_list";
    private const string SdkServerPublicKey =
        "MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEkd8yy112w3su3dipez5r14KmsZ1U7Yz4lWB6KOwQgbS" +
        "g5i2/c6c1qwPaVvNngZq5TNw6itYAlIn7U5MrLcT5GQ==";
    private const string GachaSigningKey = "x8flJNZFMnUbEoJtueR2cyr0ytNEfs7h";
    private const int MaxPages = 1000;

    private static readonly HttpClient Http = new(new HttpClientHandler { AllowAutoRedirect = false })
    {
        Timeout = TimeSpan.FromSeconds(30),
    };

    private static readonly HashSet<string> OfficialGachaHosts = new(StringComparer.OrdinalIgnoreCase)
    {
        "pd-release-cn-gacha.happyelement.com.cn",
        "pd-release-asia-gacha.silverpalacegame.com",
        "pd-release-na-gacha.silverpalacegame.com",
        "pd-release-eu-gacha.silverpalacegame.com",
        "pd-release-hmt-gacha.silverpalacegame.com",
    };

    [GeneratedRegex(@"GACHA_ACCESS_TOKEN\s*=\s*[""']([^""']*)[""']")]
    private static partial Regex TokenRegex();

    [GeneratedRegex(@"[?&]pool_id=(\d+)")]
    private static partial Regex PoolIdRegex();

    [GeneratedRegex(@"[?&]role_id=([^&""'\s]+)")]
    private static partial Regex RoleIdRegex();

    [GeneratedRegex(@"[?&]user_id=([^&""'\s]+)")]
    private static partial Regex UserIdRegex();

    public sealed class LoginSession
    {
        public required string ServerId { get; init; }
        public required string RoleId { get; init; }
        public required string UserId { get; init; }
        public required string ChannelName { get; init; }
        public required string GameVersion { get; init; }
        public required string Nickname { get; init; }
        public required string Udid { get; init; }
        public required string ChannelToken { get; set; }
        public required string HeiToken { get; set; }

        public void Wipe()
        {
            ChannelToken = "";
            HeiToken = "";
        }
    }

    public sealed record GachaRecord(string Date, string ItemTypeName, string ItemName, int Level, string PoolTypeName);
    public sealed record GachaPage(IReadOnlyList<GachaRecord> Records, int TotalPage, string NextCursor);
    public sealed record RawPoolRow(string PoolId, string PoolName, string Name, string ItemType, string Time, int Level);
    public sealed record PoolError(string PoolId, string Message, bool Fatal);
    public sealed record SyncResult(string Uid, string Nickname, List<RawPoolRow> Rows, List<PoolError> Errors);

    public sealed class GachaApiException : Exception
    {
        public string Code { get; }
        public bool Fatal { get; }

        public GachaApiException(string message, string code = "api", bool fatal = false) : base(message)
        {
            Code = code;
            Fatal = fatal;
        }
    }

    private static int ReadVarint(byte[] data, int start, out int next)
    {
        int position = start;
        int result = 0;
        int shift = 0;
        while (position < data.Length)
        {
            byte b = data[position++];
            result |= (b & 0x7F) << shift;
            shift += 7;
            if (b < 0x80)
            {
                next = position;
                return result;
            }
            if (shift > 49) break;
        }
        next = position;
        return result;
    }

    private static Dictionary<string, byte[]> ParseHeKv(byte[] kv, byte[] crc)
    {
        var items = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        if (kv.Length < 8 || crc.Length < 8) return items;
        int version = BitConverter.ToInt32(crc, 4);
        int size;
        if (version >= 4 && crc.Length >= 36)
        {
            int sizeA = BitConverter.ToInt32(crc, 28);
            int sizeB = BitConverter.ToInt32(crc, 32);
            size = sizeA > 0 && 4 + sizeA <= kv.Length ? sizeA : sizeB;
        }
        else
        {
            size = BitConverter.ToInt32(kv, 0);
        }
        if (size <= 0) size = kv.Length - 4;
        int end = Math.Min(kv.Length, 4 + size);
        int pos = 4;
        ReadVarint(kv, pos, out pos);
        while (pos < end)
        {
            int keyLen = ReadVarint(kv, pos, out pos);
            if (keyLen <= 0 || keyLen > 300 || pos + keyLen > end) break;
            string key = Encoding.UTF8.GetString(kv, pos, keyLen);
            pos += keyLen;
            int valLen = ReadVarint(kv, pos, out pos);
            if (valLen < 0 || pos + valLen > end) break;
            items[key] = kv.AsSpan(pos, valLen).ToArray();
            pos += valLen;
        }
        return items;
    }

    private static string KvString(byte[]? value)
    {
        if (value is null || value.Length == 0) return "";
        int len = ReadVarint(value, 0, out int pos);
        if (len <= 0 || pos + len > value.Length) return "";
        return Encoding.UTF8.GetString(value, pos, len);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct DataBlob
    {
        public uint cbData;
        public IntPtr pbData;
    }

    [DllImport("crypt32.dll", SetLastError = true)]
    private static extern bool CryptUnprotectData(ref DataBlob inBlob, IntPtr description, IntPtr entropy,
        IntPtr reserved, IntPtr prompt, uint flags, out DataBlob outBlob);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr LocalFree(IntPtr hMem);

    private static byte[] UnprotectDpapi(byte[] blob)
    {
        byte[] buffer = (byte[])blob.Clone();
        var incoming = new DataBlob { cbData = (uint)buffer.Length };
        var gc = GCHandle.Alloc(buffer, GCHandleType.Pinned);
        try
        {
            incoming.pbData = gc.AddrOfPinnedObject();
            if (!CryptUnprotectData(ref incoming, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, 0, out var outgoing))
            {
                throw new GachaApiException("读取本地登录态失败（DPAPI 解密失败）。", "decrypt", true);
            }
            try
            {
                byte[] plain = new byte[outgoing.cbData];
                Marshal.Copy(outgoing.pbData, plain, 0, plain.Length);
                return plain;
            }
            finally
            {
                if (outgoing.pbData != IntPtr.Zero) LocalFree(outgoing.pbData);
            }
        }
        finally
        {
            gc.Free();
        }
    }

    private static Dictionary<string, object?> DecryptSessionValue(string dataDir, string base64Value)
    {
        string keyPath = Path.Combine(dataDir, ".kv_mk.bin");
        if (!File.Exists(keyPath))
            throw new GachaApiException("找不到 .kv_mk.bin，请先启动《白银之城》并登录一次。", "no_key", true);
        try
        {

        string hex = Convert.ToHexString(SHA256.HashData(UnprotectDpapi(File.ReadAllBytes(keyPath))))
            .ToLowerInvariant();
        byte[] key = Encoding.ASCII.GetBytes(hex.AsSpan(0, 24).ToArray());
        byte[] iv = Encoding.ASCII.GetBytes(hex.AsSpan(24, 16).ToArray());
            byte[] cipherText = Convert.FromBase64String(base64Value);
            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            using var decryptor = aes.CreateDecryptor();
            byte[] plain = decryptor.TransformFinalBlock(cipherText, 0, cipherText.Length);
            using var doc = JsonDocument.Parse(plain);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                throw new InvalidDataException("session is not an object");
            var map = new Dictionary<string, object?>(StringComparer.Ordinal);
            foreach (var prop in doc.RootElement.EnumerateObject())
            {
                map[prop.Name] = prop.Value.ValueKind == JsonValueKind.String
                    ? prop.Value.GetString()
                    : prop.Value.ToString();
            }
            return map;
        }
        catch (GachaApiException)
        {
            throw;
        }
        catch
        {
            throw new GachaApiException("读取本地登录态失败（可能登录数据损坏或已过期）。", "decrypt", true);
        }
    }

    private static string ReadDeviceUdid()
    {
        (RegistryHive Hive, string Path)[] keys =
        [
            (RegistryHive.LocalMachine, @"Software\Happyelements\SilverPalaceLauncherCN"),
            (RegistryHive.LocalMachine, @"Software\WOW6432Node\Happyelements\SilverPalaceLauncherCN"),
            (RegistryHive.CurrentUser, @"Software\Happyelements\SilverPalaceLauncherCN"),
        ];
        foreach (var (hive, path) in keys)
        {
            try
            {
                using var baseKey = RegistryKey.OpenBaseKey(hive, RegistryView.Default);
                using var key = baseKey.OpenSubKey(path);
                string? value = key?.GetValue("DeviceUDID")?.ToString()?.Trim();
                if (!string.IsNullOrEmpty(value)) return value;
            }
            catch { }
        }
        return "";
    }

    private static IEnumerable<string> CandidateRoots()
    {
        var roots = new List<string>();
        string env = Environment.GetEnvironmentVariable("SILVER_PALACE_GAME")?.Trim().Trim('"') ?? "";
        if (env.Length > 0) roots.Add(env);

        try
        {
            string resolved = GameAccountStore.ResolveGameRoot("CN");
            if (resolved.Length > 0) roots.Add(resolved);
        }
        catch { }

        string binding = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SilverPalaceLauncherCN", "game_install_binding.conf.dat");
        try
        {
            if (File.Exists(binding))
            {
                string firstLine = File.ReadAllLines(binding)[0];
                using var doc = JsonDocument.Parse(firstLine);
                var items = doc.RootElement.ValueKind == JsonValueKind.Array
                    ? doc.RootElement.EnumerateArray().ToList()
                    : [doc.RootElement];
                foreach (var item in items)
                {
                    if (item.ValueKind != JsonValueKind.Object) continue;
                    foreach (string name in new[] { "SilverPalacerPath", "gamePath", "path" })
                    {
                        if (item.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String
                            && !string.IsNullOrWhiteSpace(v.GetString()))
                        {
                            roots.Add(v.GetString()!.Trim().Trim('"'));
                        }
                    }
                }
            }
        }
        catch { }

        foreach (string drive in new[] { "C:/", "D:/", "E:/" })
        {
            roots.Add(drive + "SilverPalaceLauncherCN/Silver Palace");
            roots.Add(drive + "Silver Palace");
        }
        return roots;
    }

    private static string? FindDataDir(string root)
    {
        var bases = new List<string> { root };
        string leaf = Path.GetFileName(root.TrimEnd('/', '\\'));
        if (leaf.Equals("Paks", StringComparison.OrdinalIgnoreCase)
            || leaf.Equals("Content", StringComparison.OrdinalIgnoreCase))
        {
            string cur = Path.GetDirectoryName(root.TrimEnd('/', '\\')) ?? "";
            for (int i = 0; i < 3 && cur.Length > 0; i++)
            {
                bases.Add(cur);
                cur = Path.GetDirectoryName(cur) ?? "";
            }
        }
        bases.Add(Path.Combine(root, "SilverPalace"));
        bases.Add(Path.Combine(root, "Silver Palace"));

        foreach (string baseDir in bases)
        {
            foreach (string rel in new[] { @"Saved\HeSDK\Data", @"Saved\HeSDKGlobal\Data" })
            {
                string dir = Path.Combine(baseDir, rel);
                if (File.Exists(Path.Combine(dir, "HeSDK")) && File.Exists(Path.Combine(dir, "HeSDK.crc")))
                    return dir;
            }
        }
        return null;
    }

    public static LoginSession LoadSession()
    {
        string? dataDir = null;
        foreach (string root in CandidateRoots())
        {
            try
            {
                dataDir = FindDataDir(root);
            }
            catch { continue; }
            if (dataDir is not null) break;
        }
        if (dataDir is null)
            throw new GachaApiException("未找到《白银之城》国服客户端或游戏登录数据。请先启动游戏并登录一次。", "not_found", true);

        byte[] kv, crc;
        try
        {
            kv = File.ReadAllBytes(Path.Combine(dataDir, "HeSDK"));
            crc = File.ReadAllBytes(Path.Combine(dataDir, "HeSDK.crc"));
        }
        catch
        {
            throw new GachaApiException("读取本地登录态失败（可能登录数据损坏或已过期）。", "read", true);
        }
        var items = ParseHeKv(kv, crc);
        if (!items.TryGetValue("HeSDKAccount.HeSDKUserInfo_onekey", out var oneKey) || oneKey.Length == 0)
            throw new GachaApiException("本地没有 HeSDK 登录会话，请先启动游戏并登录一次。", "no_login", true);

        string tokenText = KvString(oneKey);
        if (tokenText.Length == 0)
            throw new GachaApiException("本地登录会话缺少令牌，请重新启动游戏登录。", "no_login", true);
        var user = DecryptSessionValue(dataDir, tokenText);
        string channelToken = user.TryGetValue("ChannelToken", out var ct) ? ct as string ?? "" : "";
        string heiToken = user.TryGetValue("HeiToken", out var ht) ? ht as string ?? "" : "";
        if (channelToken.Length == 0 || heiToken.Length == 0)
            throw new GachaApiException("本地登录会话缺少令牌，请重新启动游戏登录。", "no_login", true);

        string udid = ReadDeviceUdid();
        if (udid.Length == 0)
            throw new GachaApiException("读不到启动器的 DeviceUDID（注册表 SilverPalaceLauncherCN）。", "no_device", true);

        string serverId = KvString(items.GetValueOrDefault("HeSDKUserInfo.HeSDKGameServerId"));
        if (serverId.Length == 0 && user.TryGetValue("ServerId", out var sid)) serverId = sid as string ?? "";
        string roleId = KvString(items.GetValueOrDefault("HeSDKUserInfo.HeSDKGameRoleId"));
        string userId = KvString(items.GetValueOrDefault("HeSDKUserInfo.HeSDKGameUserId"));
        if (userId.Length == 0 && user.TryGetValue("SdkUid", out var sdkUid)) userId = sdkUid as string ?? "";
        if (serverId.Length == 0 || roleId.Length == 0 || userId.Length == 0)
            throw new GachaApiException("本地登录数据里缺少角色/区服信息，请进入游戏后再试。", "no_role", true);

        string channelName = user.TryGetValue("ChannelName", out var ch) ? ch as string ?? "" : "";
        string version = KvString(items.GetValueOrDefault("HeSDKMetaInfo.LastVersion"));
        string nickname = user.TryGetValue("Nickname", out var nick) ? nick as string ?? "" : "";

        return new LoginSession
        {
            ServerId = serverId,
            RoleId = roleId,
            UserId = userId,
            ChannelName = channelName.Length > 0 ? channelName : "mobile",
            GameVersion = version.Length > 0 ? version : "1.0.0.0",
            Nickname = nickname,
            Udid = udid,
            ChannelToken = channelToken,
            HeiToken = heiToken,
        };
    }

    private static string RandomHex(int bytes) => Convert.ToHexString(RandomNumberGenerator.GetBytes(bytes)).ToLowerInvariant();

    private static (string Payload, Dictionary<string, string> Headers, byte[] Key) BuildAuthorizeRequest(LoginSession session)
    {
        using var ephemeral = ECDiffieHellman.Create(ECCurve.NamedCurves.nistP256);
        byte[] publicRaw = ephemeral.PublicKey.ExportSubjectPublicKeyInfo();
        byte[] serverDer = Convert.FromBase64String(SdkServerPublicKey);
        using var serverKey = ECDiffieHellman.Create(ECCurve.NamedCurves.nistP256);
        serverKey.ImportSubjectPublicKeyInfo(serverDer, out _);

        byte[] shared = ephemeral.DeriveRawSecretAgreement(serverKey.PublicKey);
        byte[] key = SHA256.HashData(shared);

        string body = JsonSerializer.Serialize(new
        {
            channelToken = session.ChannelToken,
            heiToken = session.HeiToken,
            udid = session.Udid,
            channelName = string.IsNullOrEmpty(session.ChannelName) ? "email" : session.ChannelName,
        });
        byte[] nonce = RandomNumberGenerator.GetBytes(12);
        byte[] plain = Encoding.UTF8.GetBytes(body);
        byte[] cipher = new byte[plain.Length];
        byte[] tag = new byte[16];
        using (var gcm = new AesGcm(key, 16))
        {
            gcm.Encrypt(nonce, plain, cipher, tag);
        }
        byte[] combined = new byte[nonce.Length + cipher.Length + tag.Length];
        Buffer.BlockCopy(nonce, 0, combined, 0, nonce.Length);
        Buffer.BlockCopy(cipher, 0, combined, nonce.Length, cipher.Length);
        Buffer.BlockCopy(tag, 0, combined, nonce.Length + cipher.Length, tag.Length);

        string channel = string.IsNullOrEmpty(session.ChannelName) ? "mobile" : session.ChannelName;
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["Content-Type"] = "application/json",
            ["Accept"] = "application/json",
            ["Lys-Service"] = "app",
            ["Lys-Client-Pub"] = Convert.ToBase64String(publicRaw),
            ["lys-request-base64encoded"] = "true",
            ["sdk-udid"] = session.Udid,
            ["sdk-appid"] = "silver",
            ["sdk-channelname"] = channel,
            ["sdk-gameversion"] = session.GameVersion,
            ["sdk-platform"] = "windows",
            ["Lys-TraceId"] = RandomHex(16),
            ["Lys-DcAppId"] = SdkDcAppId,
            ["Lys-SessionId"] = RandomHex(16).ToUpperInvariant(),
            ["Lys-PageSource"] = "login",
        };
        return (Convert.ToBase64String(combined), headers, key);
    }

    private static async Task<string> AuthorizeAsync(LoginSession session, CancellationToken ct)
    {
        var (payload, headers, key) = BuildAuthorizeRequest(session);
        using var req = new HttpRequestMessage(HttpMethod.Post, SdkAuthorizeUrl)
        {
            Content = new StringContent(payload, Encoding.ASCII, "application/json"),
        };
        foreach (var (name, value) in headers)
        {
            req.Headers.TryAddWithoutValidation(name, value);
        }
        HttpResponseMessage resp;
        try
        {
            resp = await Http.SendAsync(req, ct).ConfigureAwait(false);
        }
        catch (HttpRequestException)
        {
            throw new GachaApiException("无法连接 HeSDK 登录服务，请检查网络连接。", "network");
        }
        using (resp)
        {
            string body = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
            JsonDocument outer;
            try { outer = JsonDocument.Parse(body); }
            catch { throw new GachaApiException($"HeSDK 返回异常（HTTP {(int)resp.StatusCode}），请稍后重试。", "api"); }
            using (outer)
            {
                if (outer.RootElement.ValueKind != JsonValueKind.Object
                    || !outer.RootElement.TryGetProperty("code", out var code)
                    || !code.TryGetInt32(out int codeNum) || codeNum != 0)
                {
                    throw new GachaApiException("登录态验证失败，请重新启动游戏并登录后再试。", "auth", true);
                }
                string data = outer.RootElement.TryGetProperty("data", out var d)
                    && d.ValueKind == JsonValueKind.String ? d.GetString() ?? "" : "";
                try
                {
                    byte[] raw = Convert.FromBase64String(data);
                    if (raw.Length < 28) throw new InvalidDataException("response too short");
                    byte[] plain = new byte[raw.Length - 12 - 16];
                    using (var gcm = new AesGcm(key, 16))
                    {
                        gcm.Decrypt(raw.AsSpan(0, 12).ToArray(),
                            raw.AsSpan(12, plain.Length).ToArray(),
                            raw.AsSpan(raw.Length - 16, 16).ToArray(),
                            plain);
                    }
                    using var inner = JsonDocument.Parse(plain);
                    string ticket = inner.RootElement.TryGetProperty("ticket", out var t)
                        && t.ValueKind == JsonValueKind.String ? t.GetString() ?? "" : "";
                    if (ticket.Length == 0) throw new InvalidDataException("empty ticket");
                    return ticket;
                }
                catch (GachaApiException) { throw; }
                catch
                {
                    throw new GachaApiException("无法解密 HeSDK 登录响应，请稍后重试。", "api");
                }
            }
        }
    }

    private static string BuildRedirectUrl(LoginSession session, string ticket, int poolId, long timestamp)
    {

        var pairs = new (string Name, string Value)[]
        {
            ("inapp", "1"),
            ("lang", "c_zh"),
            ("packtype", "release"),
            ("pool_id", poolId.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("region", "cn"),
            ("role_id", session.RoleId),
            ("ticket", ticket),
            ("timeoffset", "28800"),
            ("timestamp", timestamp.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("udid", session.Udid),
            ("user_id", session.UserId),
            ("world_id", session.ServerId),
        };
        string formatted = string.Join("&", pairs.Select(p => $"{p.Name}={Quote(p.Value)}"));
        string sign = Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(formatted + GachaSigningKey)))
            .ToLowerInvariant();
        return $"https://{CnGachaHost}/gacha/redirect?{formatted}&sign={sign}";
    }

    private static string Quote(string value)
    {
        var sb = new StringBuilder(value.Length);
        foreach (byte b in Encoding.UTF8.GetBytes(value))
        {
            bool unreserved = (b >= (byte)'A' && b <= (byte)'Z')
                || (b >= (byte)'a' && b <= (byte)'z')
                || (b >= (byte)'0' && b <= (byte)'9')
                || b is (byte)'-' or (byte)'_' or (byte)'.' or (byte)'~';
            if (unreserved) sb.Append((char)b);
            else sb.Append('%').Append(b.ToString("X2", System.Globalization.CultureInfo.InvariantCulture));
        }
        return sb.ToString();
    }

    public static Uri ValidateRedirectUrl(string redirectUrl)
    {
        if (!Uri.TryCreate(redirectUrl, UriKind.Absolute, out var uri) || uri.Scheme != "https")
            throw new ProviderFailure(ProviderFailure.InvalidRequest, "链接格式不正确");
        string host = uri.Host;
        if (!OfficialGachaHosts.Contains(host))
            throw new ProviderFailure(ProviderFailure.InvalidRequest, "不是官方破幕记录链接");
        if (!uri.AbsolutePath.EndsWith("/gacha/redirect", StringComparison.OrdinalIgnoreCase))
            throw new ProviderFailure(ProviderFailure.InvalidRequest, "不是破幕记录跳转链接");
        return uri;
    }

    public static async Task<string> ExchangeTokenAsync(string redirectUrl, CancellationToken ct)
    {
        var uri = ValidateRedirectUrl(redirectUrl);
        using var req = new HttpRequestMessage(HttpMethod.Get, uri);
        using var resp = await Http.SendAsync(req, ct).ConfigureAwait(false);
        string body = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
        string contentType = resp.Content.Headers.ContentType?.MediaType ?? "";
        if (contentType.StartsWith("application/json", StringComparison.OrdinalIgnoreCase))
            throw new ProviderFailure(ProviderFailure.Credential, "破幕记录服务返回错误，请重新登录游戏后再试。");
        var m = TokenRegex().Match(body);
        string token = m.Success ? m.Groups[1].Value : "";
        if (token.Length == 0)
            throw new ProviderFailure(ProviderFailure.Credential, "链接已失效（ticket 被使用或超时），请重新截获");
        return token;
    }

    private static async Task<string> GetPoolTokenAsync(LoginSession session, string ticket, int poolId, CancellationToken ct)
    {
        string url = BuildRedirectUrl(session, ticket, poolId, DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        using var req = new HttpRequestMessage(HttpMethod.Get, url);
        HttpResponseMessage resp;
        try
        {
            resp = await Http.SendAsync(req, ct).ConfigureAwait(false);
        }
        catch (HttpRequestException)
        {
            throw new GachaApiException("无法连接破幕记录服务，请检查网络连接。", "network");
        }
        using (resp)
        {
            string body = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
            string contentType = resp.Content.Headers.ContentType?.MediaType ?? "";
            if (contentType.StartsWith("application/json", StringComparison.OrdinalIgnoreCase))
                throw new GachaApiException("破幕记录服务返回错误，请重新启动游戏登录后再试。", "auth", true);
            var m = TokenRegex().Match(body);
            string token = m.Success ? m.Groups[1].Value : "";
            if (token.Length == 0)
                throw new GachaApiException("获取破幕记录令牌失败，请在游戏内打开一次「破幕记录」后重试。", "auth", true);
            return token;
        }
    }

    public static async Task<GachaPage> GetListAsync(string baseUrl, string token, int page, string cursor,
        CancellationToken ct, string lang = "c_zh")
    {
        string url = $"{baseUrl.TrimEnd('/')}{GachaListPath}?page={page}&cursor={Uri.EscapeDataString(cursor)}&t={DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}";
        for (int attempt = 0; attempt < 5; attempt++)
        {
            ct.ThrowIfCancellationRequested();
            if (attempt == 0)
            {
                await Task.Delay(Random.Shared.Next(200, 350), ct).ConfigureAwait(false);
            }
            using var req = new HttpRequestMessage(HttpMethod.Get, url);
            req.Headers.TryAddWithoutValidation("Authorization", $"Bearer {token}");
            req.Headers.TryAddWithoutValidation("Accept", "application/json");
            req.Headers.TryAddWithoutValidation("Referer", $"{baseUrl.TrimEnd('/')}/{lang}/gacha");
            req.Headers.TryAddWithoutValidation("User-Agent",
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 Chrome/131.0 Safari/537.36");
            HttpResponseMessage resp;
            try
            {
                resp = await Http.SendAsync(req, ct).ConfigureAwait(false);
            }
            catch (HttpRequestException)
            {
                throw new GachaApiException("拉取破幕记录失败，请检查网络连接。", "network");
            }
            string body;
            int status;
            double? retryAfterMs = null;
            using (resp)
            {
                status = (int)resp.StatusCode;

                if (resp.Headers.RetryAfter?.Delta is { } delta)
                {
                    retryAfterMs = delta.TotalMilliseconds;
                }
                else if (resp.Headers.TryGetValues("Retry-After", out var vals))
                {
                    string? raw = vals.FirstOrDefault();
                    if (double.TryParse(raw, System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture, out double seconds))
                        retryAfterMs = seconds * 1000;
                }
                body = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
            }
            JsonDocument? doc = null;
            try { doc = JsonDocument.Parse(body); } catch { }
            using (doc)
            {
                bool busy = status == 429
                    || (doc is not null && doc.RootElement.ValueKind == JsonValueKind.Object
                        && (GetCode(doc.RootElement) == -7429
                            || string.Equals(GetDesc(doc.RootElement), "network_busy", StringComparison.OrdinalIgnoreCase)));
                if (busy)
                {
                    if (attempt < 4)
                    {
                        int delay = Math.Min(1500 * (1 << attempt) + Random.Shared.Next(0, 350), 30000);
                        if (retryAfterMs is not null)
                            delay = Math.Max(delay, (int)Math.Clamp(retryAfterMs.Value, 0, 30000));
                        await Task.Delay(delay, ct).ConfigureAwait(false);
                        continue;
                    }
                    throw new GachaApiException("破幕记录服务繁忙，请稍后再试。", "busy");
                }
                if (doc is null || doc.RootElement.ValueKind != JsonValueKind.Object)
                    throw new GachaApiException($"破幕记录接口返回异常（HTTP {status}），请稍后重试。", "api");
                var root = doc.RootElement;
                int code = GetCode(root);
                if (code != 0)
                    throw new GachaApiException($"破幕记录读取失败：{GetDesc(root)}", "api");
                if (!root.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Object
                    || !data.TryGetProperty("log_data", out var list) || list.ValueKind != JsonValueKind.Array)
                    throw new GachaApiException("记录分页格式异常，请稍后重试。", "api");
                var records = new List<GachaRecord>();
                foreach (var e in list.EnumerateArray())
                {
                    if (e.ValueKind != JsonValueKind.Object || !e.TryGetProperty("level", out var lv)
                        || !lv.TryGetInt32(out int level) || !GachaData.IsValidLevel(level))
                        throw new GachaApiException("官方记录星级异常，请稍后重试。", "api");
                    records.Add(new GachaRecord(
                        StrField(e, "date"),
                        StrField(e, "item_type_name"),
                        StrField(e, "item_name"),
                        level,
                        StrField(e, "pool_type_name")));
                }
                return new GachaPage(
                    records,
                    data.TryGetProperty("total_page", out var tp) && tp.TryGetInt32(out int t) ? t : 0,
                    data.TryGetProperty("next_cursor", out var nc)
                        ? (nc.ValueKind == JsonValueKind.String ? nc.GetString() ?? "" : nc.ToString()) : "");
            }
        }
        throw new GachaApiException("破幕记录服务繁忙，请稍后再试。", "busy");
    }

    private static string StrField(JsonElement obj, string name)
        => obj.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String
            ? v.GetString() ?? "" : "";

    private static int GetCode(JsonElement root)
        => root.TryGetProperty("code", out var c) && c.TryGetInt32(out int n) ? n : 0;

    private static string GetDesc(JsonElement root)
        => root.TryGetProperty("desc", out var d) ? d.GetString() ?? ""
            : root.TryGetProperty("message", out var m) ? m.GetString() ?? "" : "";

    private static async Task<List<RawPoolRow>> FetchPoolAsync(LoginSession session, int poolId,
        string token, CancellationToken ct, string? host = null, string? lang = null)
    {
        var rows = new List<RawPoolRow>();
        var seenCursors = new HashSet<string>(StringComparer.Ordinal);
        string poolIdText = poolId.ToString(System.Globalization.CultureInfo.InvariantCulture);
        string baseUrl = $"https://{host ?? CnGachaHost}";
        string refererLang = string.IsNullOrWhiteSpace(lang) ? "c_zh" : lang!;
        DateTimeOffset? previous = null;
        int page = 1;
        string cursor = "";
        while (true)
        {
            GachaPage result = await GetListAsync(baseUrl, token, page, cursor, ct, refererLang)
                .ConfigureAwait(false);
            if (result.Records.Count == 0 && (page > 1 || result.NextCursor.Length > 0))
                throw new GachaApiException("破幕记录分页意外中断，请稍后重试。", "api");
            foreach (var r in result.Records)
            {
                DateTimeOffset instant = GachaData.ParseTime(r.Date);
                if (previous is not null && instant > previous.Value)
                    throw new GachaApiException("官方记录时间顺序异常，请稍后重试。", "api");
                previous = instant;
                rows.Add(new RawPoolRow(poolIdText, r.PoolTypeName, r.ItemName, r.ItemTypeName,
                    instant.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture), r.Level));
            }
            string next = result.NextCursor;
            if (string.IsNullOrEmpty(next)) break;
            if (!seenCursors.Add(next))
                throw new GachaApiException("破幕记录分页游标重复，请稍后重试。", "api");
            cursor = next;
            page++;
            if (page > MaxPages)
                throw new GachaApiException("破幕记录页数异常，请稍后重试。", "api");
            await Task.Delay(50, ct).ConfigureAwait(false);
        }
        rows.Reverse();
        return rows;
    }

    public static async Task<SyncResult> SyncAllAsync(LoginSession session, CancellationToken ct)
    {
        try
        {
            var byPool = new Dictionary<string, List<RawPoolRow>>(StringComparer.Ordinal);
            var errors = new List<PoolError>();
            foreach (int poolId in GachaData.PoolOrder)
            {
                ct.ThrowIfCancellationRequested();
                string name = GachaData.PoolName(poolId);
                try
                {
                    string ticket = await AuthorizeAsync(session, ct).ConfigureAwait(false);
                    string token = await GetPoolTokenAsync(session, ticket, poolId, ct).ConfigureAwait(false);
                    byPool[poolId.ToString(System.Globalization.CultureInfo.InvariantCulture)] =
                        await FetchPoolAsync(session, poolId, token, ct).ConfigureAwait(false);
                }
                catch (GachaApiException ex)
                {
                    errors.Add(new PoolError(poolId.ToString(System.Globalization.CultureInfo.InvariantCulture),
                        $"{name}：{ex.Message}", ex.Fatal));
                    if (ex.Fatal) break;
                }
            }
            var combined = new List<RawPoolRow>();
            foreach (int poolId in GachaData.PoolOrder)
            {
                string key = poolId.ToString(System.Globalization.CultureInfo.InvariantCulture);
                if (byPool.TryGetValue(key, out var rows)) combined.AddRange(rows);
            }
            return new SyncResult(session.RoleId, session.Nickname, combined, errors);
        }
        finally
        {
            session.Wipe();
        }
    }

    public static async Task<SyncResult> FetchPastedAsync(string redirectUrl, CancellationToken ct)
    {
        var uri = ValidateRedirectUrl(redirectUrl);
        var m = PoolIdRegex().Match(redirectUrl);
        int poolId = m.Success && int.TryParse(m.Groups[1].Value, out int p) ? p : 0;
        if (!GachaData.IsKnownPool(poolId))
            throw new ProviderFailure(ProviderFailure.InvalidRequest, "链接中的卡池不受支持，请确认复制了完整的破幕记录链接。");
        string token = await ExchangeTokenAsync(redirectUrl, ct).ConfigureAwait(false);
        string role = Uri.UnescapeDataString(RoleIdRegex().Match(redirectUrl).Groups[1].Value);
        string user = Uri.UnescapeDataString(UserIdRegex().Match(redirectUrl).Groups[1].Value);
        string lang = QueryParam(uri, "lang");
        var rows = await FetchPoolAsync(new LoginSession
        {
            ServerId = "", RoleId = role, UserId = user, ChannelName = "", GameVersion = "",
            Nickname = "", Udid = "", ChannelToken = "", HeiToken = "",
        }, poolId, token, ct, uri.Host, lang).ConfigureAwait(false);
        return new SyncResult(role, "", rows, []);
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

    private static string QueryParam(Uri uri, string key)
    {
        foreach (string part in uri.Query.TrimStart('?').Split('&'))
        {
            int eq = part.IndexOf('=');
            if (eq <= 0) continue;
            if (part[..eq] == key) return Uri.UnescapeDataString(part[(eq + 1)..]);
        }
        return "";
    }
}
