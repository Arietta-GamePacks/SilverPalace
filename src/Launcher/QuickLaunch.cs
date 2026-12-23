using System.Diagnostics;
using System.IO.MemoryMappedFiles;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SilverPalace.Plugin;

public static class QuickLaunch
{
    private const string KeyB64 = "dnMwVTlKbzFJejNUcEVmblRPUkhtN0Vo";
    private const string IvB64 = "MWFPUkZnNXRDMkFUNU1CTQ==";
    private const string KeyText = "dnMwVTlKbzFJejNUcEVmblRPUkhtN0Vo";
    private const int SectionSize = 0x800;

    public const string EnvCn = "official_cn_release";
    public const string EnvGlobal = "official_global_release";

    public const string ShippingRelPath = @"SilverPalace\Binaries\Win64\SilverPalaceClient-Win64-Shipping.exe";

    private const string ShippingExeName = "SilverPalaceClient-Win64-Shipping.exe";

    public sealed record LaunchResult(bool Ok, int GamePid, string? ErrorSid);

    public static async Task<LaunchResult> StartAsync(
        string gameRoot,
        string env,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(gameRoot))
            return new LaunchResult(false, 0, "provider.error.noGameDir");
        string probe = gameRoot.Trim().Trim('"');
        if (!File.Exists(probe) && !Directory.Exists(probe))
            return new LaunchResult(false, 0, "provider.error.noGameDir");
        string? exe = ResolveShippingExe(probe);
        if (exe is null)
            return new LaunchResult(false, 0, "provider.error.exeMissing");

        string root = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(exe)!, "..", "..", ".."));

        byte[] key = Convert.FromBase64String(KeyB64);
        byte[] iv = Convert.FromBase64String(IvB64);

        string idA = RandomHex(16), idB = RandomHex(16), idC = RandomHex(16);
        string sectionName = $"SilverPalace_{idA}";
        string ticket = $"{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}|{idA}|{idB}|{idC}|{KeyText}";

        MemoryMappedFile? mmf = null;
        for (int attempt = 0; attempt < 16 && mmf is null; attempt++)
        {
            if (attempt > 0)
            {
                idA = RandomHex(16);
                sectionName = $"SilverPalace_{idA}";
                ticket = $"{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}|{idA}|{idB}|{idC}|{KeyText}";
            }
            try
            {
                mmf = MemoryMappedFile.CreateNew(sectionName, SectionSize);
            }
            catch (IOException)
            {

            }
        }
        if (mmf is null)
            return new LaunchResult(false, 0, "provider.error.memName");

        try
        {
            var json = new
            {
                InstallDir = root,
                Ticket = ticket,
                env,
                account = "",
                SubPlatform = "windows_release",
                TrackId = "",
                DeviceUDID = RandomHex(16),
                IpcPipeName = "",
                ClickId = idB,
                heEpicEnv = "",
            };
            byte[] plain = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(json));
            byte[] cipher = EncryptAes(plain, key, iv);
            string payload = Convert.ToBase64String(cipher);
            byte[] payloadBytes = Encoding.ASCII.GetBytes(payload);
            if (payloadBytes.Length > SectionSize)
                return new LaunchResult(false, 0, "provider.error.payload");

            using (var view = mmf.CreateViewAccessor(0, SectionSize))
            {
                view.WriteArray(0, payloadBytes, 0, payloadBytes.Length);
            }

            string keyArg = Convert.ToBase64String(EncryptAes(Encoding.UTF8.GetBytes(sectionName), key, iv));
            string installArg = Path.Combine(root, "SDKGamedata", "Paks");
            var psi = new ProcessStartInfo
            {
                FileName = exe,
                WorkingDirectory = Path.GetDirectoryName(exe)!,
                UseShellExecute = false,
            };
            psi.ArgumentList.Add($"-Key={keyArg}");
            psi.ArgumentList.Add($"-Ticket={Convert.ToBase64String(EncryptAes(Encoding.UTF8.GetBytes(ticket), key, iv))}");
            psi.ArgumentList.Add($"-InstallDir={installArg}");
            psi.ArgumentList.Add($"-ClickId={idB}");

            Process? proc = Process.Start(psi);
            if (proc is null)
                return new LaunchResult(false, 0, "provider.error.launchFailed");

            _ = ReleaseWhenGameSettledAsync(mmf, proc, ct);
            return new LaunchResult(true, proc.Id, null);
        }
        catch
        {
            return new LaunchResult(false, 0, "provider.error.launchFailed");
        }
    }

    private static async Task ReleaseWhenGameSettledAsync(MemoryMappedFile mmf, Process proc, CancellationToken ct)
    {
        try
        {
            using (proc)
            using (var linked = CancellationTokenSource.CreateLinkedTokenSource(ct))
            {
                linked.CancelAfter(TimeSpan.FromSeconds(60));
                try
                {
                    await proc.WaitForExitAsync(linked.Token).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {

                }
            }
        }
        catch
        {

        }
        finally
        {
            mmf.Dispose();
        }
    }

    private static string? ResolveShippingExe(string path)
    {
        try
        {
            string p = path.Trim().Trim('"').TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            if (p.Length == 0)
                return null;
            if (File.Exists(p))
            {

                if (Path.GetFileName(p).Equals(ShippingExeName, StringComparison.OrdinalIgnoreCase))
                    return Path.GetFullPath(p);

                p = Path.GetDirectoryName(p) ?? "";
                if (p.Length == 0)
                    return null;
            }
            if (!Directory.Exists(p))
                return null;

            string direct = Path.Combine(p, ShippingRelPath);
            if (File.Exists(direct))
                return Path.GetFullPath(direct);

            string inDir = Path.Combine(p, ShippingExeName);
            if (File.Exists(inDir))
                return Path.GetFullPath(inDir);

            string? cur = p;
            for (int i = 0; i < 4; i++)
            {
                cur = Path.GetDirectoryName(cur);
                if (string.IsNullOrEmpty(cur))
                    break;
                string up = Path.Combine(cur, ShippingRelPath);
                if (File.Exists(up))
                    return Path.GetFullPath(up);
            }
        }
        catch
        {

        }
        return null;
    }

    private static byte[] EncryptAes(byte[] plain, byte[] key, byte[] iv)
    {
        using var aes = Aes.Create();
        aes.Key = key;
        aes.IV = iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;
        using var enc = aes.CreateEncryptor();
        return enc.TransformFinalBlock(plain, 0, plain.Length);
    }

    private static string RandomHex(int bytes)
        => Convert.ToHexString(RandomNumberGenerator.GetBytes(bytes)).ToLowerInvariant();
}
