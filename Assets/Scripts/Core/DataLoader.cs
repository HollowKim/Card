// DataLoader.cs — Resources/Data 의 JSON 3종을 로드·역직렬화하는 정적 로더.
//
// JSON DTO는 ReignsPresident.Data.Dto 네임스페이스에 격리하고, JsonGameData가
// 런타임 엔진 타입(ReignsPresident.Game.*)으로 변환한다. 이후 CSV/XLSX 임포터나
// ScriptableObject 데이터 소스로 바꿀 때도 엔진은 JsonGameData와 같은 계약만 맞추면 된다.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using ReignsPresident.Data.Dto;
using ReignsPresident.Game;
using UnityEngine;
using CardDto = ReignsPresident.Data.Dto.GameCard;
using ChoiceDto = ReignsPresident.Data.Dto.CardChoice;
using EndingDto = ReignsPresident.Data.Dto.Ending;
using RuntimeCard = ReignsPresident.Game.GameCard;
using RuntimeChoice = ReignsPresident.Game.CardChoice;
using RuntimeEnding = ReignsPresident.Game.Ending;
using RuntimeStateEffect = ReignsPresident.Game.GameStateEffect;
using RuntimeStatChange = ReignsPresident.Game.StatChange;
using StateDto = ReignsPresident.Data.Dto.StatusEffect;

namespace ReignsPresident.Data
{
    public static class DataLoader
    {
        // Resources.Load 경로(확장자 없음). 실제 파일: Assets/Resources/Data/*.json
        public const string CardsPath = "Data/cards";
        public const string CardsCsvPath = "Data/cards_source";
        public const string EndingsPath = "Data/endings";
        public const string StatesPath = "Data/states";

        /// <summary>카드 DTO 목록 로드. 파싱 실패 시 예외가 전파된다.</summary>
        public static List<CardDto> LoadCards()
        {
            CardCollection col = JsonUtility.FromJson<CardCollection>(LoadText(CardsPath));
            List<CardDto> list = (col != null && col.cards != null) ? col.cards : new List<CardDto>();
            foreach (CardDto c in list)
            {
                NormalizeCard(c);
            }

            return list;
        }

        /// <summary>엔딩 DTO 목록 로드.</summary>
        public static List<EndingDto> LoadEndings()
        {
            EndingCollection col = JsonUtility.FromJson<EndingCollection>(LoadText(EndingsPath));
            return (col != null && col.endings != null) ? col.endings : new List<EndingDto>();
        }

        /// <summary>상태이상 DTO 목록 로드.</summary>
        public static List<StateDto> LoadStates()
        {
            StatusEffectCollection col = JsonUtility.FromJson<StatusEffectCollection>(LoadText(StatesPath));
            List<StateDto> list = (col != null && col.states != null) ? col.states : new List<StateDto>();
            foreach (StateDto s in list)
            {
                NormalizeState(s);
            }

            return list;
        }

        private static string LoadText(string resourcePath)
        {
            TextAsset asset = Resources.Load<TextAsset>(resourcePath);
            if (asset == null)
            {
                Debug.LogError("[DataLoader] Resources/" + resourcePath + ".json 을 찾을 수 없습니다.");
                return "{}";
            }

            return asset.text;
        }

        // JsonUtility는 JSON에서 누락된 배열/객체를 null로 둔다.
        // 소비측에서 null 검사를 반복하지 않도록 여기서 빈 컨테이너로 정규화한다.
        private static void NormalizeCard(CardDto c)
        {
            if (c == null)
            {
                return;
            }

            if (c.tags == null)
            {
                c.tags = new string[0];
            }

            NormalizeChoice(c.left);
            NormalizeChoice(c.right);
        }

        private static void NormalizeChoice(ChoiceDto ch)
        {
            if (ch == null)
            {
                return;
            }

            if (ch.addStates == null)
            {
                ch.addStates = new string[0];
            }

            if (ch.removeStates == null)
            {
                ch.removeStates = new string[0];
            }
        }

        private static void NormalizeState(StateDto s)
        {
            if (s == null)
            {
                return;
            }

            if (s.trigger == null)
            {
                s.trigger = new StatusTrigger();
            }

            if (s.trigger.conditions == null)
            {
                s.trigger.conditions = new List<TriggerCondition>();
            }

            if (s.perTurnEffect == null)
            {
                s.perTurnEffect = new PerTurnEffect();
            }
        }
    }

