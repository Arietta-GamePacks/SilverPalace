using System;
using System.Collections.Generic;

namespace SilverPalace.Plugin;

public static partial class PackLang
{

    private static readonly LangEntry ZhHant = new(
        "zh-Hant",
        Strings: new(StringComparer.Ordinal)
        {
            ["pack.name"] = "白銀之城",
            ["pack.intro"] = "《白銀之城》是一款都市偵探題材的動作 RPG。你將在銀之都調查那致命一槍背後的真相，在外交、推演、直覺與鋼鐵之間做出抉擇——它不只是你的命運，也牽引著許多人的命運。",
            ["pack.developer"] = "Elementa Games",
            ["pack.server.global"] = "國際服",
            ["pack.server.cn"] = "國服",

            ["home.title"] = "白銀之城",
            ["home.subtitle"] = "偵探手帳 · 啟動器",
            ["home.launch"] = "啟動遊戲",
            ["home.launching"] = "正在啟動…",
            ["home.running"] = "遊戲執行中",
            ["home.playtime"] = "遊戲時長",
            ["home.playtime.session"] = "本次遊玩",
            ["home.playtime.total"] = "累計時長",
            ["home.playtime.footer"] = "統計僅包含透過本啟動器啟動的遊戲時長。",
            ["home.launch.failed"] = "啟動失敗",
            ["home.launch.failedFallback"] = "直啟失敗，正在回退官方啟動器…",
            ["home.launch.noPath"] = "尚未設定遊戲路徑，請先在設定中定位遊戲。",
            ["home.gacha.title"] = "破幕紀錄",
            ["home.gacha.hint"] = "同步抽卡（破幕）紀錄，查看出金與保底進度。",
            ["home.gacha.empty"] = "尚未同步任何紀錄",
            ["home.gacha.open"] = "查看紀錄",
            ["home.status.ready"] = "就緒",
            ["home.status.notInstalled"] = "未安裝",

            ["provider.error.noGameDir"] = "尚未設定遊戲路徑，請先在設定中定位遊戲。",
            ["provider.error.exeMissing"] = "找不到遊戲主程式，請確認遊戲已正確安裝。",
            ["provider.error.memName"] = "無法建立啟動共享記憶體。",
            ["provider.error.payload"] = "啟動資料過大，無法寫入共享記憶體。",
            ["provider.error.launchFailed"] = "啟動遊戲失敗。",
            ["menu.home"] = "首頁",
            ["menu.gacha"] = "破幕紀錄",
            ["notice.group.announcements"] = "公告",
            ["notice.group.news"] = "資訊",
            ["notice.group.events"] = "活動",
        },
        Host: new(StringComparer.Ordinal)
        {
            ["lang:GameSelector_IntroPackDefault.zh-Hant"] = "前往下方伺服器列表選擇並進入遊戲。",
        });
}
