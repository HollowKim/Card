// DataValidationAutoRun.cs — 콘솔에 의존하지 않는 자동 데이터 검증기 (담당 B / 임시 검증용).
//
// 스크립트가 재컴파일/도메인 리로드될 때마다 자동으로 JSON 3종을 로드해 결과를
// 프로젝트 루트의 Logs/data_validation.txt 에 기록한다. (Console 캡처가 불안정한
// 환경에서 외부 도구가 결과 파일을 직접 읽어 확인하기 위함)
//
// 결과 파일은 Assets 바깥(Logs/)에 쓰므로 재임포트 루프가 발생하지 않는다.
// 검증이 끝나면 이 파일은 삭제해도 된다(런타임/빌드와 무관, 에디터 전용).

#if UNITY_EDITOR
using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;

public static class DataValidationAutoRun
{
    // 재컴파일/도메인 리로드 직후 자동 실행 (메인 스레드, AssetDatabase 사용 가능).
    [DidReloadScripts]
    static void OnReload()
    {
        RunAndWrite();
    }

    public static void RunAndWrite()
    {
        var sb = new StringBuilder();
        sb.AppendLine("[DataValidation] === 데이터 검증 ===");
        int pass = 0, fail = 0;

        // --- Cards ---
        try
        {
            var cards = DataLoader.LoadCards();
            sb.AppendLine($"cards.json   : {cards.Count} (기대 5)");
            var ids = new HashSet<string>();
            foreach (var c in cards)
            {
                if (string.IsNullOrEmpty(c.id)) sb.AppendLine("  WARN: id 없는 카드");
                else if (!ids.Add(c.id)) sb.AppendLine($"  WARN: 중복 id {c.id}");
                if (c.left == null || c.right == null) sb.AppendLine($"  WARN: {c.id} 좌/우 선택지 누락");
            }
            if (cards.Count > 0)
            {
                var c0 = cards[0];
                sb.AppendLine($"  sample[{c0.id}] left.statChange.people={c0.left.statChange.people}, market={c0.left.statChange.market}; right.label='{c0.right.label}'");
            }
            // AI 카드의 aiDependencyDelta 역직렬화 확인
            foreach (var c in cards)
                if (c.left != null && c.left.aiDependencyDelta != 0)
                    sb.AppendLine($"  aiDependencyDelta ok: {c.id}.left = {c.left.aiDependencyDelta}");
            pass++;
        }
        catch (Exception e) { fail++; sb.AppendLine($"cards.json   : FAIL - {e.Message}"); }

        // --- Endings ---
        try
        {
            var endings = DataLoader.LoadEndings();
            sb.AppendLine($"endings.json : {endings.Count} (기대 9)");
            foreach (var en in endings)
                sb.AppendLine($"  - {en.id} ({en.name}) / {en.type}");
            pass++;
        }
        catch (Exception e) { fail++; sb.AppendLine($"endings.json : FAIL - {e.Message}"); }

        // --- States ---
        try
        {
            var states = DataLoader.LoadStates();
            sb.AppendLine($"states.json  : {states.Count} (기대 5)");
            foreach (var s in states)
            {
                int condCount = (s.trigger != null && s.trigger.conditions != null) ? s.trigger.conditions.Count : 0;
                int interval = (s.perTurnEffect != null) ? s.perTurnEffect.interval : 0;
                sb.AppendLine($"  - {s.id} ({s.name}) / {s.durationKind} dur={s.durationTurns} / cond={condCount} / interval={interval}");
            }
            pass++;
        }
        catch (Exception e) { fail++; sb.AppendLine($"states.json  : FAIL - {e.Message}"); }

        sb.AppendLine($"=== 완료: 통과 {pass} / 실패 {fail} ===");
        sb.AppendLine($"(generated on domain reload)");

        // 결과를 Assets 바깥 Logs/ 에 기록 (재임포트 루프 방지)
        try
        {
            var dir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Logs"));
            Directory.CreateDirectory(dir);
            var path = Path.Combine(dir, "data_validation.txt");
            File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
            Debug.Log($"[DataValidation] 결과 기록 완료: {path}");
        }
        catch (Exception e)
        {
            Debug.LogError($"[DataValidation] 결과 파일 기록 실패: {e.Message}");
        }
    }
}
#endif