    public static class JsonGameData
    {
        public static List<RuntimeCard> LoadCards()
        {
            List<RuntimeCard> csvCards = CardCsvData.LoadCards();
            if (csvCards.Count > 0)
            {
                return csvCards;
            }

            List<CardDto> source = DataLoader.LoadCards();
            List<RuntimeCard> result = new List<RuntimeCard>(source.Count);

            foreach (CardDto card in source)
            {
                if (card == null || string.IsNullOrWhiteSpace(card.id))
                {
                    continue;
                }

                result.Add(ConvertCard(card));
            }

            return result;
        }

        public static List<RuntimeEnding> LoadEndings()
        {
            List<EndingDto> source = DataLoader.LoadEndings();
            List<RuntimeEnding> result = new List<RuntimeEnding>(source.Count);

            foreach (EndingDto ending in source)
            {
                if (ending == null || string.IsNullOrWhiteSpace(ending.id))
                {
                    continue;
                }

                result.Add(new RuntimeEnding(
                    ending.id,
                    ending.name,
                    ParseEndingType(ending.type),
                    ending.conditionDescription,
                    ending.body,
                    ending.evaluation));
            }

            return result;
        }

        public static List<RuntimeStateEffect> LoadStateEffects()
        {
            List<StateDto> source = DataLoader.LoadStates();
            List<RuntimeStateEffect> result = new List<RuntimeStateEffect>(source.Count);

            foreach (StateDto state in source)
            {
                if (state == null || string.IsNullOrWhiteSpace(state.id))
                {
                    continue;
                }

                PerTurnEffect perTurn = state.perTurnEffect ?? new PerTurnEffect();
                result.Add(new RuntimeStateEffect(
                    state.id,
                    state.name,
                    state.description,
                    ParseDurationType(state.durationKind),
                    state.durationTurns,
                    perTurn.interval,
                    ConvertStatChange(perTurn.statChange),
                    perTurn.randomPeopleMin != 0 || perTurn.randomPeopleMax != 0,
                    perTurn.randomPeopleMin,
                    perTurn.randomPeopleMax,
                    BuildWeightTags(state)));
            }

            return result;
        }

        private static RuntimeCard ConvertCard(CardDto card)
        {
            return new RuntimeCard(
                card.id,
                ParseCardCategory(card.category),
                card.character,
                card.text,
                ConvertChoice(card.left),
                ConvertChoice(card.right),
                card.tags);
        }

        private static RuntimeChoice ConvertChoice(ChoiceDto choice)
        {
            if (choice == null)
            {
                return new RuntimeChoice(string.Empty, string.Empty, new RuntimeStatChange());
            }

            return new RuntimeChoice(
                choice.label,
                choice.resultText,
                ConvertStatChange(choice.statChange),
                choice.addStates,
                choice.removeStates,
                choice.aiDependencyDelta,
                choice.nextCardId,
                choice.endingId);
        }

        private static RuntimeStatChange ConvertStatChange(ReignsPresident.Data.Dto.StatChange change)
        {
            return new RuntimeStatChange(
                change.people,
                change.market,
                change.security,
                change.trust);
        }

        private static CardCategory ParseCardCategory(string value)
        {
            CardCategory category;
            return Enum.TryParse(value, true, out category) ? category : CardCategory.SAT;
        }

        private static EndingType ParseEndingType(string value)
        {
            if (string.Equals(value, "low_stat", StringComparison.OrdinalIgnoreCase))
            {
                return EndingType.LowStat;
            }

            if (string.Equals(value, "high_stat", StringComparison.OrdinalIgnoreCase))
            {
                return EndingType.HighStat;
            }

            if (string.Equals(value, "success", StringComparison.OrdinalIgnoreCase))
            {
                return EndingType.Success;
            }

            return EndingType.Special;
        }

        private static StateDurationType ParseDurationType(string value)
        {
            if (string.Equals(value, "turns", StringComparison.OrdinalIgnoreCase))
            {
                return StateDurationType.Timed;
            }

            if (string.Equals(value, "untilCleared", StringComparison.OrdinalIgnoreCase))
            {
                return StateDurationType.UntilCleared;
            }

            return StateDurationType.Run;
        }

        private static string[] BuildWeightTags(StateDto state)
        {
            List<string> tags = new List<string>();

            if (state.trigger != null && state.trigger.conditions != null)
            {
                foreach (TriggerCondition condition in state.trigger.conditions)
                {
                    AddTag(tags, condition.source);
                }
            }

            if (state.id == ReignsConstants.AiDependencyStateId)
            {
                AddTag(tags, "ai");
            }

            return tags.ToArray();
        }

