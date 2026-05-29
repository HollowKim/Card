// DataValidator.cs — 데이터 레이어 검증용 에디터 메뉴 (담당 B).
//
// Unity 메뉴 [Card/Validate Data] 를 누르면 JSON 3종을 로드해 갯수와
// 파싱 에러 유무를 Console에 출력한다. (MCP read_console 로 결과 확인 가능)
// Assets/Editor 아래라 에디터 전용으로 빌드에 포함되지 않는다.

#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class DataValidator
{
    [MenuItem("Card/Validate Data")]
    public static void Validate()
    {
        Debug.Log("[DataValidator] === 데이터 검증 시작 ===");
        int pass = 0, fail = 0;

        // --- Cards (기대: 튜토리얼 5장) ---
        try
        {
            var cards = DataLoader.LoadCards();
            Debug.Log($"[DataValidator] cards.json   → {cards.Count}장 로드 (기대: 5)");
            var ids = new HashSet<string>();
            foreach (var c in cards)
            {
                if (string.IsNullOrEmpty(c.id)) { Debug.LogWarning("[DataValidator] id 없는 카드 발견"); continue; }
                if (!ids.Add(c.id)) Debug.LogWarning($"[DataValidator] 중복 카드 id: {c.id}");
                if (c.left == null || c.right == null) Debug.LogWarning($"[DataValidator] {c.id}: 좌/우 선택지 누락");
            }
            pass++;
        }
        catch (Exception e) { fail++; Debug.LogError($"[DataValidator] cards.json 파싱 실패: {e.Message}"); }

        // --- Endings (기대: 9개) ---
        try
        {
            var endings = DataLoader.LoadEndings();
            Debug.Log($"[DataValidator] endings.json → {endings.Count}개 로드 (기대: 9)");
            pass++;
        }
        catch (Exception e) { fail++; Debug.LogError($"[DataValidator] endings.json 파싱 실패: {e.Message}"); }

        // --- States (기대: 5개) ---
        try
        {
            var states = DataLoader.LoadStates();
            Debug.Log($"[DataValidator] states.json  → {states.Count}개 로드 (기대: 5)");
            foreach (var s in states)
                Debug.Log($"[DataValidator]   - {s.id} ({s.name}) / {s.durationKind} / 조건 {s.trigger.conditions.Count}개");
            pass++;
        }
        catch (Exception e) { fail++; Debug.LogError($"[DataValidator] states.json 파싱 실패: {e.Message}"); }

        Debug.Log($"[DataValidator] === 완료 — 통과 {pass} / 실패 {fail} ===");
    }
}
#endif
