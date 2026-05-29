# Card MVP — 데이터 레이어 ↔ 엔진 계약 (JSON 스키마 + C# 타입)

> 담당 **B(콘텐츠·데이터)** 가 확정한 데이터 스키마입니다. 담당 **A** 는 이 계약에 맞춰
> `GameState` / `GameEngine` / `CardSelector` / `StatusEffectSystem` 을 구현하면 됩니다.
> 직렬화는 Unity 내장 **JsonUtility** 사용(외부 패키지 없음). 상태: 컴파일 0에러, 런타임 로드 검증 통과(5/9/5).

## 1. 위치 / 네임스페이스
| 구분 | 경로 | 비고 |
| --- | --- | --- |
| 데이터 타입 | `Assets/Scripts/Game/DataTypes.cs` | **전역 네임스페이스** (using 불필요) · 담당 B 소유 |
| 로더 | `Assets/Scripts/Core/DataLoader.cs` | `static` 클래스 · 담당 B 생성 |
| 콘텐츠 JSON | `Assets/Resources/Data/{cards,endings,states}.json` | Resources 로드(동기) |

## 2. 로더 API (A가 호출)
```csharp
List<GameCard>     cards   = DataLoader.LoadCards();    // Resources/Data/cards
List<Ending>       endings = DataLoader.LoadEndings();  // Resources/Data/endings
List<StatusEffect> states  = DataLoader.LoadStates();   // Resources/Data/states
```
- 로더가 **null 배열/객체를 빈 컨테이너로 정규화**한다(`tags`/`addStates`/`removeStates`/`trigger.conditions`/`perTurnEffect`). → A는 해당 필드 null 검사 부담이 줄어듦.
- 파싱 실패 시 예외 전파(호출측 try/catch 권장).

## 3. 타입 ↔ JSON
```csharp
enum StatKey { people, market, security, trust }   // 코드 계산용. JSON엔 직접 안 나옴.

struct StatChange { int people, market, security, trust; }  // 누락 필드 = 0(변화없음)

class CardChoice {
  string label; string resultText; StatChange statChange;
  string[] addStates; string[] removeStates;   // 상태이상 id 부여/해제
  int aiDependencyDelta;                        // AI 조언 수용 시 +1 (기본 0)
  string nextCardId; string endingId;           // 분기/즉시엔딩 (없으면 빈 값)
}
class GameCard { string id, category, character, text; CardChoice left, right; string[] tags; }
class Ending  { string id, name, type, conditionDescription, body, evaluation; }

class TriggerCondition { string source; string comparison; int value; }
class StatusTrigger    { string logic; List<TriggerCondition> conditions; }
class PerTurnEffect    { int interval; StatChange statChange; int randomPeopleMin, randomPeopleMax; }
class StatusEffect {
  string id, name, description, durationKind;  int durationTurns;
  StatusTrigger trigger;  PerTurnEffect perTurnEffect;
}
```
**JSON 루트(최상위 배열 불가 → 래퍼 객체):** `{ "cards": [...] }`, `{ "endings": [...] }`, `{ "states": [...] }`

**허용값(문자열):**
- `GameCard.category`: `TUT | ECO | POP | SEC | TRU | SAT | AI`
- `Ending.type`: `low_stat | high_stat | success | special`
- `StatusEffect.durationKind`: `turns | untilCleared | run`
- `TriggerCondition.source`: `people | market | security | trust | aiDependency`
- `TriggerCondition.comparison`: `lte | gte | lt | gt | eq`
- `StatusTrigger.logic`: `all`(AND) | `any`(OR)

