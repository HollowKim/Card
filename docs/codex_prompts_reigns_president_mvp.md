# Codex 작업 지시문 모음 - Reigns 현대 대통령 생존 카드 게임 MVP

**문서 목적:**  
Codex에게 `Reigns식 현대 대통령 생존 카드 게임` MVP 프로토타입 제작을 지시하기 위한 통합 프롬프트 모음

**사용 순서:**

```text
0. docs/reigns_president_step2_to_10_design.md 추가
1. AGENTS.md 추가
2. Codex 첫 지시 프롬프트 실행
3. Task 1: 기본 게임 루프 구현
4. Task 2: 엔딩 9개 구현
5. Task 3: 상태이상 시스템 구현
6. Task 4: 카드 데이터 80장 입력
7. Task 5: 카드 선택 로직 개선
8. Task 6: 디버그 패널 구현
9. Task 7: 플레이 테스트용 UX 정리
10. 최종 검수 프롬프트 실행
```

---

# 0. 먼저 준비할 파일

## 0-1. 기획 문서 위치

기존에 만든 기획 MD 파일을 프로젝트에 아래 경로로 넣는다.

```text
docs/reigns_president_step2_to_10_design.md
```

---

# 1. AGENTS.md에 넣을 내용

레포지토리 최상단에 `AGENTS.md` 파일을 만들고 아래 내용을 붙여넣는다.

```md
# AGENTS.md

## Project

This repository contains an MVP prototype for a Reigns-like modern president survival card game.

The game is a black-comedy survival card game, not a serious political simulator.

Core concept:

> A president survival card game for an age with no correct answers.

The player becomes the president of a fictional modern country, makes left/right decisions, manages four stats, and tries to survive a 48-turn term.

---

## Authoritative Design Documents

Before implementing or changing gameplay, read:

- `docs/reigns_president_step2_to_10_design.md`

Design documents are the source of truth for:

- stats
- cards
- endings
- status effects
- tone
- content restrictions
- MVP scope

---

## Core Stats

Use exactly these four stats:

- people: 국민
- market: 시장
- security: 안보
- trust: 신뢰

Initial values:

```ts
people = 50
market = 50
security = 50
trust = 50
```

Valid range:

```ts
0 <= stat <= 100
```

If a stat reaches 0 or below, trigger the corresponding low-stat ending.  
If a stat reaches 100 or above, trigger the corresponding high-stat ending.

---

## Game Tone

The tone should be:

- modern social satire
- black comedy
- fictional modern country
- slightly exaggerated
- readable and playful
- not a direct political statement

Avoid:

- real politicians
- real parties
- real countries as direct targets
- real-world partisan framing
- overly serious news-like writing
- one-sided moral choices

Every card should create a dilemma.

The main review question is:

> Is this choice genuinely worth thinking about?

---

## MVP Scope

Do not overbuild.

The MVP needs:

- card display
- left/right choices
- stat changes
- turn progression
- status effects
- ending detection
- restart
- simple debug display
- separated data files

The MVP does not need:

- backend
- login
- save system
- monetization
- animation polish
- sound
- localization framework
- online ranking
- complex meta-progression

---

## Code Architecture

Separate game logic from UI.

Preferred structure:

```text
src/
  game/
    types.ts
    engine.ts
    cardSelector.ts
  data/
    cards.ts
    endings.ts
    states.ts
  components/
```

Game rules should live in `src/game`.

Card, ending, and status effect content should live in `src/data`.

React components should not contain hardcoded game data.

---

## Data Rules

Cards must use stable IDs.

Prefix rules:

- TUT: tutorial/opening
- ECO: market/economy
- POP: people/society
- SEC: security/diplomacy
- TRU: trust/politics
- SAT: satire/random
- AI: AI meta
- END: ending
- STA: status effect

---

## Quality Bar

Before finishing a task:

- run build
- fix TypeScript errors
- ensure the app can start locally
- check that a full run can end by stat failure or 48-turn success
- report changed files and remaining TODOs

---

## Do Not

Do not invent a different game concept.  
Do not rename the four core stats.  
Do not turn the game into a serious policy simulator.  
Do not put real-world party politics into card text.  
Do not hardcode cards inside UI components.  
Do not add unnecessary dependencies unless they clearly help the MVP.
```

