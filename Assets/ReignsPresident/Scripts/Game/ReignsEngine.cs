using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ReignsPresident.Data;

namespace ReignsPresident.Game
{
    public sealed class ReignsEngine
    {
        private readonly List<GameCard> _cards;
        private readonly Dictionary<string, Ending> _endings;
        private readonly Dictionary<string, GameStateEffect> _stateEffects;
        private readonly Random _random;

        private readonly List<string> _seenCardIds;
        private readonly List<ActiveStateEffect> _activeStates;

        private StatBlock _stats;
        private int _turn;
        private int _aiDependency;
        private GameCard _currentCard;
        private Ending _currentEnding;
        private string _lastResultText;

        public ReignsEngine()
            : this(
                JsonGameData.LoadCards(),
                JsonGameData.LoadEndings(),
                JsonGameData.LoadStateEffects(),
                null)
        {
        }

        public ReignsEngine(
            IEnumerable<GameCard> cards,
            IEnumerable<Ending> endings,
            IEnumerable<GameStateEffect> stateEffects,
            Random random = null)
        {
            if (cards == null)
            {
                throw new ArgumentNullException(nameof(cards));
            }

            if (endings == null)
            {
                throw new ArgumentNullException(nameof(endings));
            }

            if (stateEffects == null)
            {
                throw new ArgumentNullException(nameof(stateEffects));
            }

            _cards = cards.Where(card => card != null).ToList();
            _endings = endings.Where(ending => ending != null).ToDictionary(ending => ending.Id);
            _stateEffects = stateEffects.Where(effect => effect != null).ToDictionary(effect => effect.Id);
            _random = random ?? new Random();
            _seenCardIds = new List<string>();
            _activeStates = new List<ActiveStateEffect>();

            ValidateRequiredEndings();
            StartNewGame();
        }

        public GameSnapshot Snapshot
        {
            get
            {
                return new GameSnapshot
                {
                    Turn = _turn,
                    Stats = _stats.Clone(),
                    CurrentCard = _currentCard,
                    CurrentEnding = _currentEnding,
                    LastResultText = _lastResultText,
                    AiDependency = _aiDependency,
                    ActiveStates = _activeStates
                        .Select(state => new ActiveStateEffect(state.StateId, state.RemainingTurns)
                        {
                            ElapsedTurns = state.ElapsedTurns
                        })
                        .ToList(),
                    SeenCardIds = _seenCardIds.ToList()
                };
            }
        }

        public IReadOnlyDictionary<string, GameStateEffect> StateEffects => _stateEffects;
        public IReadOnlyDictionary<string, Ending> Endings => _endings;
        public IReadOnlyList<GameCard> Cards => _cards;

        public void StartNewGame()
        {
            _stats = StatBlock.CreateInitial();
            _turn = 1;
            _aiDependency = 0;
            _currentEnding = null;
            _lastResultText = "첫 결정을 기다리고 있습니다.";
            _seenCardIds.Clear();
            _activeStates.Clear();
            SelectNextCard();
        }

        public void Choose(ChoiceSide side)
        {
            if (_currentEnding != null || _currentCard == null)
            {
                return;
            }

            CardChoice choice = side == ChoiceSide.Left ? _currentCard.Left : _currentCard.Right;
            StatBlock before = _stats.Clone();

            _stats.Apply(choice.StatChange);
            _stats.Clamp();
            _aiDependency = Math.Max(0, _aiDependency + choice.AiDependencyDelta);

            RemoveStates(choice.RemoveStates);
            AddStates(choice.AddStates);

            if (_aiDependency >= 2)
            {
                AddState(ReignsConstants.AiDependencyStateId);
            }

            AddTriggeredStates();
            _lastResultText = BuildResultText(choice, before, _stats);

            _currentEnding = CheckStatEnding();
            if (_currentEnding == null)
            {
                _currentEnding = GetImmediateEnding(choice);
            }

            if (_currentEnding == null)
            {
                ApplyStateTurnEffects();
                _stats.Clamp();
                AddTriggeredStates();
                _currentEnding = CheckStatEnding();
            }

            if (_currentEnding != null)
            {
                return;
            }

            if (_turn >= ReignsConstants.MaxTurns)
            {
                _currentEnding = _endings[ReignsConstants.TermCompleteEndingId];
                return;
            }

            _turn++;
            SelectNextCard(choice.NextCardId);
        }

        public GameStateEffect GetStateEffect(string stateId)
        {
            return _stateEffects.TryGetValue(stateId, out GameStateEffect effect) ? effect : null;
        }