## 4. 확정값 — 엔딩 9개 (id·이름·타입·조건)
| id | 이름 | type | 조건 |
| --- | --- | --- | --- |
| END_PEOPLE_LOW | 광장의 밤 | low_stat | people ≤ 0 |
| END_PEOPLE_HIGH | 모두의 대통령 | high_stat | people ≥ 100 |
| END_MARKET_LOW | 검은 월요일 | low_stat | market ≤ 0 |
| END_MARKET_HIGH | 재벌공화국 | high_stat | market ≥ 100 |
| END_SECURITY_LOW | 무너진 국경 | low_stat | security ≤ 0 |
| END_SECURITY_HIGH | 장군들의 아침 | high_stat | security ≥ 100 |
| END_TRUST_LOW | 헌정 붕괴 | low_stat | trust ≤ 0 |
| END_TRUST_HIGH | 유리궁전 | high_stat | trust ≥ 100 |
| END_TERM_COMPLETE | 임기완주 | success | 48턴 생존 |

**엔딩 우선순위(A 구현):** 지표 실패(low/high) > 특수(special) > 임기완주(success). 즉 48턴째에 지표가 동시에 한계면 지표 엔딩이 우선.

## 5. 확정값 — 상태이상 5개
| id | 이름 | 발생조건(trigger) | durationKind | turns | perTurnEffect |
| --- | --- | --- | --- | --- | --- |
| STA_RECESSION | 경제침체 | market ≤ 25 | turns | 6 | interval 3 → market −5, people −3 |
| STA_WAR | 전쟁위기 | security ≤ 25 | turns | 5 | interval 1 → market −3, people −2 |
| STA_FAKENEWS | 가짜뉴스 확산 | trust ≤ 25 | turns | 6 | interval 1 → trust −3, people 랜덤 −3~+3 |
| STA_IMPEACH | 탄핵정국 | trust ≤ 20 **AND** people ≤ 35 | untilCleared | — | interval 1 → trust −2 |
| STA_AI | AI 의존 | aiDependency ≥ 2 | run | — | (MVP: 표시만 / AI 카드 가중치는 CardSelector) |

## 6. 카드 ID 접두사
`TUT`(튜토) `ECO`(경제) `POP`(국민) `SEC`(안보) `TRU`(신뢰) `SAT`(풍자) `AI`(AI메타) `END`(엔딩) `STA`(상태). ID는 안정적으로 유지.

## 7. A가 구현/결정할 것 (coordination)
- **엔딩 판정:** 지표 0↓/100↑ → 위 표의 해당 id, 48턴 → `END_TERM_COMPLETE`. 우선순위는 §4.
- **상태이상 trigger 평가:** `states.json`의 `trigger`(source/comparison/value + logic)를 읽어 평가. `source:"aiDependency"`는 누적 카운터(`CardChoice.aiDependencyDelta` 합) 기준.
- **perTurnEffect 적용 규칙:** `interval` 0/1 = 매 턴, n = n턴마다 1회. `randomPeopleMin/Max` = people에 `[min,max]` 정수 랜덤 가산. 지표 변동 후 **0~100 clamp는 엔진(A)**.
- **durationKind:** `turns`=`durationTurns`턴 후 해제 / `untilCleared`=조건 해소 시까지 / `run`=회차 종료까지.
- **소유권:** `DataLoader`(Core)는 B가 생성함. `GameManager`(Core)는 A. → Core에서 두 AI가 같은 파일 충돌 안 나게 분리.
- **미래 필드(합의 요망):** 카드 등장/제외 조건이 필요하면 `GameCard.appearCondition`/`excludeCondition`를 B가 스키마에 추가. CardSelector(A)가 소비.

## 8. ⚠️ 임시 콘텐츠 주의
카드 본문·선택지, 엔딩 `body`/`evaluation`, 상태 `description` **문장**은 placeholder(`[임시]`)다. **80장 원본 설계문서(`docs/reigns_president_step2_to_10_design.md`) 도착 시 교체** 예정. 단 **구조·ID·타입·수치(지표변화/조건/지속/effect)는 확정값**이므로 A는 그대로 엔진을 붙여도 된다.

---
*작성: 담당 B / 데이터 레이어 1차 완료 시점*
