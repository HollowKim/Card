using ReignsPresident.Game;
using UnityEngine;

namespace ReignsPresident.UI
{
    public sealed class ReignsGameBootstrap : MonoBehaviour
    {
        [SerializeField] private bool createViewOnAwake = true;
        [SerializeField] private bool bindDebugPanel = true;

        private ReignsEngine _engine;
        private ReignsGameView _view;

        public ReignsEngine Engine => _engine;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureBootstrapExists()
        {
            if (FindFirstObjectByType<ReignsGameBootstrap>() != null)
            {
                return;
            }

            GameObject bootstrapObject = new GameObject("Reigns Game Bootstrap");
            bootstrapObject.AddComponent<ReignsGameBootstrap>();
        }

        private void Awake()
        {
            _engine = new ReignsEngine();

            if (createViewOnAwake)
            {
                _view = FindFirstObjectByType<ReignsGameView>();
                if (_view == null)
                {
                    GameObject viewObject = new GameObject("Reigns Game View");
                    _view = viewObject.AddComponent<ReignsGameView>();
                }

                _view.Bind(_engine);
            }

            if (bindDebugPanel)
            {
                ReignsDebugPanel debugPanel = FindFirstObjectByType<ReignsDebugPanel>();
                if (debugPanel != null)
                {
                    debugPanel.Bind(_engine);
                }
            }
        }

        public void ChooseLeft()
        {
            _engine.Choose(ChoiceSide.Left);
            RefreshView();
        }

        public void ChooseRight()
        {
            _engine.Choose(ChoiceSide.Right);
            RefreshView();
        }

        public void Restart()
        {
            _engine.StartNewGame();
            RefreshView();
        }

        private void RefreshView()
        {
            if (_view != null)
            {
                _view.Refresh();
            }
        }
    }
}
