// DataLoader.cs — Resources/Data 의 JSON 3종을 로드·역직렬화하는 정적 로더 (담당 B).
//
// 게임 로직/상태는 포함하지 않는다. JSON → 데이터 타입(DataTypes.cs) 변환만 담당.
// 로드 방식은 Resources: 동기 로드 + 씬 배선 0 + 전 플랫폼 안전. 그래서 JSON은
// Assets/Resources/Data/ 아래에 두고 확장자 없이 "Data/cards" 식으로 로드한다.

using System.Collections.Generic;
using UnityEngine;

public static class DataLoader
{
    // Resources.Load 경로(확장자 없음). 실제 파일: Assets/Resources/Data/*.json
    public const string CardsPath   = "Data/cards";
    public const string EndingsPath = "Data/endings";
    public const string StatesPath  = "Data/states";

    /// <summary>카드 목록 로드. 파싱 실패 시 예외가 전파된다(호출측에서 처리).</summary>
    public static List<GameCard> LoadCards()
    {
        var col = JsonUtility.FromJson<CardCollection>(LoadText(CardsPath));
        var list = (col != null && col.cards != null) ? col.cards : new List<GameCard>();
        foreach (var c in list) NormalizeCard(c);
        return list;
    }

    /// <summary>엔딩 목록 로드.</summary>
    public static List<Ending> LoadEndings()
    {
        var col = JsonUtility.FromJson<EndingCollection>(LoadText(EndingsPath));
        return (col != null && col.endings != null) ? col.endings : new List<Ending>();
    }

    /// <summary>상태이상 목록 로드.</summary>
    public static List<StatusEffect> LoadStates()
    {
        var col = JsonUtility.FromJson<StatusEffectCollection>(LoadText(StatesPath));
        var list = (col != null && col.states != null) ? col.states : new List<StatusEffect>();
        foreach (var s in list) NormalizeState(s);
        return list;
    }

    static string LoadText(string resourcePath)
    {
        var asset = Resources.Load<TextAsset>(resourcePath);
        if (asset == null)
        {
            Debug.LogError($"[DataLoader] Resources/{resourcePath}.json 을 찾을 수 없습니다.");
            return "{}";
        }
        return asset.text;
    }

    // JsonUtility는 JSON에서 누락된 배열/객체를 null로 둔다.
    // 소비측(엔진·UI)에서 null 검사를 하지 않아도 되도록 여기서 빈 컨테이너로 정규화한다.
    static void NormalizeCard(GameCard c)
    {
        if (c == null) return;
        if (c.tags == null) c.tags = new string[0];
        NormalizeChoice(c.left);
        NormalizeChoice(c.right);
    }

    static void NormalizeChoice(CardChoice ch)
    {
        if (ch == null) return;
        if (ch.addStates == null)    ch.addStates = new string[0];
        if (ch.removeStates == null) ch.removeStates = new string[0];
    }

    static void NormalizeState(StatusEffect s)
    {
        if (s == null) return;
        if (s.trigger == null) s.trigger = new StatusTrigger();
        if (s.trigger.conditions == null) s.trigger.conditions = new List<TriggerCondition>();
        if (s.perTurnEffect == null) s.perTurnEffect = new PerTurnEffect();
    }
}