---

# 2. Codex 첫 지시 프롬프트

AGENTS.md와 docs 파일을 넣은 뒤, Codex 첫 대화에 아래를 붙여넣는다.

```md
이 저장소에서 Reigns식 현대 대통령 생존 카드 게임의 MVP 프로토타입을 제작하려고 한다.

작업 시작 전에 반드시 아래 문서를 먼저 읽어라.

- `AGENTS.md`
- `docs/reigns_president_step2_to_10_design.md`

이번 프로젝트의 목표는 완성 게임이 아니라, 테스트 가능한 1차 MVP 프로토타입이다.

핵심 사양:

- 장르: Reigns식 좌우 선택형 블랙코미디 생존 카드 게임
- 플레이어 역할: 가상의 현대국가 대통령
- 핵심 지표: 국민 / 시장 / 안보 / 신뢰
- 내부 stat key: people / market / security / trust
- 초기 지표: 전부 50
- 지표 범위: 0~100
- 1턴 = 1개월
- 1회차 = 최대 48턴
- 지표가 0 이하 또는 100 이상이면 엔딩 발생
- 48턴 생존 시 임기완주 엔딩 발생

필수 구현:

- 카드 1장 표시
- 좌/우 선택 버튼
- 선택에 따른 지표 변화
- 튜토리얼 카드 5장 고정 순서 등장
- 이후 일반 카드 랜덤 등장
- 같은 회차 내 카드 중복 방지
- 상태이상 표시 및 일부 효과 적용
- 기본 엔딩 9개
- 엔딩 화면
- 다시 시작 버튼
- 간단한 디버그 패널
- 카드/엔딩/상태이상 데이터 파일 분리
- 게임 로직과 UI 컴포넌트 분리

절대 하지 말 것:

- 실제 정치인, 실제 정당, 실제 국가명을 넣지 말 것
- 특정 이념을 옹호하거나 비난하지 말 것
- 4대 지표명을 임의 변경하지 말 것
- 카드 데이터를 UI 컴포넌트에 하드코딩하지 말 것
- 서버, 로그인, 저장, 랭킹, 과한 애니메이션은 이번 MVP에서 제외할 것

작업 방식:

1. 먼저 저장소 구조를 파악하라.
2. 현재 프로젝트 스택을 확인하라.
3. 구현 계획을 짧게 작성하라.
4. 그 다음 코드 수정을 진행하라.
5. 작업 완료 후 아래 항목을 보고하라.

완료 보고에 포함할 것:

- 구현한 기능 목록
- 생성/수정한 주요 파일
- 실행 방법
- 빌드/테스트 결과
- 남은 TODO
```

---

# 3. Task 1 — 기본 게임 루프 구현

```md
Task 1. 기본 게임 루프를 구현해줘.

작업 전에 반드시 `AGENTS.md`와 `docs/reigns_president_step2_to_10_design.md`를 다시 확인해라.

목표:

- React + TypeScript 기반으로 실행 가능한 앱 구성
- 4대 지표 구현
  - people: 국민
  - market: 시장
  - security: 안보
  - trust: 신뢰
- 초기값 전부 50
- 현재 턴 표시
- 최대 48턴
- 카드 1장 표시
- 좌/우 선택 버튼
- 선택 시 지표 변화
- 다음 카드 등장
- 지표가 0 이하 또는 100 이상이면 엔딩 발생
- 48턴 도달 시 임기완주 엔딩 발생
- 다시 시작 버튼 구현

카드는 우선 테스트용 샘플 카드 몇 장만 넣어도 된다.  
단, 카드 데이터는 반드시 `src/data/cards.ts` 같은 데이터 파일로 분리해라.

권장 파일 구조:

```text
src/
  App.tsx
  main.tsx
  game/
    types.ts
    constants.ts
    engine.ts
    cardSelector.ts
  data/
    cards.ts
    endings.ts
    states.ts
  components/
    StatBar.tsx
    CardView.tsx
    ChoiceButton.tsx
    EndingScreen.tsx
    StatusEffectList.tsx
    DebugPanel.tsx
