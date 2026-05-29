using System.Collections.Generic;
using ReignsPresident.Game;

namespace ReignsPresident.Data
{
    public static class CardDatabase
    {
        public static List<GameCard> CreateCards()
        {
            return new List<GameCard>
            {
                new GameCard(
                    "TUT_001",
                    CardCategory.TUT,
                    "비서실장",
                    "취임사가 곧 시작됩니다. 국민들은 대통령님의 첫 문장을 기다리고 있습니다.",
                    new CardChoice("분열을 끝내겠습니다.", "국민은 차분한 메시지에 안도했다.", new StatChange(people: 5, trust: 3)),
                    new CardChoice("낡은 질서를 바꾸겠습니다.", "개혁파는 환호했지만 시장은 긴장했다.", new StatChange(people: -2, market: -2, trust: 5)),
                    new[] { "opening", "trust", "people" }),
                new GameCard(
                    "TUT_002",
                    CardCategory.TUT,
                    "국무총리",
                    "첫 국정방향을 정해야 합니다. 시장은 경제 대책을, 시민들은 생활 안정을 원합니다.",
                    new CardChoice("경제회복부터.", "기업과 시장은 움직였지만 시민들은 뒷전이라는 말을 꺼냈다.", new StatChange(people: -3, market: 8)),
                    new CardChoice("국민통합부터.", "시민들은 호응했지만 경제팀은 계산기를 두드렸다.", new StatChange(people: 8, market: -3)),
                    new[] { "opening", "economy", "people" }),
                new GameCard(
                    "TUT_003",
                    CardCategory.TUT,
                    "비서실장",
                    "참모들은 안정 운영을 권합니다. 하지만 지지층은 빠른 개혁을 기대하고 있습니다.",
                    new CardChoice("속도를 낮춘다.", "정국은 안정됐지만 지지층의 채팅방은 조용해졌다.", new StatChange(people: -3, trust: 4)),
                    new CardChoice("개혁을 밀어붙인다.", "지지층은 들썩였고 관료 조직은 표정을 감췄다.", new StatChange(people: 5, trust: -4)),
                    new[] { "opening", "politics", "trust" }),
                new GameCard(
                    "TUT_004",
                    CardCategory.TUT,
                    "언론특보",
                    "첫 기자회견입니다. 경제 상황이 좋지 않다는 질문이 나올 겁니다.",
                    new CardChoice("있는 그대로 말한다.", "솔직함은 신뢰를 얻었지만 시장은 대통령의 표정을 분석했다.", new StatChange(market: -3, trust: 6)),
                    new CardChoice("자신감을 보여준다.", "시장은 잠시 웃었고 기자들은 오래 웃었다.", new StatChange(market: 4, trust: -5)),
                    new[] { "opening", "media", "market", "trust" }),
                new GameCard(
                    "TUT_005",
                    CardCategory.TUT,
                    "인사수석",
                    "내각을 구성해야 합니다. 전문가 중심으로 가면 안정적이지만, 대표성이 부족하다는 말이 나올 수 있습니다.",
                    new CardChoice("전문가로 채운다.", "정책표는 정돈됐지만 회의실 사진은 지나치게 비슷했다.", new StatChange(people: -3, market: 4, trust: 4)),
                    new CardChoice("세대와 지역을 안배한다.", "사진은 좋아졌지만 검증팀의 커피 소비가 늘었다.", new StatChange(people: 5, trust: -2)),
                    new[] { "opening", "trust", "people" }),
                new GameCard(
                    "ECO_001",
                    CardCategory.ECO,
                    "경제부총리",
                    "물가가 빠르게 오르고 있습니다. 금리를 올리면 물가는 잡히겠지만 가계 부담이 커집니다.",
                    new CardChoice("금리를 동결한다.", "시민들은 숨을 돌렸지만 물가 뉴스는 더 길어졌다.", new StatChange(people: 4, market: -7, trust: -2)),
                    new CardChoice("금리를 올린다.", "시장은 안도했고 대출자는 대통령 이름을 외웠다.", new StatChange(people: -6, market: 7, trust: 2)),
                    new[] { "economy", "market" }),
                new GameCard(
                    "ECO_002",
                    CardCategory.ECO,
                    "대기업 총수",
                    "투자를 늘리려면 법인세를 낮춰야 합니다. 대신 특혜 논란은 감수하셔야 합니다.",
                    new CardChoice("세율을 유지한다.", "특혜 논란은 피했지만 투자계획서는 얇아졌다.", new StatChange(market: -5, trust: 3)),
                    new CardChoice("법인세를 낮춘다.", "공장 부지는 넓어졌고 댓글창도 넓어졌다.", new StatChange(people: -4, market: 8, trust: -5)),
                    new[] { "economy", "market", "trust" }),
                new GameCard(
                    "POP_001",
                    CardCategory.POP,
                    "청년대표",
                    "청년 주거비가 다시 올랐습니다. 공공임대를 늘리면 숨통은 트이지만 시장은 얼어붙을 수 있습니다.",
                    new CardChoice("시장에 맡긴다.", "부동산 업계는 고개를 끄덕였고 청년들은 이삿짐 앱을 지웠다.", new StatChange(people: -7, market: 5, trust: -3)),
                    new CardChoice("공공임대를 늘린다.", "입주 대기자는 박수를 쳤고 예산표는 울었다.", new StatChange(people: 7, market: -5, trust: 2)),
                    new[] { "people", "housing", "market" }),
                new GameCard(
                    "SEC_001",
                    CardCategory.SEC,
                    "국방장관",
                    "접경지에서 무력 충돌이 발생했습니다. 외교 채널을 열 수 있지만 약하게 보일 수 있습니다.",
                    new CardChoice("외교로 대응한다.", "전쟁 위험은 낮아졌지만 강경파는 마이크를 잡았다.", new StatChange(people: 2, security: -5, trust: 3)),
                    new CardChoice("병력을 전진배치한다.", "안보 지표는 올랐고 시장은 주말에도 열렸다.", new StatChange(market: -5, security: 8, trust: -3)),
                    new[] { "security", "diplomacy" }),
                new GameCard(
                    "TRU_001",
                    CardCategory.TRU,
                    "언론특보",
                    "장관 후보자에게 의혹이 제기됐습니다. 임명을 강행하면 국정 속도는 유지됩니다.",
                    new CardChoice("철회한다.", "도덕성은 지켰지만 내부 회의는 얼어붙었다.", new StatChange(people: 2, trust: 6, market: -2)),
                    new CardChoice("임명한다.", "일은 빨라졌고 뉴스도 빨라졌다.", new StatChange(people: -5, trust: -7, market: 3)),
                    new[] { "trust", "politics", "media" }),
                new GameCard(
                    "SAT_001",
                    CardCategory.SAT,
                    "홍보수석",
                    "대통령 고양이 사진이 SNS를 점령했습니다. 홍보에 쓰면 친근하지만 국정이 가벼워 보일 수 있습니다.",
                    new CardChoice("사생활로 남겨둔다.", "품격은 지켰지만 팔로워는 실망했다.", new StatChange(people: -2, trust: 3)),
                    new CardChoice("홍보에 활용한다.", "국민은 웃었고 야당은 털 알레르기를 주장했다.", new StatChange(people: 5, trust: -4)),
                    new[] { "satire", "people", "trust" }),
                new GameCard(
                    "AI_001",
                    CardCategory.AI,
                    "AI 보좌관",
                    "안녕하세요, 대통령님. 저는 국민 반응을 0.8초 단위로 예측할 수 있습니다.",
                    new CardChoice("인간 참모진이면 충분하다.", "참모진은 안도했고 서버실은 조용해졌다.", new StatChange(market: -2, trust: 3)),
                    new CardChoice("조언을 들어보지.", "일정표는 최적화됐고 인간 참모는 충전기를 노려봤다.", new StatChange(market: 4, trust: -3), aiDependencyDelta: 1),
                    new[] { "ai", "trust", "market" })
            };
        }
    }
}
