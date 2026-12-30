using System;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SilverPalace.Plugin;

internal static class LysCrypto
{

    internal static readonly string[] CnServers =
    [
        "https://launch-server-ob.happyelement.cn",
        "https://launch-server-ob.leyuansu.com",
    ];

    internal static readonly string[] GlServers =
    [
        "https://launch-server-ob.silverpalacegame.com",
        "https://launch-server-ob.elementagames.com",
    ];

    internal static string[] ServersFor(string server)
        => server.Equals("CN", StringComparison.OrdinalIgnoreCase) ? CnServers : GlServers;

    internal const string AppId = "silver";
    internal const string LaunchPlatform = "official";
    internal const string LysService = "launch-server";

    internal const string ApiGetGameDataV7 = "/api/v2/launch/getGameDataV7";
    internal const string ApiGetMainPackageManifestV7 = "/api/v2/launch/getMainPackageManifestV7";
    internal const string ApiGetCurrentVersionV2 = "/api/v2/template/getCurrentVersionV2";
    internal const string ApiLocalizationVersion = "/api/v2/localization/getCurrentVersion";
    internal const string ApiCheckUpdate = "/api/v2/launch/checkUpdate";
    internal const string ApiGetSignedUrl = "/api/cdn/auth/getSignedUrl";
    internal const string ApiGpuCheck = "/api/v2/gpu/check";

    private static readonly byte[] SignKeyBytes = Encoding.ASCII.GetBytes("dnMwVTlKbzFJejNUcEVmblRPUkhtN0Vo");

    private const string ServerPubKeyCipherB64 =
        "U0x0DZaars4PhUrm+q9lnqCa+KuGPi0ThM3JpEi9gKgQnveKSBh5xtFpeVakrj6" +
        "tikGoyRqtR2yeeZoRgUHhmbgJ8Yv6Ccq7Di+kw6kYH8ZzpxZYcYtQIgqCqZF0hHiAn5K" +
        "buOHoifamkiceXgVaMfVr07SywxAjt1x8TBgt7nw=";

    internal const string PubKeyAesKeyB64 = "dnMwVTlKbzFJejNUcEVmblRPUkhtN0Vo";

    internal const string PubKeyAesIvB64 = "MWFPUkZnNXRDMkFUNU1CTQ==";

    internal const string ServerPubKeySpkiB64 =
        "MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEQ8VBykKJbU402qE1GM6+3Z7D4P+PDhuzi9ibuJzpNXCtsThy" +
        "+I4c5DQhzA9OkjWq3QU+4TFoXU3f4lluzsACPg==";

    internal sealed record Context(
        string Server,
        string Env,
        string Region,
        string LaunchVersion,
        string GameVersion,
        string ClientIp,
        string Udid);

    internal sealed class Session
    {
        internal required string ClientPubB64 { get; init; }
        internal required byte[] AesKey { get; init; }

        internal string DecryptResponse(string bodyB64)
        {
            byte[] raw = Convert.FromBase64String(bodyB64);
            if (raw.Length < 28)
            {
                throw new InvalidOperationException("Lys 响应密文长度不足。");
            }

            byte[] nonce12 = raw[..12];
            byte[] tag = raw[^16..];
            byte[] cipher = raw[12..^16];
            byte[] plain = new byte[cipher.Length];
            using (var gcm = new AesGcm(AesKey, 16))
            {
                gcm.Decrypt(nonce12, cipher, tag, plain, associatedData: null);
            }
            return Encoding.UTF8.GetString(plain);
        }
    }

    internal static byte[] BuildGameDataV7Body(Context c) => JsonSerializer.SerializeToUtf8Bytes(new
    {
        appId = AppId,
        baseVersion = c.GameVersion,
        clientIp = c.ClientIp,
        env = c.Env,
        region = c.Region,
        launchPlatform = LaunchPlatform,
    });

    internal static byte[] BuildMainManifestBody(Context c) => Encoding.UTF8.GetBytes(
        "{\n" +
        $"    \"appId\":\"{AppId}\",\n" +
        $"    \"clientIp\":\"{c.ClientIp}\",\n" +
        $"    \"baseVersion\":\"{c.GameVersion}\",\n" +
        $"    \"env\":\"{c.Env}\",\n" +
        $"    \"region\":\"{c.Region}\",\n" +
        $"    \"udid\":\"{c.Udid}\",\n" +
        $"    \"launchPlatform\":\"{LaunchPlatform}\"\n" +
        "}");

