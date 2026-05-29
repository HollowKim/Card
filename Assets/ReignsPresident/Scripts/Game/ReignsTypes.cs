using System;
using System.Collections.Generic;

namespace ReignsPresident.Game
{
    public enum StatKey
    {
        People,
        Market,
        Security,
        Trust
    }

    public enum CardCategory
    {
        TUT,
        ECO,
        POP,
        SEC,
        TRU,
        SAT,
        AI
    }

    public enum ChoiceSide
    {
        Left,
        Right
    }

    public enum EndingType
    {
        LowStat,
        HighStat,
        Success,
        Special
    }

    public enum StateDurationType
    {
        Timed,
        UntilCleared,
        Run
    }

    [Serializable]
    public sealed class StatChange
    {
        public int People;
        public int Market;
        public int Security;
        public int Trust;

        public StatChange()
        {
        }

        public StatChange(int people = 0, int market = 0, int security = 0, int trust = 0)
        {
            People = people;
            Market = market;
            Security = security;
            Trust = trust;
        }

        public int Get(StatKey key)
        {
            switch (key)
            {
                case StatKey.People:
                    return People;
                case StatKey.Market:
                    return Market;
                case StatKey.Security:
                    return Security;
                case StatKey.Trust:
                    return Trust;
                default:
                    throw new ArgumentOutOfRangeException(nameof(key), key, null);
            }
        }

        public bool HasAnyChange()
        {
            return People != 0 || Market != 0 || Security != 0 || Trust != 0;
        }
    }

    [Serializable]
    public sealed class StatBlock
    {
        public int People;
        public int Market;
        public int Security;
        public int Trust;

        public static StatBlock CreateInitial()
        {
            return new StatBlock
            {
                People = ReignsConstants.InitialStatValue,
                Market = ReignsConstants.InitialStatValue,
                Security = ReignsConstants.InitialStatValue,
                Trust = ReignsConstants.InitialStatValue
            };
        }

        public int Get(StatKey key)
        {
            switch (key)
            {
                case StatKey.People:
                    return People;
                case StatKey.Market:
                    return Market;
                case StatKey.Security:
                    return Security;
                case StatKey.Trust:
                    return Trust;
                default:
                    throw new ArgumentOutOfRangeException(nameof(key), key, null);
            }
        }

        public void Set(StatKey key, int value)
        {
            switch (key)
            {
                case StatKey.People:
                    People = value;
                    break;
                case StatKey.Market:
                    Market = value;
                    break;
                case StatKey.Security:
                    Security = value;
                    break;
                case StatKey.Trust:
                    Trust = value;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(key), key, null);
            }
        }

        public void Apply(StatChange change)
        {
            if (change == null)
            {
                return;
            }

            People += change.People;
            Market += change.Market;
            Security += change.Security;
            Trust += change.Trust;
        }

        public void Clamp()
        {
            People = ClampValue(People);
            Market = ClampValue(Market);
            Security = ClampValue(Security);
            Trust = ClampValue(Trust);
        }

        public StatBlock Clone()
        {
            return new StatBlock
            {
                People = People,
                Market = Market,
                Security = Security,
                Trust = Trust
            };
        }

        private static int ClampValue(int value)
        {
            if (value < ReignsConstants.MinStatValue)
            {
                return ReignsConstants.MinStatValue;
            }

            if (value > ReignsConstants.MaxStatValue)
            {
                return ReignsConstants.MaxStatValue;
            }

            return value;
        }
    }

    [Serializable]
    public sealed class CardChoice
    {
        public string Label;
        public string ResultText;
        public StatChange StatChange;
        public string[] AddStates;
        public string[] RemoveStates;
        public int AiDependencyDelta;
        public string NextCardId;
        public string EndingId;

        public CardChoice(
            string label,
            string resultText,
            StatChange statChange,
            string[] addStates = null,
            string[] removeStates = null,
            int aiDependencyDelta = 0,
            string nextCardId = null,
            string endingId = null)
        {
            Label = label;
            ResultText = resultText;
            StatChange = statChange ?? new StatChange();
            AddStates = addStates ?? Array.Empty<string>();
            RemoveStates = removeStates ?? Array.Empty<string>();
            AiDependencyDelta = aiDependencyDelta;
            NextCardId = nextCardId;
            EndingId = endingId;
        }
    }

    [Serializable]
    public sealed class GameCard
    {
        public string Id;
        public CardCategory Category;
        public string Character;
        public string Text;
        public CardChoice Left;
        public CardChoice Right;
        public string[] Tags;

        public GameCard(
            string id,
            CardCategory category,
            string character,
            string text,
            CardChoice left,
            CardChoice right,
            string[] tags = null)
        {
            Id = id;
            Category = category;
            Character = character;
            Text = text;
            Left = left;
            Right = right;
            Tags = tags ?? Array.Empty<string>();
        }
    }

    [Serializable]
    public sealed class Ending
    {
        public string Id;
        public string Name;
        public EndingType Type;
        public string ConditionDescription;
        public string Body;
        public string Evaluation;

        public Ending(
            string id,
            string name,
            EndingType type,
            string conditionDescription,
            string body,
            string evaluation)
        {
            Id = id;
            Name = name;
            Type = type;
            ConditionDescription = conditionDescription;
            Body = body;
            Evaluation = evaluation;
        }
    }

    [Serializable]
    public sealed class GameStateEffect
    {
        public string Id;
        public string Name;
        public string Description;
        public StateDurationType DurationType;
        public int DurationTurns;
        public int PerTurnInterval;
        public StatChange PerTurnStatChange;
        public bool HasRandomPeopleDelta;
        public int RandomPeopleMin;
        public int RandomPeopleMax;
        public string[] WeightTags;

        public GameStateEffect(
            string id,
            string name,
            string description,
            StateDurationType durationType,
            int durationTurns,
            int perTurnInterval = 0,
            StatChange perTurnStatChange = null,
            bool hasRandomPeopleDelta = false,
            int randomPeopleMin = 0,
            int randomPeopleMax = 0,
            string[] weightTags = null)
        {
            Id = id;
            Name = name;
            Description = description;
            DurationType = durationType;
            DurationTurns = durationTurns;
            PerTurnInterval = perTurnInterval;
            PerTurnStatChange = perTurnStatChange ?? new StatChange();
            HasRandomPeopleDelta = hasRandomPeopleDelta;
            RandomPeopleMin = randomPeopleMin;
            RandomPeopleMax = randomPeopleMax;
            WeightTags = weightTags ?? Array.Empty<string>();
        }
    }

    [Serializable]
    public sealed class ActiveStateEffect
    {
        public string StateId;
        public int RemainingTurns;
        public int ElapsedTurns;

        public ActiveStateEffect(string stateId, int remainingTurns)
        {
            StateId = stateId;
            RemainingTurns = remainingTurns;
            ElapsedTurns = 0;
        }
    }

    public sealed class GameSnapshot
    {
        public int Turn;
        public StatBlock Stats;
        public GameCard CurrentCard;
        public Ending CurrentEnding;
        public string LastResultText;
        public int AiDependency;
        public IReadOnlyList<ActiveStateEffect> ActiveStates;
        public IReadOnlyList<string> SeenCardIds;
    }
}
