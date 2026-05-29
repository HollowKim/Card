using System.Collections.Generic;
using System.Linq;
using System.Text;
using ReignsPresident.Game;
using UnityEngine;

namespace ReignsPresident.UI
{
    public sealed class ReignsDebugPanel : MonoBehaviour
    {
        [SerializeField] private bool visible = true;
        [SerializeField] private bool createLocalEngineWhenUnbound = true;

        private ReignsEngine _engine;
        private Vector2 _scroll;

        public ReignsEngine Engine => _engine;

        public void Bind(ReignsEngine engine)
        {
            _engine = engine;
        }

        private void Awake()
        {
            if (_engine == null && createLocalEngineWhenUnbound)
            {
                _engine = new ReignsEngine();
            }
        }

        private void OnGUI()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (!visible || _engine == null)
            {
                return;
            }

            Rect area = new Rect(12f, 12f, 360f, Mathf.Max(280f, Screen.height - 24f));
            GUILayout.BeginArea(area, GUI.skin.box);
            _scroll = GUILayout.BeginScrollView(_scroll);

            GameSnapshot snapshot = _engine.Snapshot;
            DrawHeader(snapshot);
            DrawCardControls(snapshot);
            DrawStatControls(snapshot);
            DrawRunControls(snapshot);
            DrawStateControls(snapshot);

            GUILayout.EndScrollView();
            GUILayout.EndArea();
#endif
        }

        private void DrawHeader(GameSnapshot snapshot)
        {
            GUILayout.Label("Reigns Debug");
            GUILayout.Label("Turn: " + snapshot.Turn + " / " + ReignsConstants.MaxTurns);
            GUILayout.Label("Card: " + (snapshot.CurrentCard == null ? "(none)" : snapshot.CurrentCard.Id));
            GUILayout.Label("Seen Cards: " + snapshot.SeenCardIds.Count);
            GUILayout.Label("AI Dependency: " + snapshot.AiDependency);
            GUILayout.Label("Active States: " + FormatActiveStates(snapshot));

            if (snapshot.CurrentEnding != null)
            {
                GUILayout.Label("Ending: " + snapshot.CurrentEnding.Id + " / " + snapshot.CurrentEnding.Name);
            }

            if (!string.IsNullOrWhiteSpace(snapshot.LastResultText))
            {
                GUILayout.Label(snapshot.LastResultText);
            }
        }

        private void DrawCardControls(GameSnapshot snapshot)
        {
            GUILayout.Space(8f);
            GUILayout.Label("Card Test");

            if (snapshot.CurrentEnding != null)
            {
                if (GUILayout.Button("Restart"))
                {
                    _engine.StartNewGame();
                }

                return;
            }

            if (snapshot.CurrentCard != null)
            {
                GUILayout.Label(snapshot.CurrentCard.Character + ": " + snapshot.CurrentCard.Text);
                GUILayout.BeginHorizontal();

                if (GUILayout.Button("Left: " + snapshot.CurrentCard.Left.Label))
                {
                    _engine.Choose(ChoiceSide.Left);
                }

                if (GUILayout.Button("Right: " + snapshot.CurrentCard.Right.Label))
                {
                    _engine.Choose(ChoiceSide.Right);
                }

                GUILayout.EndHorizontal();
            }
        }

        private void DrawStatControls(GameSnapshot snapshot)
        {
            GUILayout.Space(8f);
            GUILayout.Label("Stats");
            DrawStatRow("People", StatKey.People, snapshot.Stats.People);
            DrawStatRow("Market", StatKey.Market, snapshot.Stats.Market);
            DrawStatRow("Security", StatKey.Security, snapshot.Stats.Security);
            DrawStatRow("Trust", StatKey.Trust, snapshot.Stats.Trust);
        }

        private void DrawStatRow(string label, StatKey key, int value)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label(label + ": " + value, GUILayout.Width(110f));

            if (GUILayout.Button("-20", GUILayout.Width(52f)))
            {
                _engine.DebugAdjustStat(key, -20);
            }

            if (GUILayout.Button("+20", GUILayout.Width(52f)))
            {
                _engine.DebugAdjustStat(key, 20);
            }

            if (GUILayout.Button("0", GUILayout.Width(40f)))
            {
                _engine.DebugSetStat(key, ReignsConstants.MinStatValue);
            }

            if (GUILayout.Button("100", GUILayout.Width(48f)))
            {
                _engine.DebugSetStat(key, ReignsConstants.MaxStatValue);
            }

            GUILayout.EndHorizontal();
        }

        private void DrawRunControls(GameSnapshot snapshot)
        {
            GUILayout.Space(8f);
            GUILayout.Label("Run Controls");
            GUILayout.BeginHorizontal();

            if (GUILayout.Button("Turn 45"))
            {
                _engine.DebugJumpToTurn(45);
            }

            if (GUILayout.Button("Next Card"))
            {
                _engine.DebugForceNextCard();
            }

            if (GUILayout.Button("Restart"))
            {
                _engine.StartNewGame();
            }

            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();

            if (GUILayout.Button("AI 0"))
            {
                _engine.DebugSetAiDependency(0);
            }

            if (GUILayout.Button("AI 2"))
            {
                _engine.DebugSetAiDependency(2);
            }

            if (GUILayout.Button("AI +1"))
            {
                _engine.DebugSetAiDependency(snapshot.AiDependency + 1);
            }

            GUILayout.EndHorizontal();
        }

        private void DrawStateControls(GameSnapshot snapshot)
        {
            GUILayout.Space(8f);
            GUILayout.Label("States");

            foreach (GameStateEffect effect in _engine.StateEffects.Values.OrderBy(effect => effect.Id))
            {
                bool active = ContainsActiveState(snapshot.ActiveStates, effect.Id);

                GUILayout.BeginHorizontal();
                GUILayout.Label((active ? "[ON] " : "[OFF] ") + effect.Name, GUILayout.Width(190f));

                if (GUILayout.Button("Add", GUILayout.Width(64f)))
                {
                    _engine.DebugAddState(effect.Id);
                }

                if (GUILayout.Button("Remove", GUILayout.Width(80f)))
                {
                    _engine.DebugRemoveState(effect.Id);
                }

                GUILayout.EndHorizontal();
            }
        }

        private static string FormatActiveStates(GameSnapshot snapshot)
        {
            if (snapshot.ActiveStates.Count == 0)
            {
                return "(none)";
            }

            StringBuilder builder = new StringBuilder();

            for (int i = 0; i < snapshot.ActiveStates.Count; i++)
            {
                ActiveStateEffect state = snapshot.ActiveStates[i];
                if (i > 0)
                {
                    builder.Append(", ");
                }

                builder.Append(state.StateId);
                if (state.RemainingTurns >= 0)
                {
                    builder.Append(" ");
                    builder.Append(state.RemainingTurns);
                    builder.Append("T");
                }
            }

            return builder.ToString();
        }

        private static bool ContainsActiveState(IReadOnlyList<ActiveStateEffect> activeStates, string stateId)
        {
            for (int i = 0; i < activeStates.Count; i++)
            {
                if (activeStates[i].StateId == stateId)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
