using System;
using System.Collections.Generic;

namespace SilverPalace.Plugin;

public static partial class PackLang
{

    private static readonly LangEntry Ko = new(
        "ko",
        Strings: new(StringComparer.Ordinal)
        {
            ["pack.name"] = "실버 팰리스",
            ["pack.intro"] = "《실버 팰리스》는 도시 탐정을 소재로 한 액션 RPG입니다. 실베르니아에서 그 치명적인 한 발의 진실을 추적하며, 외교·추리·직감·강철 사이에서 선택해야 합니다 — 그것은 당신뿐 아니라 많은 이의 운명을 결정합니다.",
            ["pack.developer"] = "Elementa Games",
            ["pack.server.global"] = "글로벌",
            ["pack.server.cn"] = "중국",

            ["home.title"] = "실버 팰리스",
            ["home.subtitle"] = "탐정 수첩 · 런처",
            ["home.launch"] = "게임 실행",
            ["home.launching"] = "실행 중…",
            ["home.running"] = "게임 실행 중",
            ["home.playtime"] = "플레이 시간",
            ["home.playtime.session"] = "이번 플레이",
            ["home.playtime.total"] = "누적",
            ["home.playtime.footer"] = "플레이 시간은 이 런처를 통해 실행한 시간만 집계됩니다.",
            ["home.launch.failed"] = "실행 실패",
            ["home.launch.failedFallback"] = "직접 실행에 실패하여 공식 런처로 전환합니다…",
            ["home.launch.noPath"] = "게임 경로가 설정되지 않았습니다. 설정에서 게임을 찾아주세요.",
            ["home.gacha.title"] = "뽑기 기록",
            ["home.gacha.hint"] = "뽑기 기록을 동기화하고 5★와 천장 진행도를 확인하세요.",
            ["home.gacha.empty"] = "아직 동기화된 기록이 없습니다",
            ["home.gacha.open"] = "기록 보기",
            ["home.status.ready"] = "준비됨",
            ["home.status.notInstalled"] = "미설치",

            ["provider.error.noGameDir"] = "게임 경로가 설정되지 않았습니다. 설정에서 게임을 찾아주세요.",
            ["provider.error.exeMissing"] = "게임 실행 파일을 찾을 수 없습니다. 설치를 확인하세요.",
            ["provider.error.memName"] = "실행용 공유 메모리를 생성하지 못했습니다.",
            ["provider.error.payload"] = "실행 데이터가 너무 커서 공유 메모리에 쓸 수 없습니다.",
            ["provider.error.launchFailed"] = "게임 실행에 실패했습니다.",
            ["menu.home"] = "홈",
            ["menu.gacha"] = "뽑기 기록",
            ["notice.group.announcements"] = "공지사항",
            ["notice.group.news"] = "뉴스",
            ["notice.group.events"] = "이벤트",
        },
        Host: new(StringComparer.Ordinal)
        {
            ["lang:GameSelector_IntroPackDefault.ko"] = "아래 서버 목록에서 선택하여 게임에 진입합니다.",
        });
}