```

완료 조건:

- `npm install`
- `npm run dev`
- `npm run build`

위 흐름이 가능해야 한다.

작업 완료 후 다음을 보고해라.

- 구현한 기능
- 생성/수정한 파일
- 실행 방법
- 빌드 결과
- 남은 TODO
```

---

# 4. Task 2 — 엔딩 9개 구현

```md
Task 2. 기본 엔딩 9개를 구현해줘.

기획 문서 기준:

- `docs/reigns_president_step2_to_10_design.md`의 Step 6을 참고하라.

엔딩 데이터는 반드시 `src/data/endings.ts` 같은 데이터 파일로 분리해라.

구현할 엔딩:

1. 국민 0 이하: 광장의 밤
2. 국민 100 이상: 모두의 대통령
3. 시장 0 이하: 검은 월요일
4. 시장 100 이상: 재벌공화국
5. 안보 0 이하: 무너진 국경
6. 안보 100 이상: 장군들의 아침
7. 신뢰 0 이하: 헌정 붕괴
8. 신뢰 100 이상: 유리궁전
9. 48턴 생존: 임기완주

엔딩 데이터에는 최소한 다음 필드를 포함해라.

```ts
type Ending = {
  id: string;
  name: string;
  type: "low_stat" | "high_stat" | "success" | "special";
  conditionDescription: string;
  body: string;
  evaluation: string;
};
```

엔딩 화면에는 다음 정보를 표시해라.

- 엔딩명
- 엔딩 본문
- 정권 평가
- 생존 턴 수
- 최종 지표
- 다시 시작 버튼

엔딩 체크 우선순위:

1. 지표 실패 엔딩
2. 특수 엔딩
3. 임기완주 엔딩

즉, 48턴째에 지표가 동시에 0 이하 또는 100 이상이 되면 지표 실패 엔딩이 먼저 나와야 한다.

작업 완료 후 다음을 보고해라.

- 구현한 엔딩 목록
- 엔딩 조건 처리 방식
- 수정한 파일
- 빌드 결과
- 남은 TODO
```

---

# 5. Task 3 — 상태이상 시스템 구현

```md
Task 3. 상태이상 시스템을 구현해줘.

기획 문서 기준:

- `docs/reigns_president_step2_to_10_design.md`의 Step 7을 참고하라.

구현할 MVP 상태이상 5개:

1. 경제침체
2. 전쟁위기
3. 가짜뉴스 확산
4. 탄핵정국
5. AI 의존

상태이상 데이터는 반드시 `src/data/states.ts` 같은 데이터 파일로 분리해라.

상태이상 데이터 타입은 최소한 다음 구조를 참고해라.

```ts
type GameStateEffect = {
  id: string;
  name: string;
  description: string;
  duration: number | "untilCleared" | "run";
  perTurnEffect?: {
    interval?: number;
    statChange?: Partial<Record<"people" | "market" | "security" | "trust", number>>;
    randomPeopleDelta?: [number, number];
  };
};
```

상태이상별 요구사항:

## 경제침체

- 발생 조건: market 25 이하
- 지속: 6턴
- 효과: 3턴마다 market -5, people -3

## 전쟁위기

- 발생 조건: security 25 이하
- 지속: 5턴
- 효과: 매 턴 market -3, people -2

## 가짜뉴스 확산

- 발생 조건: trust 25 이하
- 지속: 6턴
- 효과: 매 턴 trust -3, people 랜덤 -3~+3

## 탄핵정국

- 발생 조건: trust 20 이하 AND people 35 이하
- 지속: 해제 전까지
- 효과: 매 턴 trust -2

## AI 의존

- 발생 조건: AI 조언 수용 누적 2회 이상
- 지속: 회차 종료까지
- 효과: AI 카드 등장률 증가
- 이번 MVP에서 카드 가중치 구현이 아직 어렵다면 상태 표시까지만 먼저 구현해도 된다.

구현 요구사항:

- 활성 상태이상은 게임 상태에 저장
- 이미 활성화된 상태는 중복 추가하지 않음
- 지속 턴 관리
- 매 턴 효과 적용
- 상태이상 UI 표시
- 상태이상으로 지표가 0 이하 또는 100 이상이 되면 엔딩 발생

작업 완료 후 다음을 보고해라.

- 구현한 상태이상 목록
- 상태 발생/종료 로직
- 수정한 파일
- 수동 테스트 방법
- 빌드 결과
- 남은 TODO
```