        public void DebugAdjustStat(StatKey key, int delta)
        {
            if (_currentEnding != null)
            {
                return;
            }

            _stats.Set(key, _stats.Get(key) + delta);
            _stats.Clamp();
            AddTriggeredStates();
            _currentEnding = CheckStatEnding();
            _lastResultText = $"Debug: {GetStatDisplayName(key)} {FormatSigned(delta)}";
        }

        public void DebugSetStat(StatKey key, int value)
        {
            if (_currentEnding != null)
            {
                return;
            }

            _stats.Set(key, value);
            _stats.Clamp();
            AddTriggeredStates();
            _currentEnding = CheckStatEnding();
            _lastResultText = $"Debug: {GetStatDisplayName(key)} = {_stats.Get(key)}";
        }

        public void DebugSetAiDependency(int value)
        {
            if (_currentEnding != null)
            {
                return;
            }

            _aiDependency = Math.Max(0, value);
            if (_aiDependency >= 2)
            {
                AddState(ReignsConstants.AiDependencyStateId);
            }

            _lastResultText = $"Debug: AI 의존도 = {_aiDependency}";
        }

        public void DebugAddState(string stateId)
        {
            if (_currentEnding != null)
            {
                return;
            }

            AddState(stateId);
            _lastResultText = $"Debug: 상태 부여 - {GetStateDisplayName(stateId)}";
        }

        public void DebugRemoveState(string stateId)
        {
            if (_currentEnding != null)
            {
                return;
            }

            bool removed = RemoveState(stateId);
            _lastResultText = removed
                ? $"Debug: 상태 해제 - {GetStateDisplayName(stateId)}"
                : $"Debug: 활성 상태가 아닙니다 - {GetStateDisplayName(stateId)}";
        }

        public void DebugJumpToTurn(int turn)
        {
            if (_currentEnding != null)
            {
                return;
            }

            _turn = Math.Max(1, Math.Min(ReignsConstants.MaxTurns, turn));
            _lastResultText = $"Debug: {_turn}턴으로 이동";
        }

        public void DebugForceNextCard()
        {
            if (_currentEnding != null)
            {
                return;
            }

            SelectNextCard();
            _lastResultText = "Debug: 다음 카드를 강제 갱신했습니다.";
        }

        private void SelectNextCard(string forcedCardId = null)
        {
            _currentCard = CardSelector.SelectNextCard(
                _turn,
                _cards,
                new HashSet<string>(_seenCardIds),
                _activeStates,
                _stateEffects,
                _random,
                forcedCardId);

            if (_currentCard != null && !_seenCardIds.Contains(_currentCard.Id))
            {
                _seenCardIds.Add(_currentCard.Id);
            }
        }

        private Ending GetImmediateEnding(CardChoice choice)
        {
            if (choice == null || string.IsNullOrWhiteSpace(choice.EndingId))
            {
                return null;
            }

            return _endings.TryGetValue(choice.EndingId, out Ending ending) ? ending : null;
        }

        private Ending CheckStatEnding()
        {
            if (_stats.People <= ReignsConstants.MinStatValue)
            {
                return _endings[ReignsConstants.PeopleLowEndingId];
            }

            if (_stats.People >= ReignsConstants.MaxStatValue)
            {
                return _endings[ReignsConstants.PeopleHighEndingId];
            }

            if (_stats.Market <= ReignsConstants.MinStatValue)
            {
                return _endings[ReignsConstants.MarketLowEndingId];
            }

            if (_stats.Market >= ReignsConstants.MaxStatValue)
            {
                return _endings[ReignsConstants.MarketHighEndingId];
            }

            if (_stats.Security <= ReignsConstants.MinStatValue)
            {
                return _endings[ReignsConstants.SecurityLowEndingId];
            }

            if (_stats.Security >= ReignsConstants.MaxStatValue)
            {
                return _endings[ReignsConstants.SecurityHighEndingId];
            }

            if (_stats.Trust <= ReignsConstants.MinStatValue)
            {
                return _endings[ReignsConstants.TrustLowEndingId];
            }

            if (_stats.Trust >= ReignsConstants.MaxStatValue)
            {
                return _endings[ReignsConstants.TrustHighEndingId];
            }

            return null;
        }

        private void AddTriggeredStates()
        {
            if (_stats.Market <= 25)
            {
                AddState(ReignsConstants.EconomicDownturnStateId);
            }

            if (_stats.Security <= 25)
            {
                AddState(ReignsConstants.WarCrisisStateId);
            }

            if (_stats.Trust <= 25)
            {
                AddState(ReignsConstants.FakeNewsStateId);
            }

            if (_stats.Trust <= 20 && _stats.People <= 35)
            {
                AddState(ReignsConstants.ImpeachmentStateId);
            }
        }

