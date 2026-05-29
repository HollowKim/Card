# B 담당 — Claude Code 첫 명령 (콘텐츠·UI / 데이터 레이어부터)

> 레포 `C:\Users\Kim\RiderProjects\Card`에서 Claude Code 실행 후, 아래를 그대로 붙여넣기.
> (전제: 레포 루트에 `CLAUDE.md`, `docs/codex_prompts_reigns_president_mvp.md` 이미 있음.)

---

이 저장소는 Unity 6000.3.5f2 (C#) 프로젝트야. 먼저 `CLAUDE.md`와 `docs/codex_prompts_reigns_president_mvp.md`를 읽어. (그 문서의 코드 예시는 React/TS지만 우리는 Unity로 만든다 — 웹/React/npm 절대 쓰지 마.)

이 게임은 기획자 2명이 AI로 만들고, 나는 **콘텐츠·UI 담당(B)**이야. 너는 B 범위만 작업해.
- 만들지 말 것(A 담당): 게임 상태/엔진 로직(GameState, GameEngine, 턴·엔딩 판정, CardSelector, StatusEffectSystem), GameManager 배선.
- 씬(.unity)과 기존 프리팹은 지금 건드리지 마(머지 충돌 방지). 새 파일만 추가해.

## 이번 첫 작업: 데이터 레이어
1. `Assets/Scripts/Game/DataTypes.cs` 생성 — 아래 C# 타입만 정의(런타임 상태/엔진 타입은 만들지 마, A 담당):
   - `enum StatKey { people, market, security, trust }`
   - `CardChoice`(label, resultText, statChange, addStates?, removeStates?, aiDependencyDelta?, nextCardId?, endingId?)
   - `GameCard`(id, category[TUT/ECO/POP/SEC/TRU/SAT/AI], character, text, left, right, tags?)
   - `Ending`(id, name, type[low_stat/high_stat/success/special], conditionDescription, body, evaluation)
   - `StatusEffect`(id, name, description, duration, perTurnEffect?)
   - Unity JsonUtility로 역직렬화 가능한 형태로(JsonUtility는 Dictionary 미지원이니 필요하면 직렬화용 DTO/리스트로 처리하고 이유 설명).
2. `Assets/Data/` 에 JSON 3개:
   - `endings.json` — 문서 기준 엔딩 9개(국민/시장/안보/신뢰 상·하한 8개 + 48턴 임기완주).
   - `states.json` — 상태이상 5개(경제침체·전쟁위기·가짜뉴스확산·탄핵정국·AI의존), 문서의 정확한 발생조건·지속·효과 수치.
   - `cards.json` — 우선 튜토리얼 5장(TUT_001~TUT_005)만. 톤은 블랙코미디 딜레마. (80장 전체는 나중에 설계문서 받으면 입력)
3. `Assets/Scripts/Core/DataLoader.cs` 생성 — JSON을 런타임 로드·역직렬화(StreamingAssets 또는 Resources 중 적절한 방식, 이유 설명).
4. 검증 — EditMode 테스트나 임시 부트스트랩으로 데이터를 로드해 카드/엔딩/상태 개수와 파싱 에러 유무를 Console에 출력.

## 제약
- 모든 카드/엔딩/상태 텍스트·수치는 JSON에만. 코드/UI 하드코딩 금지.
- 지표명 people/market/security/trust 변경 금지.
- 실제 정치인·정당·국가명 금지. 명백한 정답/악답 선택지 금지(딜레마).
- 새 패키지 추가 금지.

## 작업 후 보고
- 생성/수정 파일, 실행·테스트 방법, 컴파일/빌드 결과, **확정된 JSON 스키마**(A가 엔진을 이 스키마에 맞춰 만들 수 있게), 남은 TODO.

진행은 (1) 저장소 구조 파악 → (2) 짧은 구현 계획 제시 → (3) 승인 후 코드 작성 순으로. **계획을 먼저 보여줘.**

---

## 다음 작업(참고, B 2번째 명령 예고)
데이터가 자리잡으면 → UI 셸: 카드 1장 표시(인물·상황·좌/우 선택지) + 4대 지표 바 + 결과 텍스트 + 엔딩 화면 + 다시시작. A의 GameManager 공개 상태가 아직 없으면 더미 GameState로 바인딩해두고, 엔진 완성 후 연결.