---

# 6. Task 4 — 카드 데이터 80장 입력

```md
Task 4. MVP 카드 80장을 데이터 파일에 입력해줘.

기획 문서 기준:

- `docs/reigns_president_step2_to_10_design.md`의 Step 5를 참고하라.

요구사항:

- Step 5의 MVP 카드 80장을 전부 `src/data/cards.ts`에 옮겨라.
- 카드 ID는 문서와 동일하게 유지해라.
- 카테고리도 문서와 동일하게 유지해라.
- 등장 인물, 상황 텍스트, 좌우 선택지, 좌우 지표 변화량을 반영해라.
- 카드 데이터는 UI 컴포넌트에 하드코딩하지 말고 데이터 파일에만 둬라.
- AI 카드에서 AI 조언을 수용하는 선택지는 `aiDependencyDelta: 1` 또는 그에 준하는 필드로 처리해라.
- 상태이상을 직접 부여해야 하는 카드가 있다면 `addStates` 필드를 사용해라.
- TypeScript 타입 오류가 없도록 처리해라.

카드 타입은 최소한 다음 구조를 참고해라.

```ts
type StatKey = "people" | "market" | "security" | "trust";

type StatChange = Partial<Record<StatKey, number>>;

type CardChoice = {
  label: string;
  resultText: string;
  statChange: StatChange;
  addStates?: string[];
  removeStates?: string[];
  aiDependencyDelta?: number;
  nextCardId?: string;
  endingId?: string;
};

type GameCard = {
  id: string;
  category: "TUT" | "ECO" | "POP" | "SEC" | "TRU" | "SAT" | "AI";
  character: string;
  text: string;
  left: CardChoice;
  right: CardChoice;
  appearCondition?: unknown;
  excludeCondition?: unknown;
  tags?: string[];
};
```

완료 조건:

- 카드 80장이 모두 데이터 파일에 존재
- 카드 ID 중복 없음
- 빌드 성공
- UI에서 카드 데이터가 정상 표시됨

작업 완료 후 다음을 보고해라.

- 입력한 카드 수
- 카테고리별 카드 수
- 수정한 파일
- 타입/빌드 결과
- 남은 TODO
```

---

# 7. Task 5 — 카드 선택 로직 개선

```md
Task 5. 카드 선택 로직을 개선해줘.

기획 문서 기준:

- `docs/reigns_president_step2_to_10_design.md`의 Step 8을 참고하라.

요구사항:

1. TUT_001~TUT_005는 첫 5턴에 고정 순서로 등장해야 한다.
2. 6턴부터는 일반 카드 풀에서 랜덤 등장해야 한다.
3. 같은 회차 안에서는 이미 등장한 카드는 다시 등장하지 않아야 한다.
4. 카드 풀이 부족한 경우에는 graceful fallback 처리해라.
5. AI 의존 상태가 활성화되어 있으면 AI 카드 등장률이 증가하도록 구조를 만들어라.
6. 경제침체, 전쟁위기, 가짜뉴스 확산, 탄핵정국 같은 상태가 활성화되어 있으면 관련 카테고리/태그 카드의 등장 확률을 높일 수 있는 구조를 만들어라.
7. 카드 선택 로직은 UI 컴포넌트가 아니라 `src/game/cardSelector.ts`에 둬라.

권장 방식:

- 카드 데이터에 `tags` 필드를 활용
- 상태이상별 weight bonus를 정의
- 랜덤 선택 시 weight 기반으로 카드 선택
- 단순 MVP라면 일단 구조만 만들어두고, 기본 weight는 1로 처리해도 됨

완료 조건:

- 튜토리얼 카드 5장 고정 순서 정상 작동
- 일반 카드 랜덤 등장
- 같은 카드 중복 등장 방지
- AI 의존 상태에서 AI 카드 등장 확률 증가
- 빌드 성공

작업 완료 후 다음을 보고해라.

- 카드 선택 규칙
- 중복 방지 방식
- 가중치 처리 방식
- 수정한 파일
- 빌드 결과
- 남은 TODO
```

