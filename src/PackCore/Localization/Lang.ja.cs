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

            ["provider.error.noGameDir"] = "ゲームパスが未設定です。設定でゲームの場所を指定してください。",
            ["provider.error.exeMissing"] = "ゲーム本体が見つかりません。インストールを確認してください。",
            ["provider.error.memName"] = "起動用共有メモリを作成できませんでした。",
            ["provider.error.payload"] = "起動データが大きすぎ、共有メモリに書き込めません。",
            ["provider.error.launchFailed"] = "ゲームの起動に失敗しました。",
            ["provider.error.accountNotFound"] = "アカウントが見つかりません。削除された可能性があります。",
            ["provider.error.gameRunning"] = "ゲームが実行中です。アカウントを切り替える前に終了してください。",
            ["provider.error.noActiveAccount"] = "現在のゲームログイン状態が見つかりません。先にゲームへログインしてください。",
            ["provider.error.badSnapshot"] = "アカウントスナップショットが破損または不完全です。現在のアカウントを再保存してください。",
            ["provider.error.cacheChanging"] = "アカウント保存中にゲームのファイルが変更されました。ゲームを終了して再試行してください。",
            ["gacha.pool.2001"] = "限定劇目",
            ["gacha.pool.1001"] = "固定劇目",
            ["gacha.pool.3001"] = "限定モノローグ",
            ["gacha.pool.1002"] = "固定モノローグ",
            ["gacha.pool.4001"] = "初演劇目",
            ["gacha.label.pity"] = "現在の天井",
            ["gacha.label.avgFive"] = "平均五星",
            ["gacha.label.five"] = "五星",
            ["gacha.label.four"] = "四星",
            ["gacha.label.upFive"] = "限定 UP",
            ["gacha.label.up"] = "UP",
            ["gacha.label.offUp"] = "恒常",
            ["gacha.label.count"] = "×{n}",
            ["gacha.pity.invalid"] = "記録異常",
            ["gacha.pity.lowerBound"] = "≥{0}（過去記録なし）",
            ["gacha.pity.debutLimit"] = "{0}（上限到達）",
            ["gacha.sync.hint"] = "「記録を更新」でローカルログインから自動同期、またはリンク貼り付け / JSON 読み込み。",
            ["gacha.sync.hint.gl"] = "国際服はローカルログインを自動読取できません。ゲーム内で「破幕記録」を開いてリンクをコピーし、「破幕記録リンクを貼り付け」を使ってください。1 リンクにつき 1 プールのみ。UGF JSON も使えます。",
            ["gacha.sync.paste.help.gl"] = "国際服の ticket は 1 回限り・約 90 秒で失効します。プロキシで破幕記録ドメインを遮断 → ゲーム内で「破幕記録」を開く → ブラウザのエラー画面から完全な https リンクをコピー → ここに貼り付け。1 リンク 1 プールです。",
            ["gacha.sync.glGuide"] = "リンクを取得できませんでした。ゲームで[破幕記録]を再度開いてください。",
            ["gacha.sync.paste.label"] = "破幕記録リンクを貼り付け",
            ["gacha.sync.paste.help"] = "国服は「記録を更新」で自動同期できます。手動の場合はゲーム内で「破幕記録」を開いたときのリンクを貼り付けてください。",
            ["provider.error.gachaExportEmpty"] = "エクスポート可能な記録がありません。",
            ["provider.error.gachaUidMismatch"] = "読み込み UID（{0}）が現在のアカウント（{1}）と一致しません。",
            ["provider.ok.gachaImport"] = "{0} 件の新規記録を読み込みました（合計 {1} 件）。",
            ["provider.ok.gachaCacheCleared"] = "このアカウントの破幕記録キャッシュをクリアしました。",
            ["gacha.sync.partialError"] = "同期完了しましたが、{0} 個のプールで失敗しました。",
            ["notice.group.announcements"] = "お知らせ",
            ["notice.group.news"] = "ニュース",
            ["notice.group.events"] = "イベント",
        },
        Host: new(StringComparer.Ordinal)
        {
            ["lang:GameSelector_IntroPackDefault.ja"] = "下のサーバー一覧から選んでゲームに入ります。",
        });
}