        private static void AddTag(List<string> tags, string tag)
        {
            if (string.IsNullOrWhiteSpace(tag) || tags.Contains(tag))
            {
                return;
            }

            tags.Add(tag);
        }
    }

    internal static class CardCsvData
    {
        public static List<RuntimeCard> LoadCards()
        {
            TextAsset asset = Resources.Load<TextAsset>(DataLoader.CardsCsvPath);
            if (asset == null || string.IsNullOrWhiteSpace(asset.text))
            {
                return new List<RuntimeCard>();
            }

            List<string[]> rows = ParseCsv(asset.text);
            if (rows.Count < 2)
            {
                return new List<RuntimeCard>();
            }

            Dictionary<string, int> header = BuildHeader(rows[0]);
            List<RuntimeCard> cards = new List<RuntimeCard>(rows.Count - 1);

            for (int i = 1; i < rows.Count; i++)
            {
                string[] row = rows[i];
                string id = Get(row, header, "id");
                if (string.IsNullOrWhiteSpace(id) || id.StartsWith("#", StringComparison.Ordinal))
                {
                    continue;
                }

                cards.Add(new RuntimeCard(
                    id,
                    ParseCardCategory(Get(row, header, "category")),
                    Get(row, header, "character"),
                    Get(row, header, "text"),
                    BuildChoice(row, header, "left"),
                    BuildChoice(row, header, "right"),
                    SplitList(Get(row, header, "tags"))));
            }

            return cards;
        }

        private static RuntimeChoice BuildChoice(string[] row, Dictionary<string, int> header, string prefix)
        {
            return new RuntimeChoice(
                Get(row, header, prefix + "Label"),
                Get(row, header, prefix + "Result"),
                new RuntimeStatChange(
                    GetInt(row, header, prefix + "People"),
                    GetInt(row, header, prefix + "Market"),
                    GetInt(row, header, prefix + "Security"),
                    GetInt(row, header, prefix + "Trust")),
                SplitList(Get(row, header, prefix + "AddStates")),
                SplitList(Get(row, header, prefix + "RemoveStates")),
                GetInt(row, header, prefix + "Ai"),
                EmptyToNull(Get(row, header, prefix + "Next")),
                EmptyToNull(Get(row, header, prefix + "Ending")));
        }

        private static Dictionary<string, int> BuildHeader(string[] row)
        {
            Dictionary<string, int> header = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < row.Length; i++)
            {
                string key = row[i] == null ? string.Empty : row[i].Trim();
                if (!string.IsNullOrEmpty(key) && !header.ContainsKey(key))
                {
                    header.Add(key, i);
                }
            }

            return header;
        }

        private static string Get(string[] row, Dictionary<string, int> header, string key)
        {
            int index;
            if (!header.TryGetValue(key, out index) || index < 0 || index >= row.Length)
            {
                return string.Empty;
            }

            return row[index] ?? string.Empty;
        }

        private static int GetInt(string[] row, Dictionary<string, int> header, string key)
        {
            int value;
            return int.TryParse(Get(row, header, key), out value) ? value : 0;
        }

        private static string EmptyToNull(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value;
        }

        private static string[] SplitList(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return new string[0];
            }

            string[] raw = value.Split(';');
            List<string> result = new List<string>(raw.Length);

            for (int i = 0; i < raw.Length; i++)
            {
                string item = raw[i].Trim();
                if (!string.IsNullOrEmpty(item))
                {
                    result.Add(item);
                }
            }

            return result.ToArray();
        }

        private static CardCategory ParseCardCategory(string value)
        {
            CardCategory category;
            return Enum.TryParse(value, true, out category) ? category : CardCategory.SAT;
        }

        private static List<string[]> ParseCsv(string text)
        {
            List<string[]> rows = new List<string[]>();
            using (StringReader reader = new StringReader(text))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    rows.Add(ParseCsvLine(line));
                }
            }

            return rows;
        }

        private static string[] ParseCsvLine(string line)
        {
            List<string> cells = new List<string>();
            StringBuilder cell = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        cell.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == ',' && !inQuotes)
                {
                    cells.Add(cell.ToString());
                    cell.Length = 0;
                }
                else
                {
                    cell.Append(c);
                }
            }

            cells.Add(cell.ToString());
            return cells.ToArray();
        }
    }
}