    internal static Session PreparePost(HttpRequestMessage request, byte[] plainBody)
    {
        string timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
        string nonce = Guid.NewGuid().ToString("D");

        Session session = CreateSession();
        byte[] encrypted = EncryptBody(plainBody, session, out string clientPubB64);
        string sign = Sign(timestamp, nonce, encrypted);

        request.Headers.TryAddWithoutValidation("Content-Type", "application/json");

        request.Headers.TryAddWithoutValidation("Lys-Client-Pub", clientPubB64);
        request.Headers.TryAddWithoutValidation("Lys-Sign", sign);
        request.Headers.TryAddWithoutValidation("Lys-Timestamp", timestamp);
        request.Headers.TryAddWithoutValidation("Lys-Nonce", nonce);
        request.Headers.TryAddWithoutValidation("Lys-Service", LysService);
        request.Headers.TryAddWithoutValidation("lys-request-base64encoded", "true");

        request.Content = new ByteArrayContent(Encoding.ASCII.GetBytes(Convert.ToBase64String(encrypted)));
        request.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
        return session;
    }

    private static Session CreateSession()
    {
        using var ecdh = ECDiffieHellman.Create(ECCurve.NamedCurves.nistP256);
        using var serverPub = ECDiffieHellman.Create();
        serverPub.ImportSubjectPublicKeyInfo(Convert.FromBase64String(ServerPubKeySpkiB64), out _);
        byte[] shared = ecdh.DeriveRawSecretAgreement(serverPub.PublicKey);
        return new Session
        {
            ClientPubB64 = Convert.ToBase64String(ecdh.PublicKey.ExportSubjectPublicKeyInfo()),
            AesKey = SHA256.HashData(shared),
        };
    }

    private static byte[] EncryptBody(byte[] plain, Session session, out string clientPubB64)
    {
        clientPubB64 = session.ClientPubB64;
        byte[] nonce = RandomNumberGenerator.GetBytes(12);
        byte[] cipher = new byte[plain.Length];
        byte[] tag = new byte[16];
        using (var gcm = new AesGcm(session.AesKey, 16))
        {
            gcm.Encrypt(nonce, plain, cipher, tag, associatedData: null);
        }
        byte[] output = new byte[12 + cipher.Length + 16];
        Buffer.BlockCopy(nonce, 0, output, 0, 12);
        Buffer.BlockCopy(cipher, 0, output, 12, cipher.Length);
        Buffer.BlockCopy(tag, 0, output, 12 + cipher.Length, 16);
        return output;
    }

    private static string Sign(string timestamp, string nonce, byte[] encryptedBody)
    {
        string bodyHashHex = Convert.ToHexString(SHA256.HashData(encryptedBody)).ToLowerInvariant();
        string message = LysService + "\n" + timestamp + "\n" + nonce + "\n" + bodyHashHex;
        using var hmac = new HMACSHA256(SignKeyBytes);
        return Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(message))).ToLowerInvariant();
    }

    internal static string DecryptManifest(string manifestJson)
    {
        string enc = JsonDocument.Parse(manifestJson).RootElement.GetProperty("encryptData").GetString()
            ?? throw new InvalidOperationException("清单缺少 encryptData 字段。");
        byte[] cipher = Convert.FromBase64String(enc);
        byte[] key = Convert.FromBase64String(PubKeyAesKeyB64);
        byte[] iv = Convert.FromBase64String(PubKeyAesIvB64);
        using Aes aes = Aes.Create();
        aes.Key = key;
        aes.IV = iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;
        byte[] plain = aes.CreateDecryptor().TransformFinalBlock(cipher, 0, cipher.Length);
        return Encoding.UTF8.GetString(plain);
    }

    internal static string DecryptServerPubKey()
    {
        byte[] key = Convert.FromBase64String(PubKeyAesKeyB64);
        byte[] iv = Convert.FromBase64String(PubKeyAesIvB64);
        byte[] cipher = Convert.FromBase64String(ServerPubKeyCipherB64);
        using Aes aes = Aes.Create();
        aes.Key = key;
        aes.IV = iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;
        byte[] plain = aes.CreateDecryptor().TransformFinalBlock(cipher, 0, cipher.Length);

        return Encoding.UTF8.GetString(plain);
    }

    internal static ECDsa LoadServerVerifyKey()
    {
        var ecdsa = ECDsa.Create();
        ecdsa.ImportSubjectPublicKeyInfo(Convert.FromBase64String(ServerPubKeySpkiB64), out _);
        return ecdsa;
    }
}
