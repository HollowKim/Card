using System.Collections.Generic;
using ReignsPresident.Game;

namespace ReignsPresident.Data
{
    public static class EndingDatabase
    {
        public static List<Ending> CreateEndings()
        {
            return new List<Ending>
            {
                new Ending(
                    ReignsConstants.PeopleLowEndingId,
                    "광장의 밤",
                    EndingType.LowStat,
                    "국민 0 이하",
                    "광장은 촛불도, 깃발도, 구호도 아닌 하나의 거대한 소음으로 가득 찼다. 사람들은 더 이상 대통령의 말을 듣지 않았다. 다음 날 아침, 집무실 책상 위에는 사퇴서 한 장만 남았다.",
                    "국민 없는 대통령은 하루도 버틸 수 없었다."),
                new Ending(
                    ReignsConstants.PeopleHighEndingId,
                    "모두의 대통령",
                    EndingType.HighStat,
                    "국민 100 이상",
                    "국민은 대통령의 모든 말을 환호했다. 의회도, 언론도, 전문가도 더 이상 필요 없어 보였다. 결국 지지자들은 대통령을 지키겠다며 국가를 멈춰 세웠다.",
                    "너무 많은 사랑은 통치가 아니라 숭배가 되었다."),
                new Ending(
                    ReignsConstants.MarketLowEndingId,
                    "검은 월요일",
                    EndingType.LowStat,
                    "시장 0 이하",
                    "증시는 열리지 못했고, 은행 앞에는 사람들이 줄을 섰다. 대통령은 긴급 담화를 준비했지만, 시장은 이미 답을 내린 뒤였다.",
                    "돈은 말이 없지만, 무너질 때는 가장 크게 들린다."),
                new Ending(
                    ReignsConstants.MarketHighEndingId,
                    "재벌공화국",
                    EndingType.HighStat,
                    "시장 100 이상",
                    "경제는 눈부시게 성장했다. 하지만 어느 순간부터 장관보다 회장들의 일정이 더 중요해졌다. 대통령의 서명은 국가의 결정이 아니라 기업 회의록의 마지막 절차가 되었다.",
                    "시장을 살린 대통령은 시장에게 자리를 내주었다."),
                new Ending(
                    ReignsConstants.SecurityLowEndingId,
                    "무너진 국경",
                    EndingType.LowStat,
                    "안보 0 이하",
                    "경보는 울렸지만 아무도 대응하지 못했다. 군은 늦었고, 경찰은 지쳤고, 정보기관은 서로 책임을 미뤘다. 국가는 조용히 균열났다.",
                    "평화는 아무것도 하지 않아도 유지되는 상태가 아니었다."),
                new Ending(
                    ReignsConstants.SecurityHighEndingId,
                    "장군들의 아침",
                    EndingType.HighStat,
                    "안보 100 이상",
                    "거리는 안전했고, 뉴스는 조용했으며, 시민들은 질서정연했다. 그날 아침 대통령 집무실에는 장군들이 먼저 도착해 있었다.",
                    "너무 완벽한 안전은 자유를 밀어냈다."),
                new Ending(
                    ReignsConstants.TrustLowEndingId,
                    "헌정 붕괴",
                    EndingType.LowStat,
                    "신뢰 0 이하",
                    "어느 발표도 믿지 않았고, 어떤 판결도 받아들여지지 않았다. 진실은 편집본이 되었고, 국가는 각자의 타임라인으로 갈라졌다.",
                    "신뢰가 사라진 국가는 같은 현실을 공유하지 못했다."),
                new Ending(
                    ReignsConstants.TrustHighEndingId,
                    "유리궁전",
                    EndingType.HighStat,
                    "신뢰 100 이상",
                    "모든 절차는 완벽했고, 모든 보고서는 투명했다. 하지만 국민은 더 이상 그 안에 없었다. 국가는 유리처럼 맑고, 유리처럼 차가웠다.",
                    "완벽한 제도는 때때로 사람을 잊는다."),
                new Ending(
                    ReignsConstants.TermCompleteEndingId,
                    "임기완주",
                    EndingType.Success,
                    "48턴 생존",
                    "마지막 국무회의가 끝났다. 완벽한 나라는 아니었다. 해결하지 못한 문제도, 미뤄둔 갈등도, 언젠가 다시 터질 폭탄도 남아 있었다. 그래도 오늘만큼은, 정권이 무너지지 않았다.",
                    "대통령은 국가를 구하지 못했지만, 적어도 끝까지 버텼다.")
            };
        }
    }
}
