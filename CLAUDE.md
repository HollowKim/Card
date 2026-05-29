# CLAUDE.md — Card 프로젝트 가드레일 (Claude Code 자동 로드)

> Claude Code는 작업 시작 시 이 파일을 먼저 읽는다. 이 게임은 **Unity 프로젝트**다. React/TS로 만들지 말 것.

## Project
Reigns식 **현대 대통령 생존 카드게임 MVP** (블랙코미디 풍자, 진지한 정치 시뮬레이터 아님).
플레이어는 가상 현대국가 대통령이 되어 좌/우 결정을 내리고 4대 지표를 관리하며 48턴 임기 생존을 노린다.

## Stack (고정)
- **Unity 6000.3.5f2 (C#)**, URP 2D, Input System, uGUI.
- 실행 = Unity Play 모드 / Build. (npm/React/TS/웹 아님 — 절대 도입 금지.)

## 권위 있는 설계 문서 (구현/변경 전 반드시 읽기)
- `docs/codex_prompts_reigns_president_mvp.md` (작업 지시·Task 1~7)
- `docs/reigns_president_step2_to_10_design.md` (카드 80장·엔딩·상태이상 원본 — 있으면)
이 문서들이 stats·cards·endings·status·tone·범위의 source of truth.

## Core Stats (정확히 이 4개, 이름 변경 금지)
people(국민) / market(시장) / security(안보) / trust(신뢰). 초기값 전부 50, 범위 0~100.
- 지표 <= 0 → 해당 하한 엔딩, 지표 >= 100 → 해당 상한 엔딩, 48턴 생존 → 임기완주 엔딩.
- 엔딩 우선순위: 지표 실패 > 특수 > 임기완주.

## Tone
현대 사회풍자 · 블랙코미디 · 가상 국가 · 약간 과장 · 읽기 쉽고 장난기. 모든 카드는 딜레마여야 함("정말 고민될 선택인가?").
금지: 실제 정치인/정당/국가명, 당파 프레이밍, 뉴스처럼 진지한 문체, 명백한 정답/악답.

## Architecture (데이터/로직/UI 분리)
```
Assets/
  Scripts/
    Game/   DataTypes.cs(StatKey·GameCard·CardChoice·Ending·StatusEffect)
            GameConstants.cs  GameState.cs  GameEngine.cs  CardSelector.cs  StatusEffectSystem.cs
    Core/   GameManager.cs  DataLoader.cs
    UI/     StatBarView  CardView  ChoiceButton  EndingScreen  StatusEffectListView  DebugPanel
  Data/     cards.json  endings.json  states.json
  Prefabs/  Scenes/Main.unity
```
- 게임 규칙 = `Scripts/Game`. 카드/엔딩/상태 콘텐츠 = `Assets/Data/*.json` (코드·UI 하드코딩 금지).
- UI 컴포넌트는 데이터를 받아 렌더만. 로직을 UI에 넣지 말 것.

## Data Rules
- 카드 ID는 안정적. 접두사: TUT(튜토) ECO(경제) POP(국민) SEC(안보) TRU(신뢰) SAT(풍자) AI(AI메타) END(엔딩) STA(상태).

## 2인 협업 규칙 (충돌 방지)
- A = 시스템·엔진(`Scripts/Game`의 GameState/GameEngine/CardSelector/StatusEffectSystem, Core, DebugPanel).
- B = 콘텐츠·UI(`Assets/Data/*.json`, `Scripts/UI`, `Prefabs`, `Scenes`).
- 씬(.unity)·프리팹은 B만 수정. A는 순수 C#만.
- 타입 파일 분리: `DataTypes.cs`(B 소유) / `GameState.cs`+엔진(A 소유) → 공유파일 충돌 회피.
- 브랜치 `feat/engine`(A)·`feat/content-ui`(B), 작게 자주 머지. `.meta`는 항상 함께 커밋.

## Quality Bar (작업 끝내기 전)
- 컴파일 에러 0, Play 모드 진입 가능, 빌드 가능.
- 한 회차가 지표 실패 또는 48턴으로 끝날 수 있는지 확인.
- 변경 파일·남은 TODO 보고.

## Do Not
다른 게임 컨셉으로 바꾸지 말 것 · 4대 지표명 변경 금지 · 진지한 정책 시뮬로 만들지 말 것 · 카드 데이터를 UI/코드에 하드코딩 금지 · 불필요한 패키지·의존성 추가 금지 · 한 번에 여러 Task를 몰아서 하지 말 것(하나씩).
