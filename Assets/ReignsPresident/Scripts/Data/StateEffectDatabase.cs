using System.Collections.Generic;
using ReignsPresident.Game;

namespace ReignsPresident.Data
{
    public static class StateEffectDatabase
    {
        public static List<GameStateEffect> CreateStateEffects()
        {
            return new List<GameStateEffect>
            {
                new GameStateEffect(
                    ReignsConstants.EconomicDownturnStateId,
                    "경제침체",
                    "시장 25 이하에서 발생한다. 6턴 동안 3턴마다 시장과 국민이 하락한다.",
                    StateDurationType.Timed,
                    6,
                    3,
                    new StatChange(people: -3, market: -5),
                    weightTags: new[] { "economy", "market" }),
                new GameStateEffect(
                    ReignsConstants.WarCrisisStateId,
                    "전쟁위기",
                    "안보 25 이하에서 발생한다. 5턴 동안 매 턴 시장과 국민이 하락한다.",
                    StateDurationType.Timed,
                    5,
                    1,
                    new StatChange(people: -2, market: -3),
                    weightTags: new[] { "security", "diplomacy" }),
                new GameStateEffect(
                    ReignsConstants.FakeNewsStateId,
                    "가짜뉴스 확산",
                    "신뢰 25 이하에서 발생한다. 6턴 동안 매 턴 신뢰가 하락하고 국민이 흔들린다.",
                    StateDurationType.Timed,
                    6,
                    1,
                    new StatChange(trust: -3),
                    true,
                    -3,
                    3,
                    new[] { "trust", "media", "ai" }),
                new GameStateEffect(
                    ReignsConstants.ImpeachmentStateId,
                    "탄핵정국",
                    "신뢰 20 이하와 국민 35 이하가 겹치면 발생한다. 해제 전까지 매 턴 신뢰가 하락한다.",
                    StateDurationType.UntilCleared,
                    -1,
                    1,
                    new StatChange(trust: -2),
                    weightTags: new[] { "trust", "politics", "media" }),
                new GameStateEffect(
                    ReignsConstants.AiDependencyStateId,
                    "AI 의존",
                    "AI 조언 수용이 누적되면 발생한다. AI 카드 등장률을 높이는 메타 상태다.",
                    StateDurationType.Run,
                    -1,
                    0,
                    new StatChange(),
                    weightTags: new[] { "ai" })
            };
        }
    }
}
