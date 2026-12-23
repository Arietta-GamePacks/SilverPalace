using System;
using System.Collections.Generic;

namespace SilverPalace.Plugin;

public static partial class PackLang
{

    private static readonly LangEntry Ja = new(
        "ja",
        Strings: new(StringComparer.Ordinal)
        {
            ["pack.name"] = "シルバーパレス",
            ["pack.intro"] = "『シルバーパレス』は都市探偵をテーマにしたアクション RPG。シルヴァーニアで致命的な一撃の真相を追い、外交・推理・直感・鋼の間で選択を迫られる——それはあなただけでなく、多くの者の運命を左右する。",
            ["pack.developer"] = "Elementa Games",
            ["pack.server.global"] = "グローバル",
            ["pack.server.cn"] = "中国",

            ["home.title"] = "シルバーパレス",
            ["home.subtitle"] = "探偵手帳 · ランチャー",
            ["home.launch"] = "ゲームを起動",
            ["home.launching"] = "起動中…",
            ["home.running"] = "ゲーム実行中",
            ["home.playtime"] = "プレイ時間",
            ["home.playtime.session"] = "今回",
            ["home.playtime.total"] = "累計",
            ["home.playtime.footer"] = "プレイ時間は本ランチャーから起動した分のみ集計されます。",
            ["home.launch.failed"] = "起動に失敗しました",
            ["home.launch.failedFallback"] = "直接起動に失敗、公式ランチャーへ切り替えます…",
            ["home.launch.noPath"] = "ゲームパスが未設定です。設定でゲームの場所を指定してください。",
            ["home.gacha.title"] = "ガチャ記録",
            ["home.gacha.hint"] = "ガチャ記録を同期し、★5 と天井の進捗を確認できます。",
            ["home.gacha.empty"] = "まだ記録がありません",
            ["home.gacha.open"] = "記録を見る",
            ["home.status.ready"] = "準備完了",
            ["home.status.notInstalled"] = "未インストール",

            ["provider.error.noGameDir"] = "ゲームパスが未設定です。設定でゲームの場所を指定してください。",
            ["provider.error.exeMissing"] = "ゲーム本体が見つかりません。インストールを確認してください。",
            ["provider.error.memName"] = "起動用共有メモリを作成できませんでした。",
            ["provider.error.payload"] = "起動データが大きすぎ、共有メモリに書き込めません。",
            ["provider.error.launchFailed"] = "ゲームの起動に失敗しました。",
            ["menu.home"] = "ホーム",
            ["menu.gacha"] = "ガチャ記録",
            ["notice.group.announcements"] = "お知らせ",
            ["notice.group.news"] = "ニュース",
            ["notice.group.events"] = "イベント",
        },
        Host: new(StringComparer.Ordinal)
        {
            ["lang:GameSelector_IntroPackDefault.ja"] = "下のサーバー一覧から選んでゲームに入ります。",
        });
}
