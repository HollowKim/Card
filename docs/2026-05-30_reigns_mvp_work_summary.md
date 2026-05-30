# 2026-05-30 Reigns President MVP 작업 정리

## 작업 범위

오늘 작업은 협업자가 추가한 JSON 데이터 계층과 기존 엔진 MVP 코드를 통합하고, 실제 플레이 가능한 MVP 흐름을 만드는 데 집중했다.

## 구현 내용

### 데이터 통합

- `Assets/Scripts/Game/DataTypes.cs`의 JSON 역직렬화 타입을 `ReignsPresident.Data.Dto` 네임스페이스로 격리했다.
- 전역 `GameCard`, `StatKey`, `Ending` 타입과 `ReignsPresident.Game` 타입이 충돌하던 문제를 제거했다.
- `Assets/Scripts/Core/DataLoader.cs`에 DTO -> 런타임 엔진 타입 변환 계층을 추가했다.
- 런타임 카드 데이터는 `Resources/Data/cards_source.csv`가 있으면 CSV를 우선 사용하고, 없으면 기존 `cards.json`을 fallback으로 사용한다.

### 카드 데이터

- `Assets/Resources/Data/cards_source.csv`를 추가했다.
- MVP 카드 80장을 CSV 원본으로 작성했다.
- 구성:
  - `TUT`: 5장
  - `ECO`: 15장
  - `POP`: 15장
  - `SEC`: 15장
  - `TRU`: 15장
  - `SAT`: 10장
  - `AI`: 5장
- 카드 ID 중복 없음 확인.

### 엔진 통합

- `ReignsEngine` 기본 생성자가 하드코딩 DB 대신 CSV/JSON 로더를 통해 데이터를 받도록 수정했다.
- 엔딩 ID와 상태이상 ID를 JSON/CSV 데이터 기준으로 통일했다.
- 주요 ID:
  - `END_PEOPLE_LOW`
  - `END_MARKET_LOW`
  - `END_SECURITY_LOW`
  - `END_TRUST_LOW`
  - `END_TERM_COMPLETE`
  - `STA_RECESSION`
  - `STA_WAR`
  - `STA_FAKENEWS`
  - `STA_IMPEACH`
  - `STA_AI`

### UI/부트스트랩

- `ReignsGameBootstrap`을 추가했다.
- 씬에 별도 프리팹을 붙이지 않아도 Play 시 자동으로 게임 엔진과 UI가 생성되도록 했다.
- `ReignsGameView`를 추가했다.
- 포함 기능:
  - 현재 턴 표시
  - 카드 ID/등장인물/본문 표시
  - 좌/우 선택 버튼
  - 4개 스탯 바 표시
  - 상태이상 표시
  - 엔딩 패널 표시
  - Restart 버튼

### 데이터 검증

- `DataValidator`와 `DataValidationAutoRun`을 새 데이터 흐름에 맞게 갱신했다.
- 검증 대상이 DTO JSON만이 아니라 실제 런타임 카드 데이터(`JsonGameData`) 기준이 되도록 수정했다.

## 검증 결과

- `dotnet build Card.sln` 성공.
- CSV 카드 수 확인:
  - `count=80`
  - `duplicates=0`
  - 카테고리 분포: `TUT:5, ECO:15, POP:15, SEC:15, TRU:15, SAT:10, AI:5`
- 엔진 smoke test 통과:
  - 스탯 실패 엔딩: `END_PEOPLE_LOW`
  - 48턴 완주 엔딩: `END_TERM_COMPLETE`

## 남은 확인 사항

- Unity Editor Play Mode에서 실제 UI 렌더링과 버튼 입력 확인이 필요하다.
- 현재 환경에서는 Unity MCP 인스턴스가 연결되지 않았고, 배치모드는 동일 프로젝트가 이미 열려 있어 직접 실행 검증은 하지 못했다.
- UI 레이아웃은 런타임 생성 방식이라 실제 화면에서 긴 텍스트 줄바꿈과 해상도별 배치를 확인해야 한다.
- `ProjectSettings/*`, `.idea`, `.vsconfig` 변경은 오늘 작업 커밋 범위에서 제외한다.
