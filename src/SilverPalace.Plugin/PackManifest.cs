using System.Collections.Generic;
using Arietta.PluginApi;

namespace SilverPalace.Plugin;

internal static class PackManifest
{
    public static PackManifestDraft Build() => new()
    {
        Id = "silver-palace",
        Names = PackLang.ByLang("pack.name"),
        Intro = PackLang.Intro(),
        Vendor = "PaperKito",

        Developer = PackLang.Developer(),
        Version = "1.0.0",
        Order = 120,
        ServerCode = "CN",
        Icon = "icon.png",
        Icons = "icons",
        Assets = new PackAssetsDraft
        {
            Background = "assets/launcher/silver-palace/background.webp",

            PreferPackBackground = true,
            Switcher = new PackSwitcherAssetsDraft
            {

                Panorama = "assets/launcher/silver-palace/background.webp",
                PreferProviderPoster = false,

                ShowTopLeftLogo = true,
                ShowCardLogo = true,
                ShowCardsLogo = true,
            },
            AccentColor = "#8A8FA3",

            Logo = new Dictionary<string, string>
            {
                ["zh-Hans"] = "assets/launcher/silver-palace/logo/zh-hans.png",
                ["zh-Hant"] = "assets/launcher/silver-palace/logo/zh-hant.png",
                ["en"] = "assets/launcher/silver-palace/logo/en.png",
                ["ja"] = "assets/launcher/silver-palace/logo/ja.png",
                ["ko"] = "assets/launcher/silver-palace/logo/ko.png",
                ["fr"] = "assets/launcher/silver-palace/logo/en.png",
                ["de"] = "assets/launcher/silver-palace/logo/en.png",
                ["es"] = "assets/launcher/silver-palace/logo/en.png",
                ["th"] = "assets/launcher/silver-palace/logo/en.png",
                ["pt-BR"] = "assets/launcher/silver-palace/logo/en.png",
            },
        },
        Launch = new PackLaunchDraft
        {
            Exe = "SilverPalaceClient.exe",
            Args = "",

            UseProvider = true,
            ProviderMethod = "launch",
        },

        UpdateProvider = new PackProviderDraft
        {
            Command = "bin/update-provider.exe",
            Protocol = 1,
        },
        ExeNames = ["SilverPalaceClient.exe", "SilverPalaceClient-Win64-Shipping.exe"],
        MarkerDirs = ["Silver Palace", "SilverPalaceGamesGlobal", "SilverPalaceGames"],

        Capabilities = new PackCapabilitiesDraft
        {
            Launch = true,
            Gacha = true,
            Settings = false,
            Update = true,
            Accounts = true,
            Community = false,
            DataStore = true,

            Screenshots = ["Silver Palace"],
        },

        Servers =
        [
            new PackServerDraft
            {
                Code = "CN",
                Primary = true,
                Names = PackLang.ByLang("pack.server.cn"),
                MarkerDirs = ["SilverPalaceGames", "Silver Palace"],
            },
            new PackServerDraft
            {
                Code = "GL",
                Id = "global",
                Names = PackLang.ByLang("pack.server.global"),
                MarkerDirs = ["SilverPalaceGamesGlobal", "Silver Palace Global"],
            },
        ],

        Strings = PackLang.PackStrings,

        Sync = ["gacha-*.json"],
    };
}
