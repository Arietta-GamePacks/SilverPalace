using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace SilverPalace.Plugin;

internal static class CSharpProvider
{
    private const string PackId = "silver-palace";
    private const string PackVersion = "1.0.0";

    private static readonly HashSet<string> OwnedMethods = new(StringComparer.Ordinal)
    {
        "ping",
        "launch",
        "accounts",
        "account-save",
        "account-switch",
        "notice",
        "gacha-model",
        "gacha-export",
        "gacha-import",
        "gacha-url",
        "update",

        "update-run",
        "predownload-run",
        "repair-run",
    };

    internal static IReadOnlySet<string> HandledMethods => OwnedMethods;

    internal static async Task<string> InvokeAsync(string method, string paramsJson, CancellationToken ct)
    {
        try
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
            p["pack_id"] = PackId;

            object? result = method switch
            {
                "ping" => Ping(),
                "launch" => await Launch(p, ct).ConfigureAwait(false),
                "accounts" => Accounts(p),
                "account-save" => SaveAccount(p),
                "account-switch" => SwitchAccount(p),
                "notice" => await NoticeMethods.Notice(p, ct).ConfigureAwait(false),
                "gacha-model" => await GachaProviderMethods.GachaModel(p, ct).ConfigureAwait(false),
                "gacha-export" => await GachaProviderMethods.GachaExport(p, ct).ConfigureAwait(false),
                "gacha-import" => await GachaProviderMethods.GachaImport(p, ct).ConfigureAwait(false),
                "gacha-url" => await GachaProviderMethods.GachaUrl(p, ct).ConfigureAwait(false),
                "update" => await UpdateMethods.Update(p, ct).ConfigureAwait(false),
                _ => null,
            };
            if (result is null)
                return Error("not_implemented", $"未实现的方法：{method}");
            return Success(result);
        }
        catch (ProviderFailure ex)
        {

            bool toast = ex.Category == ProviderFailure.Credential || method == "launch";
            return Error(ex.Category, ex.UserMessage, toast: toast);
        }
        catch (Exception ex)
        {
            return Error("internal_error", $"{ex.GetType().Name}: {ex.Message}", toast: false);
        }
    }

    private static object Ping() => new
    {
        pack = PackId,
        protocol = 1,
        version = PackVersion,
        capabilities = new[] { "launch", "accounts", "account-save", "account-switch", "notice",
            "gacha-model", "gacha-export", "gacha-import", "gacha-url", "update" },    };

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

    private static object Accounts(JsonObject p)
        => GameAccountStore.List(Param(p, "server"), Param(p, "ui_lang"), Param(p, "game_root"));

    private static object SaveAccount(JsonObject p)
        => GameAccountStore.Save(Param(p, "server"), Param(p, "ui_lang"), Param(p, "game_root"));

    private static object SwitchAccount(JsonObject p)
    {
        string id = Param(p, "account", "id");
        if (id.Length == 0)
            throw new ProviderFailure(ProviderFailure.InvalidRequest,
                PackLang.Text(Param(p, "ui_lang"), "provider.error.accountNotFound"));
        return GameAccountStore.Switch(Param(p, "server"), id, Param(p, "ui_lang"), Param(p, "game_root"));
    }

    private static async Task<object> Launch(JsonObject p, CancellationToken ct)
    {
        string gameRoot = p["game_root"]?.GetValue<string>() ?? "";
        string server = p["server"]?.GetValue<string>() ?? "CN";
        string lang = p["ui_lang"]?.GetValue<string?>();
        GameAccountStore.RememberRoot(server, gameRoot);

        string env = server.Equals("GL", StringComparison.OrdinalIgnoreCase)
            ? QuickLaunch.EnvGlobal
            : QuickLaunch.EnvCn;
        var r = await QuickLaunch.StartAsync(gameRoot, env, ct).ConfigureAwait(false);
        if (!r.Ok)
        {

            string message = PackLang.Text(lang, r.ErrorSid ?? "provider.error.launchFailed");
            throw new ProviderFailure(ProviderFailure.ProviderError, message);
        }
        return new { started = true, game_pid = r.GamePid };
    }

    private static string Success(object result)
    {
        var node = JsonSerializer.SerializeToNode(result) ?? new JsonObject();
        var envelope = new JsonObject { ["ok"] = true, ["result"] = node };
        if (node is JsonObject obj && obj["toast"] is JsonObject toast)
        {
            envelope["toast"] = toast.DeepClone();
            obj.Remove("toast");
        }
        return envelope.ToJsonString();
    }

    internal static string Error(string code, string message, bool toast = false)
    {
        var envelope = new JsonObject
        {
            ["ok"] = false,
            ["error"] = new JsonObject { ["code"] = code, ["message"] = message },
        };
        if (toast)
        {
            envelope["toast"] = new JsonObject { ["message"] = message, ["severity"] = "error" };
        }
        return envelope.ToJsonString();
    }
}
