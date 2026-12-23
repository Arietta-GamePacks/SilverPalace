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

            ["home.title"] = "白银之城",
            ["home.subtitle"] = "侦探手账 · 启动器",
            ["home.launch"] = "启动游戏",
            ["home.launching"] = "正在启动…",
            ["home.running"] = "游戏运行中",
            ["home.playtime"] = "游戏时长",
            ["home.playtime.session"] = "本次游玩",
            ["home.playtime.total"] = "累计时长",
            ["home.playtime.footer"] = "统计仅包含通过本启动器启动的游戏时长。",
            ["home.launch.failed"] = "启动失败",
            ["home.launch.failedFallback"] = "直启失败，正在回退官方启动器…",
            ["home.launch.noPath"] = "尚未设置游戏路径，请先在设置中定位游戏。",
            ["home.gacha.title"] = "破幕记录",
            ["home.gacha.hint"] = "同步抽卡（破幕）记录，查看出金与保底进度。",
            ["home.gacha.empty"] = "尚未同步任何记录",
            ["home.gacha.open"] = "查看记录",
            ["home.status.ready"] = "就绪",
            ["home.status.notInstalled"] = "未安装",

            ["provider.error.noGameDir"] = "尚未设置游戏路径，请先在设置中定位游戏。",
            ["provider.error.exeMissing"] = "找不到游戏主程序，请确认游戏已正确安装。",
            ["provider.error.memName"] = "无法创建启动共享内存。",
            ["provider.error.payload"] = "启动数据过大，无法写入共享内存。",
            ["provider.error.launchFailed"] = "启动游戏失败。",
            ["menu.home"] = "首页",
            ["menu.gacha"] = "破幕记录",
            ["notice.group.announcements"] = "公告",
            ["notice.group.news"] = "资讯",
            ["notice.group.events"] = "活动",
        },
        Host: new(StringComparer.Ordinal)
        {

            ["lang:GameSelector_IntroPackDefault.zh-Hans"] = "前往下方服务器列表选择并进入游戏。",
        });
}
