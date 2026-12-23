using System;
using System.Collections.Generic;
using System.Linq;

namespace SilverPalace.Plugin;

public static partial class PackLang
{

    public sealed record LangEntry(
        string Code,
        Dictionary<string, string> Strings,
        Dictionary<string, string> Host);

    private static readonly LangEntry[] Entries =
    [
        ZhHans, ZhHant, En, Ja, Ko, Fr, De, Es, PtBR, Th,
    ];

    public static readonly Dictionary<string, string> PackStrings = Entries
        .SelectMany(e => e.Host)
        .ToDictionary(kv => kv.Key, kv => kv.Value, StringComparer.Ordinal);

    private static LangEntry? Find(string? tag)
        => tag is null ? null
           : Entries.FirstOrDefault(e => string.Equals(e.Code, tag.Trim(), StringComparison.OrdinalIgnoreCase));

    public static string Text(string? lang, string sid, params object?[] args)
    {
        var entry = Find(lang) ?? ZhHans;
        string text = sid;
        if (entry.Strings.TryGetValue(sid, out var value) && !string.IsNullOrEmpty(value))
        {
            text = value;
        }
        else if (!ReferenceEquals(entry, ZhHans)
                 && ZhHans.Strings.TryGetValue(sid, out var zh) && !string.IsNullOrEmpty(zh))
        {
            text = zh;
        }
        return args.Length == 0 ? text : string.Format(text, args);
    }

    public static Dictionary<string, string> ByLang(string sid) => Entries
        .Where(e => e.Strings.TryGetValue(sid, out var v) && !string.IsNullOrWhiteSpace(v))
        .ToDictionary(e => e.Code, e => e.Strings[sid], StringComparer.OrdinalIgnoreCase);

    public static Dictionary<string, string> Intro() => ByLang("pack.intro");

    public static Dictionary<string, string> Developer() => ByLang("pack.developer");
}
