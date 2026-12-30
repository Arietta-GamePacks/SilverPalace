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

            ["provider.error.noGameDir"] = "게임 경로가 설정되지 않았습니다. 설정에서 게임을 찾아주세요.",
            ["provider.error.exeMissing"] = "게임 실행 파일을 찾을 수 없습니다. 설치를 확인하세요.",
            ["provider.error.memName"] = "실행용 공유 메모리를 생성하지 못했습니다.",
            ["provider.error.payload"] = "실행 데이터가 너무 커서 공유 메모리에 쓸 수 없습니다.",
            ["provider.error.launchFailed"] = "게임 실행에 실패했습니다.",
            ["provider.error.accountNotFound"] = "계정을 찾을 수 없습니다. 삭제되었을 수 있습니다.",
            ["provider.error.gameRunning"] = "게임이 실행 중입니다. 계정을 전환하기 전에 종료하세요.",
            ["provider.error.noActiveAccount"] = "현재 게임 로그인 상태를 찾을 수 없습니다. 먼저 게임에 로그인하세요.",
            ["provider.error.badSnapshot"] = "계정 스냅샷이 손상되었거나 불완전합니다. 현재 계정을 다시 저장하세요.",
            ["provider.error.cacheChanging"] = "계정을 저장하는 동안 게임 파일이 변경되었습니다. 게임을 종료한 뒤 다시 시도하세요.",
            ["gacha.pool.2001"] = "한정 극목",
            ["gacha.pool.1001"] = "고정 극목",
            ["gacha.pool.3001"] = "한정 독백",
            ["gacha.pool.1002"] = "고정 독백",
            ["gacha.pool.4001"] = "첫 공연 극목",
            ["gacha.label.pity"] = "현재 천장",
            ["gacha.label.avgFive"] = "평균 5성",
            ["gacha.label.five"] = "5성",
            ["gacha.label.four"] = "4성",
            ["gacha.label.upFive"] = "한정 UP",
            ["gacha.label.up"] = "UP",
            ["gacha.label.offUp"] = "상시",
            ["gacha.label.count"] = "×{n}",
            ["gacha.pity.invalid"] = "기록 이상",
            ["gacha.pity.lowerBound"] = "≥{0} (이전 기록 누락)",
            ["gacha.pity.debutLimit"] = "{0} (상한 도달)",
            ["gacha.sync.hint"] = "「기록 업데이트」로 로컬 로그인 자동 동기화하거나 링크 붙여넣기 / JSON 가져오기.",
            ["gacha.sync.hint.gl"] = "글로벌 서버는 로컬 로그인 자동 동기화가 불가합니다. 게임에서 「기록」을 열어 링크를 복사한 뒤 「기록 링크 붙여넣기」를 사용하세요. 링크당 1개 풀만 동기화되며 UGF JSON 가져오기도 가능합니다.",
            ["gacha.sync.paste.help.gl"] = "글로벌 ticket은 1회용이며 약 90초 후 만료됩니다. 프록시로 기록 도메인을 차단 → 게임에서 「기록」 열기 → 브라우저 오류 화면에서 전체 https 링크 복사 → 여기에 붙여넣기. 링크당 1개 풀입니다.",
            ["gacha.sync.glGuide"] = "링크를 가져오지 못했습니다. 게임에서 [기록]을 다시 열어 주세요.",
            ["gacha.sync.paste.label"] = "기록 링크 붙여넣기",
            ["gacha.sync.paste.help"] = "국내 서버는 「기록 업데이트」로 자동 동기화됩니다. 수동 시 게임에서 「기록」을 열 때 복사한 링크를 붙여넣으세요.",
            ["provider.error.gachaExportEmpty"] = "내보낼 기록이 없습니다.",
            ["provider.error.gachaUidMismatch"] = "가져온 UID({0})가 현재 계정({1})과 다릅니다.",
            ["provider.ok.gachaImport"] = "신규 {0}건 가져옴 (총 {1}건).",
            ["provider.ok.gachaCacheCleared"] = "현재 계정의 기록 캐시를 지웠습니다.",
            ["gacha.sync.partialError"] = "동기화 완료, {0}개 풀 실패. 나중에 다시 시도하세요.",
            ["notice.group.announcements"] = "공지사항",
            ["notice.group.news"] = "뉴스",
            ["notice.group.events"] = "이벤트",
        },
        Host: new(StringComparer.Ordinal)
        {
            ["lang:GameSelector_IntroPackDefault.ko"] = "아래 서버 목록에서 선택하여 게임에 진입합니다.",
        });
}