---

# 8. Task 6 — 디버그 패널 구현

```md
Task 6. MVP 플레이 테스트를 위한 디버그 패널을 구현해줘.

목적:

- 기획자가 카드 흐름, 지표 변화, 엔딩 조건, 상태이상을 빠르게 테스트할 수 있게 한다.

디버그 패널 표시 항목:

- 현재 턴
- 현재 카드 ID
- 등장한 카드 수
- 활성 상태이상
- AI 의존도
- 현재 지표 수치
- 현재 엔딩 여부

가능하면 추가할 개발용 버튼:

- people -20
- market -20
- security -20
- trust -20
- people +20
- market +20
- security +20
- trust +20
- 45턴으로 이동
- 랜덤 카드 강제 선택 또는 다음 카드 강제 갱신
- 상태이상 강제 부여

주의사항:

- 디버그 패널은 테스트용이므로 게임 화면과 구분되게 표시해라.
- 나중에 쉽게 제거하거나 숨길 수 있게 컴포넌트로 분리해라.
- 가능하면 `import.meta.env.DEV` 같은 개발 환경 조건으로 표시해라.

완료 조건:

- 디버그 패널에서 현재 게임 상태를 확인할 수 있음
- 버튼을 통해 엔딩 조건을 빠르게 테스트할 수 있음
- 빌드 성공

작업 완료 후 다음을 보고해라.

- 추가한 디버그 기능
- 수정한 파일
- 테스트 방법
- 빌드 결과
- 남은 TODO
```

---

# 9. Task 7 — 플레이 테스트용 UX 정리

```md
Task 7. 1차 플레이 테스트용 UX를 정리해줘.

목표:

아름다운 UI가 아니라, 기획자가 5~10분 플레이 테스트를 진행할 수 있는 수준의 명확한 UI를 만든다.

개선 요구사항:

- 현재 턴과 남은 임기 표시
- 4대 지표가 한눈에 보이도록 표시
- 지표가 15 이하 또는 85 이상일 때 위험 상태처럼 보이도록 표시
- 카드 영역을 중앙에 배치
- 등장 인물, 상황 텍스트, 좌우 선택지를 명확히 구분
- 선택 후 결과 텍스트를 짧게 보여주기
- 활성 상태이상을 명확히 표시
- 엔딩 화면 가독성 개선
- 다시 시작 버튼 명확히 표시

디자인 톤:

- 현대적
- 미니멀
- 블랙코미디 느낌
- 과하게 화려하지 않게
- 테스트용이지만 너무 투박하지 않게

주의사항:

- UI 개선 중 게임 로직을 컴포넌트에 넣지 말 것
- 카드/엔딩/상태 데이터는 그대로 data 파일에 둘 것
- 실제 정치인/정당/국가명은 사용하지 말 것

완료 후 다음을 보고해라.

- 개선한 UI 요소
- 수정한 파일
- 실행 방법
- 빌드 결과
- 남은 TODO
```

---

# 10. 최종 검수 프롬프트

Task 1~7까지 끝나면 마지막으로 아래를 실행한다.