        private void ApplyStateTurnEffects()
        {
            List<ActiveStateEffect> expired = new List<ActiveStateEffect>();

            for (int i = 0; i < _activeStates.Count; i++)
            {
                ActiveStateEffect active = _activeStates[i];
                if (!_stateEffects.TryGetValue(active.StateId, out GameStateEffect effect))
                {
                    continue;
                }

                active.ElapsedTurns++;

                int interval = effect.PerTurnInterval <= 0 ? 0 : effect.PerTurnInterval;
                if (interval > 0 && active.ElapsedTurns % interval == 0)
                {
                    _stats.Apply(effect.PerTurnStatChange);

                    if (effect.HasRandomPeopleDelta)
                    {
                        int delta = _random.Next(effect.RandomPeopleMin, effect.RandomPeopleMax + 1);
                        _stats.Apply(new StatChange(people: delta));
                    }
                }

                if (effect.DurationType == StateDurationType.Timed)
                {
                    active.RemainingTurns--;
                    if (active.RemainingTurns <= 0)
                    {
                        expired.Add(active);
                    }
                }
            }

            for (int i = 0; i < expired.Count; i++)
            {
                _activeStates.Remove(expired[i]);
            }
        }

        private void AddStates(IEnumerable<string> stateIds)
        {
            if (stateIds == null)
            {
                return;
            }

            foreach (string stateId in stateIds)
            {
                AddState(stateId);
            }
        }

        private void AddState(string stateId)
        {
            if (string.IsNullOrWhiteSpace(stateId) || _activeStates.Any(state => state.StateId == stateId))
            {
                return;
            }

            if (!_stateEffects.TryGetValue(stateId, out GameStateEffect effect))
            {
                return;
            }

            _activeStates.Add(new ActiveStateEffect(stateId, effect.DurationTurns));
        }

        private void RemoveStates(IEnumerable<string> stateIds)
        {
            if (stateIds == null)
            {
                return;
            }

            foreach (string stateId in stateIds)
            {
                RemoveState(stateId);
            }
        }

        private bool RemoveState(string stateId)
        {
            if (string.IsNullOrWhiteSpace(stateId))
            {
                return false;
            }

            return _activeStates.RemoveAll(state => state.StateId == stateId) > 0;
        }

        private void ValidateRequiredEndings()
        {
            string[] requiredEndingIds =
            {
                ReignsConstants.PeopleLowEndingId,
                ReignsConstants.PeopleHighEndingId,
                ReignsConstants.MarketLowEndingId,
                ReignsConstants.MarketHighEndingId,
                ReignsConstants.SecurityLowEndingId,
                ReignsConstants.SecurityHighEndingId,
                ReignsConstants.TrustLowEndingId,
                ReignsConstants.TrustHighEndingId,
                ReignsConstants.TermCompleteEndingId
            };

            for (int i = 0; i < requiredEndingIds.Length; i++)
            {
                if (!_endings.ContainsKey(requiredEndingIds[i]))
                {
                    throw new InvalidOperationException("Required ending is missing: " + requiredEndingIds[i]);
                }
            }
        }

        private static string BuildResultText(CardChoice choice, StatBlock before, StatBlock after)
        {
            StringBuilder builder = new StringBuilder();
            builder.Append(choice.ResultText);
            builder.AppendLine();
            builder.Append("변화: ");

            List<string> changes = new List<string>();
            AppendChange(changes, "국민", after.People - before.People);
            AppendChange(changes, "시장", after.Market - before.Market);
            AppendChange(changes, "안보", after.Security - before.Security);
            AppendChange(changes, "신뢰", after.Trust - before.Trust);

            builder.Append(changes.Count == 0 ? "없음" : string.Join(" / ", changes));
            return builder.ToString();
        }

        private static void AppendChange(List<string> changes, string label, int delta)
        {
            if (delta == 0)
            {
                return;
            }

            changes.Add(label + " " + FormatSigned(delta));
        }

        private static string FormatSigned(int value)
        {
            return value > 0 ? "+" + value : value.ToString();
        }

        private static string GetStatDisplayName(StatKey key)
        {
            switch (key)
            {
                case StatKey.People:
                    return "국민";
                case StatKey.Market:
                    return "시장";
                case StatKey.Security:
                    return "안보";
                case StatKey.Trust:
                    return "신뢰";
                default:
                    return key.ToString();
            }
        }

        private string GetStateDisplayName(string stateId)
        {
            if (stateId != null && _stateEffects.TryGetValue(stateId, out GameStateEffect effect))
            {
                return effect.Name;
            }

            return string.IsNullOrWhiteSpace(stateId) ? "(unknown)" : stateId;
        }
    }
}
