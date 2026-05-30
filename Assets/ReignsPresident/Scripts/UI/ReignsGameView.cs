using System;
using System.Collections.Generic;
using System.Text;
using ReignsPresident.Game;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ReignsPresident.UI
{
    public sealed class ReignsGameView : MonoBehaviour
    {
        private readonly List<StatBar> _statBars = new List<StatBar>();

        private ReignsEngine _engine;
        private Font _font;
        private Text _turnText;
        private Text _cardIdText;
        private Text _characterText;
        private Text _cardText;
        private Text _resultText;
        private Text _stateText;
        private Button _leftButton;
        private Text _leftButtonText;
        private Button _rightButton;
        private Text _rightButtonText;
        private GameObject _endingPanel;
        private Text _endingTitleText;
        private Text _endingBodyText;
        private Text _endingEvaluationText;
        private Button _endingRestartButton;

        public void Bind(ReignsEngine engine)
        {
            _engine = engine;

            if (_turnText == null)
            {
                BuildUi();
            }

            Refresh();
        }

        public void Refresh()
        {
            if (_engine == null || _turnText == null)
            {
                return;
            }

            GameSnapshot snapshot = _engine.Snapshot;
            _turnText.text = "Turn " + snapshot.Turn + " / " + ReignsConstants.MaxTurns;
            _cardIdText.text = snapshot.CurrentCard == null ? string.Empty : snapshot.CurrentCard.Id;

            UpdateStats(snapshot.Stats);
            UpdateCard(snapshot);
            UpdateStates(snapshot);
            UpdateEnding(snapshot.CurrentEnding);
        }

        private void BuildUi()
        {
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (_font == null)
            {
                _font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            EnsureEventSystem();

            GameObject canvasObject = new GameObject("Reigns Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);

            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;

            Image background = CreateImage(canvasObject.transform, "Background", new Color(0.09f, 0.09f, 0.08f, 1f));
            Stretch(background.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            RectTransform header = CreatePanel(canvasObject.transform, "Header", new Color(0.14f, 0.14f, 0.13f, 0.96f));
            Stretch(header, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(28f, -98f), new Vector2(-28f, -18f));

            _turnText = CreateText(header, "Turn", 24, Color.white, TextAnchor.MiddleLeft);
            Stretch(_turnText.rectTransform, new Vector2(0f, 0f), new Vector2(0.25f, 1f), new Vector2(20f, 0f), new Vector2(-8f, 0f));

            _cardIdText = CreateText(header, "CardId", 16, new Color(0.76f, 0.73f, 0.66f, 1f), TextAnchor.MiddleRight);
            Stretch(_cardIdText.rectTransform, new Vector2(0.82f, 0f), new Vector2(1f, 1f), new Vector2(0f, 0f), new Vector2(-20f, 0f));

            CreateStatBar(header, "국민", StatKey.People, new Color(0.86f, 0.36f, 0.32f, 1f), 0.25f, 0.39f);
            CreateStatBar(header, "시장", StatKey.Market, new Color(0.89f, 0.68f, 0.24f, 1f), 0.39f, 0.53f);
            CreateStatBar(header, "안보", StatKey.Security, new Color(0.30f, 0.66f, 0.62f, 1f), 0.53f, 0.67f);
            CreateStatBar(header, "신뢰", StatKey.Trust, new Color(0.55f, 0.58f, 0.86f, 1f), 0.67f, 0.81f);

            RectTransform cardPanel = CreatePanel(canvasObject.transform, "Card Panel", new Color(0.93f, 0.91f, 0.84f, 1f));
            Stretch(cardPanel, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-330f, -180f), new Vector2(330f, 180f));

            _characterText = CreateText(cardPanel, "Character", 24, new Color(0.13f, 0.12f, 0.1f, 1f), TextAnchor.MiddleCenter);
            Stretch(_characterText.rectTransform, new Vector2(0f, 0.78f), new Vector2(1f, 0.95f), new Vector2(34f, 0f), new Vector2(-34f, 0f));

            _cardText = CreateText(cardPanel, "Card Text", 28, new Color(0.08f, 0.08f, 0.07f, 1f), TextAnchor.MiddleCenter);
            _cardText.horizontalOverflow = HorizontalWrapMode.Wrap;
            _cardText.verticalOverflow = VerticalWrapMode.Truncate;
            _cardText.resizeTextForBestFit = true;
            _cardText.resizeTextMinSize = 18;
            _cardText.resizeTextMaxSize = 28;
            Stretch(_cardText.rectTransform, new Vector2(0f, 0.21f), new Vector2(1f, 0.79f), new Vector2(44f, 0f), new Vector2(-44f, 0f));

            _leftButton = CreateButton(canvasObject.transform, "Left Button", new Color(0.22f, 0.22f, 0.20f, 1f), out _leftButtonText);
            Stretch(_leftButton.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-514f, -250f), new Vector2(-58f, -188f));
            _leftButton.onClick.AddListener(() => Choose(ChoiceSide.Left));

            _rightButton = CreateButton(canvasObject.transform, "Right Button", new Color(0.22f, 0.22f, 0.20f, 1f), out _rightButtonText);
            Stretch(_rightButton.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(58f, -250f), new Vector2(514f, -188f));
            _rightButton.onClick.AddListener(() => Choose(ChoiceSide.Right));

            _resultText = CreateText(canvasObject.transform, "Result", 20, new Color(0.91f, 0.88f, 0.78f, 1f), TextAnchor.UpperCenter);
            _resultText.horizontalOverflow = HorizontalWrapMode.Wrap;
            _resultText.verticalOverflow = VerticalWrapMode.Truncate;
            Stretch(_resultText.rectTransform, new Vector2(0.5f, 0.03f), new Vector2(0.5f, 0.19f), new Vector2(-460f, 0f), new Vector2(460f, 0f));

            _stateText = CreateText(canvasObject.transform, "States", 16, new Color(0.74f, 0.77f, 0.72f, 1f), TextAnchor.UpperRight);
            _stateText.horizontalOverflow = HorizontalWrapMode.Wrap;
            Stretch(_stateText.rectTransform, new Vector2(1f, 0.2f), new Vector2(1f, 0.5f), new Vector2(-315f, 0f), new Vector2(-28f, 0f));

            BuildEndingPanel(canvasObject.transform);
        }

        private void BuildEndingPanel(Transform parent)
        {
            RectTransform panel = CreatePanel(parent, "Ending Panel", new Color(0.06f, 0.06f, 0.055f, 0.96f));
            Stretch(panel, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-390f, -210f), new Vector2(390f, 210f));
            _endingPanel = panel.gameObject;

            _endingTitleText = CreateText(panel, "Ending Title", 32, Color.white, TextAnchor.MiddleCenter);
            Stretch(_endingTitleText.rectTransform, new Vector2(0f, 0.76f), new Vector2(1f, 0.95f), new Vector2(40f, 0f), new Vector2(-40f, 0f));

            _endingBodyText = CreateText(panel, "Ending Body", 22, new Color(0.92f, 0.89f, 0.78f, 1f), TextAnchor.MiddleCenter);
            _endingBodyText.horizontalOverflow = HorizontalWrapMode.Wrap;
            _endingBodyText.verticalOverflow = VerticalWrapMode.Truncate;
            _endingBodyText.resizeTextForBestFit = true;
            _endingBodyText.resizeTextMinSize = 16;
            _endingBodyText.resizeTextMaxSize = 22;
            Stretch(_endingBodyText.rectTransform, new Vector2(0f, 0.34f), new Vector2(1f, 0.75f), new Vector2(52f, 0f), new Vector2(-52f, 0f));

            _endingEvaluationText = CreateText(panel, "Ending Evaluation", 20, new Color(0.74f, 0.77f, 0.72f, 1f), TextAnchor.MiddleCenter);
            _endingEvaluationText.horizontalOverflow = HorizontalWrapMode.Wrap;
            Stretch(_endingEvaluationText.rectTransform, new Vector2(0f, 0.18f), new Vector2(1f, 0.34f), new Vector2(60f, 0f), new Vector2(-60f, 0f));

            Text restartText;
            _endingRestartButton = CreateButton(panel, "Restart Button", new Color(0.78f, 0.29f, 0.25f, 1f), out restartText);
            restartText.text = "Restart";
            Stretch(_endingRestartButton.GetComponent<RectTransform>(), new Vector2(0.5f, 0.04f), new Vector2(0.5f, 0.16f), new Vector2(-115f, 0f), new Vector2(115f, 0f));
            _endingRestartButton.onClick.AddListener(Restart);
            _endingPanel.SetActive(false);
        }

        private void Choose(ChoiceSide side)
        {
            if (_engine == null)
            {
                return;
            }

            _engine.Choose(side);
            Refresh();
        }

        private void Restart()
        {
            if (_engine == null)
            {
                return;
            }

            _engine.StartNewGame();
            Refresh();
        }

        private void UpdateCard(GameSnapshot snapshot)
        {
            if (snapshot.CurrentCard == null)
            {
                _characterText.text = string.Empty;
                _cardText.text = string.Empty;
                _leftButtonText.text = string.Empty;
                _rightButtonText.text = string.Empty;
                _leftButton.interactable = false;
                _rightButton.interactable = false;
                return;
            }

            _characterText.text = snapshot.CurrentCard.Character;
            _cardText.text = snapshot.CurrentCard.Text;
            _leftButtonText.text = snapshot.CurrentCard.Left.Label;
            _rightButtonText.text = snapshot.CurrentCard.Right.Label;
            _leftButton.interactable = snapshot.CurrentEnding == null;
            _rightButton.interactable = snapshot.CurrentEnding == null;
            _resultText.text = snapshot.LastResultText;
        }

        private void UpdateStats(StatBlock stats)
        {
            for (int i = 0; i < _statBars.Count; i++)
            {
                StatBar bar = _statBars[i];
                int value = stats.Get(bar.Key);
                bar.ValueText.text = value.ToString();
                bar.Fill.fillAmount = Mathf.Clamp01(value / 100f);
            }
        }

        private void UpdateStates(GameSnapshot snapshot)
        {
            if (snapshot.ActiveStates.Count == 0)
            {
                _stateText.text = string.Empty;
                return;
            }

            StringBuilder builder = new StringBuilder();
            builder.AppendLine("상태");

            for (int i = 0; i < snapshot.ActiveStates.Count; i++)
            {
                ActiveStateEffect active = snapshot.ActiveStates[i];
                GameStateEffect effect = _engine.GetStateEffect(active.StateId);
                builder.Append(effect == null ? active.StateId : effect.Name);
                if (active.RemainingTurns > 0)
                {
                    builder.Append(" ");
                    builder.Append(active.RemainingTurns);
                    builder.Append("T");
                }

                if (i < snapshot.ActiveStates.Count - 1)
                {
                    builder.AppendLine();
                }
            }

            _stateText.text = builder.ToString();
        }

        private void UpdateEnding(Ending ending)
        {
            bool hasEnding = ending != null;
            _endingPanel.SetActive(hasEnding);

            if (!hasEnding)
            {
                return;
            }

            _endingTitleText.text = ending.Name;
            _endingBodyText.text = ending.Body;
            _endingEvaluationText.text = ending.Evaluation;
            _leftButton.interactable = false;
            _rightButton.interactable = false;
        }

        private void CreateStatBar(Transform parent, string label, StatKey key, Color fillColor, float minX, float maxX)
        {
            RectTransform root = CreatePanel(parent, label + " Stat", new Color(0.08f, 0.08f, 0.075f, 1f));
            Stretch(root, new Vector2(minX, 0.18f), new Vector2(maxX, 0.82f), new Vector2(6f, 0f), new Vector2(-6f, 0f));

            Text labelText = CreateText(root, label, 14, Color.white, TextAnchor.MiddleLeft);
            Stretch(labelText.rectTransform, new Vector2(0f, 0f), new Vector2(0.38f, 1f), new Vector2(8f, 0f), new Vector2(0f, 0f));

            Image fillBack = CreateImage(root, "Bar Back", new Color(0.17f, 0.17f, 0.15f, 1f));
            Stretch(fillBack.rectTransform, new Vector2(0.38f, 0.25f), new Vector2(0.82f, 0.75f), Vector2.zero, Vector2.zero);

            Image fill = CreateImage(fillBack.transform, "Bar Fill", fillColor);
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = 0;
            Stretch(fill.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            Text valueText = CreateText(root, "Value", 14, Color.white, TextAnchor.MiddleRight);
            Stretch(valueText.rectTransform, new Vector2(0.82f, 0f), new Vector2(1f, 1f), new Vector2(0f, 0f), new Vector2(-8f, 0f));

            _statBars.Add(new StatBar(key, fill, valueText));
        }

        private Button CreateButton(Transform parent, string name, Color color, out Text label)
        {
            GameObject buttonObject = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);

            Image image = buttonObject.GetComponent<Image>();
            image.color = color;

            Button button = buttonObject.GetComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = color;
            colors.highlightedColor = new Color(color.r + 0.08f, color.g + 0.08f, color.b + 0.08f, color.a);
            colors.pressedColor = new Color(color.r * 0.82f, color.g * 0.82f, color.b * 0.82f, color.a);
            colors.disabledColor = new Color(0.16f, 0.16f, 0.15f, 0.75f);
            button.colors = colors;

            label = CreateText(buttonObject.transform, "Label", 20, Color.white, TextAnchor.MiddleCenter);
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 13;
            label.resizeTextMaxSize = 20;
            Stretch(label.rectTransform, Vector2.zero, Vector2.one, new Vector2(12f, 0f), new Vector2(-12f, 0f));
            return button;
        }

        private RectTransform CreatePanel(Transform parent, string name, Color color)
        {
            Image image = CreateImage(parent, name, color);
            return image.rectTransform;
        }

        private Image CreateImage(Transform parent, string name, Color color)
        {
            GameObject imageObject = new GameObject(name, typeof(RectTransform), typeof(Image));
            imageObject.transform.SetParent(parent, false);

            Image image = imageObject.GetComponent<Image>();
            image.color = color;
            return image;
        }

        private Text CreateText(Transform parent, string name, int fontSize, Color color, TextAnchor alignment)
        {
            GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(parent, false);

            Text text = textObject.GetComponent<Text>();
            text.font = _font;
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = alignment;
            text.raycastTarget = false;
            return text;
        }

        private static void Stretch(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
        }

        private static void EnsureEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() != null)
            {
                return;
            }

            GameObject eventSystemObject = new GameObject("EventSystem", typeof(EventSystem));
            Type inputSystemModule = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (inputSystemModule != null)
            {
                eventSystemObject.AddComponent(inputSystemModule);
            }
            else
            {
                eventSystemObject.AddComponent<StandaloneInputModule>();
            }

            eventSystemObject.transform.SetAsLastSibling();
        }

        private sealed class StatBar
        {
            public readonly StatKey Key;
            public readonly Image Fill;
            public readonly Text ValueText;

            public StatBar(StatKey key, Image fill, Text valueText)
            {
                Key = key;
                Fill = fill;
                ValueText = valueText;
            }
        }
    }
}