```md
최종 검수를 진행해줘.

`AGENTS.md`와 `docs/reigns_president_step2_to_10_design.md`를 기준으로 현재 MVP 구현이 기획 의도와 맞는지 확인하고, 문제가 있으면 직접 수정해라.

검수 항목:

1. 4대 지표가 people/market/security/trust로 정확히 구현됐는가?
2. UI 표시명이 국민/시장/안보/신뢰로 되어 있는가?
3. 초기값이 모두 50인가?
4. 지표 범위가 0~100인가?
5. 지표가 0 이하가 되면 하한 엔딩이 발생하는가?
6. 지표가 100 이상이 되면 상한 엔딩이 발생하는가?
7. 48턴 도달 시 임기완주 엔딩이 발생하는가?
8. 엔딩 우선순위가 지표 실패 > 특수 > 임기완주 순서인가?
9. 튜토리얼 카드 TUT_001~TUT_005가 첫 5턴에 고정 순서로 등장하는가?
10. 6턴부터 일반 카드가 랜덤 등장하는가?
11. 같은 회차에서 카드가 반복 등장하지 않는가?
12. 카드 데이터가 UI 컴포넌트에 하드코딩되어 있지 않은가?
13. 엔딩 데이터가 data 파일에 분리되어 있는가?
14. 상태이상 데이터가 data 파일에 분리되어 있는가?
15. 게임 로직이 components가 아니라 game 폴더에 분리되어 있는가?
16. 상태이상 5개가 구현되어 있는가?
17. AI 의존도가 누적되는가?
18. AI 의존 상태에서 AI 카드 등장률 증가 구조가 있는가?
19. 실제 정치인/정당/국가명이 카드나 UI에 들어가 있지 않은가?
20. 카드 선택지가 명백한 정답/악답으로 구성되어 있지 않은가?
21. 디버그 패널로 엔딩 조건 테스트가 가능한가?
22. `npm run build`가 성공하는가?

검수 후 아래 양식으로 보고해라.

## 검수 결과

- 통과한 항목:
- 수정한 항목:
- 남은 이슈:
- 빌드 결과:
- 다음 추천 작업:
```

---

# 11. 추천 실행 순서 요약

```text
0. docs/reigns_president_step2_to_10_design.md 추가
1. AGENTS.md 추가
2. Codex 첫 지시 프롬프트 실행
3. Task 1: 기본 게임 루프 구현
4. Task 2: 엔딩 9개 구현
5. Task 3: 상태이상 시스템 구현
6. Task 4: 카드 데이터 80장 입력
7. Task 5: 카드 선택 로직 개선
8. Task 6: 디버그 패널 구현
9. Task 7: 플레이 테스트용 UX 정리
10. 최종 검수 프롬프트 실행
```

---

# 12. Codex 작업 시 주의사항

## 한 번에 너무 많이 시키지 말 것

Codex에게 모든 작업을 한 번에 맡기면 구현 범위가 흔들릴 수 있다.  
반드시 Task 1부터 순서대로 진행하는 것을 권장한다.

## 각 Task 완료 후 확인할 것

```text
- 빌드가 되는가?
- 지표가 정상 변화하는가?
- 카드 데이터가 분리되어 있는가?
- 엔딩이 발생하는가?
- 기획 문서의 방향과 다르게 구현한 부분은 없는가?
```

## 문제가 생기면 바로 다음 프롬프트로 수정 요청

예시:

```md
방금 구현 결과에서 카드 데이터가 UI 컴포넌트에 일부 하드코딩되어 있다.
AGENTS.md의 Code Architecture 기준에 맞게 `src/data/cards.ts`로 모두 분리하고,
컴포넌트는 데이터만 받아서 렌더링하도록 수정해줘.
```

---

# 13. 최종 목표

이번 Codex 작업의 최종 목표는 다음이다.

```text
플레이 가능한 1차 MVP
+
카드/엔딩/상태이상 데이터 분리
+
지표 기반 엔딩
+
48턴 임기완주
+
디버그 테스트 가능
+
나중에 카드와 시스템을 확장하기 쉬운 구조
```

이 단계가 완료되면 다음 작업은 다음과 같다.

```text
1. 실제 플레이 테스트
2. 카드 선택률/엔딩 도달률 확인
3. 문제 카드 수정
4. 상태이상 체감 강화
5. AI 메타 스토리 확장
```
