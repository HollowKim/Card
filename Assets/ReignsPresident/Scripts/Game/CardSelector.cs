using System;
using System.Collections.Generic;
using System.Linq;

namespace ReignsPresident.Game
{
    public static class CardSelector
    {
        public static GameCard SelectNextCard(
            int turn,
            IReadOnlyList<GameCard> cards,
            ISet<string> seenCardIds,
            IReadOnlyList<ActiveStateEffect> activeStates,
            IReadOnlyDictionary<string, GameStateEffect> stateEffects,
            Random random,
            string forcedCardId = null)
        {
            if (!string.IsNullOrWhiteSpace(forcedCardId))
            {
                GameCard forced = cards.FirstOrDefault(card => card.Id == forcedCardId);
                if (forced != null)
                {
                    return forced;
                }
            }

            if (turn >= 1 && turn <= 5)
            {
                string tutorialId = "TUT_" + turn.ToString("000");
                GameCard tutorialCard = cards.FirstOrDefault(card => card.Id == tutorialId);
                if (tutorialCard != null)
                {
                    return tutorialCard;
                }
            }

            List<GameCard> pool = cards
                .Where(card => card.Category != CardCategory.TUT && !seenCardIds.Contains(card.Id))
                .ToList();

            if (pool.Count == 0)
            {
                pool = cards.Where(card => card.Category != CardCategory.TUT).ToList();
            }

            if (pool.Count == 0)
            {
                return cards.FirstOrDefault();
            }

            return WeightedPick(pool, activeStates, stateEffects, random);
        }

        private static GameCard WeightedPick(
            IReadOnlyList<GameCard> pool,
            IReadOnlyList<ActiveStateEffect> activeStates,
            IReadOnlyDictionary<string, GameStateEffect> stateEffects,
            Random random)
        {
            List<string> activeWeightTags = new List<string>();
            bool hasAiDependency = false;

            for (int i = 0; i < activeStates.Count; i++)
            {
                ActiveStateEffect activeState = activeStates[i];
                if (activeState.StateId == ReignsConstants.AiDependencyStateId)
                {
                    hasAiDependency = true;
                }

                if (stateEffects.TryGetValue(activeState.StateId, out GameStateEffect effect))
                {
                    activeWeightTags.AddRange(effect.WeightTags);
                }
            }

            int totalWeight = 0;
            int[] weights = new int[pool.Count];

            for (int i = 0; i < pool.Count; i++)
            {
                GameCard card = pool[i];
                int weight = 1;

                if (hasAiDependency && card.Category == CardCategory.AI)
                {
                    weight += 4;
                }

                for (int tagIndex = 0; tagIndex < card.Tags.Length; tagIndex++)
                {
                    if (activeWeightTags.Contains(card.Tags[tagIndex]))
                    {
                        weight += 2;
                    }
                }

                weights[i] = weight;
                totalWeight += weight;
            }

            int roll = random.Next(0, totalWeight);
            int cumulative = 0;

            for (int i = 0; i < pool.Count; i++)
            {
                cumulative += weights[i];
                if (roll < cumulative)
                {
                    return pool[i];
                }
            }

            return pool[pool.Count - 1];
        }
    }
}
