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

            ["provider.error.noGameDir"] = "尚未設定遊戲路徑，請先在設定中定位遊戲。",
            ["provider.error.exeMissing"] = "找不到遊戲主程式，請確認遊戲已正確安裝。",
            ["provider.error.memName"] = "無法建立啟動共享記憶體。",
            ["provider.error.payload"] = "啟動資料過大，無法寫入共享記憶體。",
            ["provider.error.launchFailed"] = "啟動遊戲失敗。",
            ["provider.error.accountNotFound"] = "找不到帳號，可能已被移除。",
            ["provider.error.gameRunning"] = "遊戲正在執行，請先結束遊戲再切換帳號。",
            ["provider.error.noActiveAccount"] = "找不到目前遊戲登入狀態，請先登入遊戲帳號。",
            ["provider.error.badSnapshot"] = "帳號檔案損毀或不完整，請重新儲存目前帳號。",
            ["provider.error.cacheChanging"] = "儲存帳號時遊戲目錄發生變化，請退出遊戲後重試。",
            ["gacha.pool.2001"] = "限時劇目",
            ["gacha.pool.1001"] = "固定劇目",
            ["gacha.pool.3001"] = "限時獨白",
            ["gacha.pool.1002"] = "固定獨白",
            ["gacha.pool.4001"] = "首演劇目",
            ["gacha.label.pity"] = "當前墊抽",
            ["gacha.label.avgFive"] = "平均出金",
            ["gacha.label.five"] = "五星",
            ["gacha.label.four"] = "四星",
            ["gacha.label.upFive"] = "限定 UP",
            ["gacha.label.up"] = "UP",
            ["gacha.label.offUp"] = "常駐",
            ["gacha.label.count"] = "×{n}",
            ["gacha.pity.invalid"] = "記錄異常",
            ["gacha.pity.lowerBound"] = "≥{0}（缺更早記錄）",
            ["gacha.pity.debutLimit"] = "{0}（已達上限）",
            ["gacha.sync.hint"] = "點擊「更新記錄」從本機登入態自動同步，或貼上破幕記錄連結 / 匯入 JSON。",
            ["gacha.sync.hint.gl"] = "國際服無法自動讀取登入態：先在遊戲內打開「破幕記錄」並複製跳轉連結，再點「貼上破幕記錄連結」；每個連結只同步一個卡池，也可匯入 UGF JSON。",
            ["gacha.sync.paste.help.gl"] = "國際服 ticket 單次使用且約 90 秒過期：先讓代理使破幕記錄網域無法連線 → 在遊戲內打開「破幕記錄」→ 從瀏覽器錯誤頁複製完整 https 跳轉連結 → 貼上這裡。每個連結只同步一個卡池。",
            ["gacha.sync.glGuide"] = "未取得連結，請在遊戲重新開啟[破幕記錄]",
            ["gacha.sync.paste.label"] = "貼上破幕記錄連結",
            ["gacha.sync.paste.help"] = "國服可直接點「更新記錄」自動同步；手動匯入時在遊戲內打開「破幕記錄」並複製跳轉連結，貼上這裡。",
            ["provider.error.gachaExportEmpty"] = "目前還沒有可匯出的破幕記錄。",
            ["provider.error.gachaUidMismatch"] = "匯入記錄 UID（{0}）與目前帳號（{1}）不一致。",
            ["provider.ok.gachaImport"] = "已匯入 {0} 筆新記錄，共 {1} 筆。",
            ["provider.ok.gachaCacheCleared"] = "已清空目前帳號的破幕記錄快取。",
            ["gacha.sync.partialError"] = "同步完成，但有 {0} 個卡池讀取失敗，請稍後重試。",
            ["notice.group.announcements"] = "公告",
            ["notice.group.news"] = "資訊",
            ["notice.group.events"] = "活動",
        },
        Host: new(StringComparer.Ordinal)
        {
            ["lang:GameSelector_IntroPackDefault.zh-Hant"] = "前往下方伺服器列表選擇並進入遊戲。",
        });
}
