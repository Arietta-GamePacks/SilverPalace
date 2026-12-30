using System;
using System.Collections.Generic;

namespace SilverPalace.Plugin;

public static partial class PackLang
{

    private static readonly LangEntry ZhHans = new(
        "zh-Hans",
        Strings: new(StringComparer.Ordinal)
        {
            ["pack.name"] = "白银之城",
            ["pack.intro"] = "《白银之城》是一款都市侦探题材的动作 RPG。你将在银之都调查那致命一枪背后的真相，在外交、推演、直觉与钢铁之间做出抉择——它不只是你的命运，也牵引着许多人的命运。",
            ["pack.developer"] = "Elementa Games",
            ["pack.server.global"] = "国际服",
            ["pack.server.cn"] = "国服",

            ["provider.error.noGameDir"] = "尚未设置游戏路径，请先在设置中定位游戏。",
            ["provider.error.exeMissing"] = "找不到游戏主程序，请确认游戏已正确安装。",
            ["provider.error.memName"] = "无法创建启动共享内存。",
            ["provider.error.payload"] = "启动数据过大，无法写入共享内存。",
            ["provider.error.launchFailed"] = "启动游戏失败。",
            ["provider.error.accountNotFound"] = "账号不存在或已被移除。",
            ["provider.error.gameRunning"] = "游戏正在运行，请先退出游戏再切换账号。",
            ["provider.error.noActiveAccount"] = "没有找到当前游戏登录态，请先登录游戏账号。",
            ["provider.error.badSnapshot"] = "账号档案已损坏或不完整，请重新保存当前账号。",
            ["provider.error.cacheChanging"] = "保存账号时游戏目录发生变化，请退出游戏后重试。",
            ["gacha.pool.2001"] = "限时剧目",
            ["gacha.pool.1001"] = "固定剧目",
            ["gacha.pool.3001"] = "限时独白",
            ["gacha.pool.1002"] = "固定独白",
            ["gacha.pool.4001"] = "首演剧目",
            ["gacha.label.pity"] = "当前垫抽",
            ["gacha.label.avgFive"] = "平均出金",
            ["gacha.label.five"] = "五星",
            ["gacha.label.four"] = "四星",
            ["gacha.label.upFive"] = "限定 UP",
            ["gacha.label.up"] = "UP",
            ["gacha.label.offUp"] = "常驻",
            ["gacha.label.count"] = "×{n}",
            ["gacha.pity.invalid"] = "记录异常",
            ["gacha.pity.lowerBound"] = "≥{0}（缺更早记录）",
            ["gacha.pity.debutLimit"] = "{0}（已达上限）",
            ["gacha.sync.hint"] = "点击「更新记录」从本机登录态自动同步，或粘贴破幕记录链接 / 导入 JSON。",
            ["gacha.sync.hint.gl"] = "国际服无法自动读取登录态：先在游戏内打开「破幕记录」并复制跳转链接，再点「粘贴破幕记录链接」；每条链接只同步一个卡池，也可导入 UGF JSON。",
            ["gacha.sync.paste.help.gl"] = "国际服 ticket 单次使用且约 90 秒过期：先让代理使破幕记录域名不可达 → 在游戏内打开「破幕记录」→ 从浏览器报错页复制完整 https 跳转链接 → 粘贴到这里。每条链接只同步一个卡池。",
            ["gacha.sync.glGuide"] = "未获取到链接，请在游戏重新打开[破幕记录]",
            ["gacha.sync.paste.label"] = "粘贴破幕记录链接",
            ["gacha.sync.paste.help"] = "国服可直接点「更新记录」自动同步；手动导入时在游戏内打开「破幕记录」并复制跳转链接，粘贴到这里。",
            ["provider.error.gachaExportEmpty"] = "当前还没有可导出的破幕记录。",
            ["provider.error.gachaUidMismatch"] = "导入记录 UID（{0}）与当前账号（{1}）不一致。",
            ["provider.ok.gachaImport"] = "已导入 {0} 条新记录，共 {1} 条。",
            ["provider.ok.gachaCacheCleared"] = "已清空当前账号的破幕记录缓存。",
            ["gacha.sync.partialError"] = "同步完成，但有 {0} 个卡池读取失败，请稍后重试。",
            ["notice.group.announcements"] = "公告",
            ["notice.group.news"] = "资讯",
            ["notice.group.events"] = "活动",
        },
        Host: new(StringComparer.Ordinal)
        {

            ["lang:GameSelector_IntroPackDefault.zh-Hans"] = "前往下方服务器列表选择并进入游戏。",
        });
}
