// DataTypes.cs — 카드 게임 "데이터 스키마" 타입 (담당 B / 콘텐츠·데이터)
//
// 여기에는 JSON으로 분리된 콘텐츠(카드·엔딩·상태이상)를 역직렬화하기 위한
// 순수 데이터 타입만 둔다. 런타임 상태(GameState)·엔진·턴/엔딩 판정 로직은
// 담당 A의 Scripts/Game 쪽에서 정의한다(여기서 만들지 않는다).
//
// 직렬화는 Unity 내장 JsonUtility를 사용한다(외부 패키지 없음). 그래서:
//  - Dictionary 미지원      → 지표 변화는 4필드 구조체(StatChange)로 표현
//  - 최상위 배열 미지원      → 각 JSON은 래퍼 객체({ "cards": [...] } 등)로 감쌈
//  - enum이 숫자로 직렬화됨  → category/type/durationKind 등은 string으로 저장(가독·안정)
//
// 타입은 전역 네임스페이스에 둔다(A·B 양쪽이 using 없이 바로 사용).

using System;
using System.Collections.Generic;

namespace ReignsPresident.Data.Dto
{
/// <summary>네 가지 핵심 지표 키. 코드 내 계산/인덱싱용으로만 사용한다.</summary>
public enum StatKey
{
    people,   // 국민
    market,   // 시장
    security, // 안보
    trust     // 신뢰
}

/// <summary>
/// 지표 변화량. 개념상 Dictionary&lt;StatKey,int&gt;지만 JsonUtility가 Dictionary를
/// 지원하지 않아 고정 4필드로 표현한다. JSON에서 생략된 지표는 0(=변화 없음)이 된다.
/// 예) { "people": 6, "market": -5 } → security/trust 는 0.
/// </summary>
[Serializable]
public struct StatChange
{
    public int people;
    public int market;
    public int security;
    public int trust;

    /// <summary>지표 키로 변화량을 조회(엔진 편의용).</summary>
    public int Get(StatKey key)
    {
        switch (key)
        {
            case StatKey.people:   return people;
            case StatKey.market:   return market;
            case StatKey.security: return security;
            case StatKey.trust:    return trust;
            default:               return 0;
        }
    }
}

/// <summary>카드의 좌/우 선택지 한 개.</summary>
[Serializable]
public class CardChoice
{
    public string label;             // 버튼에 보일 짧은 문구
    public string resultText;        // 선택 후 보여줄 결과 텍스트
    public StatChange statChange;    // 즉시 지표 변화
    public string[] addStates;       // 부여할 상태이상 id (없으면 비어 있음)
    public string[] removeStates;    // 해제할 상태이상 id (없으면 비어 있음)
    public int aiDependencyDelta;    // AI 조언 수용 시 +1 등 (기본 0)
    public string nextCardId;        // 분기: 다음 카드 강제 지정 (없으면 빈 값)
    public string endingId;          // 즉시 엔딩 강제 (없으면 빈 값)
}

/// <summary>카드 한 장. category 허용값: TUT/ECO/POP/SEC/TRU/SAT/AI.</summary>
[Serializable]
public class GameCard
{
    public string id;          // 안정적 고유 ID (예: TUT_001)
    public string category;    // TUT/ECO/POP/SEC/TRU/SAT/AI
    public string character;   // 등장 인물
    public string text;        // 상황 텍스트
    public CardChoice left;    // 좌 선택지
    public CardChoice right;   // 우 선택지
    public string[] tags;      // 선택 가중치/필터용 태그 (없으면 비어 있음)
}

/// <summary>엔딩 한 개. type 허용값: low_stat/high_stat/success/special.</summary>
[Serializable]
public class Ending
{
    public string id;                    // 예: END_PEOPLE_LOW
    public string name;                  // 엔딩명
    public string type;                  // low_stat/high_stat/success/special
    public string conditionDescription;  // 사람이 읽는 발생 조건 설명
    public string body;                  // 엔딩 본문
    public string evaluation;            // 정권 평가
}

/// <summary>상태이상 발생 조건 1개. source: people/market/security/trust 또는 "aiDependency".</summary>
[Serializable]
public class TriggerCondition
{
    public string source;      // 지표명 또는 "aiDependency"
    public string comparison;  // lte / gte / lt / gt / eq
    public int value;          // 기준값
}

/// <summary>상태이상 발생 조건 묶음. logic: "all"(AND) | "any"(OR).</summary>
[Serializable]
public class StatusTrigger
{
    public string logic;                       // "all" | "any"
    public List<TriggerCondition> conditions;  // 조건 목록
}

/// <summary>상태이상의 매 턴(또는 interval턴마다) 효과.</summary>
[Serializable]
public class PerTurnEffect
{
    public int interval;          // 0 또는 1 = 매 턴, 3 = 3턴마다
    public StatChange statChange; // 주기마다 적용할 지표 변화
    public int randomPeopleMin;   // people 랜덤 변화 하한 (없으면 0)
    public int randomPeopleMax;   // people 랜덤 변화 상한 (없으면 0)
}

/// <summary>상태이상 한 개. durationKind: "turns" | "untilCleared" | "run".</summary>
[Serializable]
public class StatusEffect
{
    public string id;                 // 예: STA_RECESSION
    public string name;               // 상태이상명
    public string description;        // 설명
    public string durationKind;       // turns / untilCleared / run
    public int durationTurns;         // durationKind == "turns" 일 때만 의미
    public StatusTrigger trigger;     // 발생 조건(평가는 A의 StatusEffectSystem)
    public PerTurnEffect perTurnEffect; // 주기 효과
}

// ---- JsonUtility는 최상위 배열을 역직렬화하지 못하므로 래퍼 객체를 사용한다 ----

/// <summary>cards.json 루트: { "cards": [ ... ] }</summary>
[Serializable]
public class CardCollection
{
    public List<GameCard> cards;
}

/// <summary>endings.json 루트: { "endings": [ ... ] }</summary>
[Serializable]
public class EndingCollection
{
    public List<Ending> endings;
}

/// <summary>states.json 루트: { "states": [ ... ] }</summary>
[Serializable]
public class StatusEffectCollection
{
    public List<StatusEffect> states;
}
}
