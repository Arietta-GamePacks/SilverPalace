using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Arietta.PluginApi;

namespace SilverPalace.Plugin;

public sealed class SilverPalacePlugin : IPackPlugin, IPackManifestProvider
{
    public string PackId => "silver-palace";

    public int ApiVersion => PluginApiVersion.Current;

    public string Version => "1.0.0";

    public PackManifestDraft? BuildManifestDraft() => PackManifest.Build();

    public IReadOnlySet<string>? HandledMethods => CSharpProvider.HandledMethods;

    public Task<string> InvokeAsync(string method, string paramsJson, CancellationToken ct)
        => CSharpProvider.InvokeAsync(method, paramsJson, ct);

    public Task InvokeStreamAsync(string method, string paramsJson, CancellationToken ct, Action<string> onLine)
        => method == "repair-run"
            ? UpdateMethods.InvokeRepairStreamAsync(method, paramsJson, ct, onLine)
            : UpdateMethods.InvokeUpdateStreamAsync(method, paramsJson, ct, onLine);

    public IReadOnlyDictionary<string, string> PageTypeNames => new Dictionary<string, string>();

    public string? ResolveContentPage(string panelId) => panelId switch
    {
        "gacha" => typeof(GachaUi.GachaPage).FullName!,
        _ => null,
    };
}
