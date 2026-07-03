using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using BD2MOD.Managers;
using BD2MOD.Managers.Features.Equipment;
using BD2MOD.Managers.Features.Fishing;
using BD2MOD.UI.Tabs;
using BD2MOD.UI.Theme;

namespace BD2MOD.UI
{
    /// <summary>
    /// Orchestrator UI: window, header, tab bar, status bar.
    /// Mỗi tab tự lo phần render nội dung của mình (xem UI/Tabs/*).
    /// </summary>
    public class UIManager
    {
        private readonly UIStyles _styles = new UIStyles();
        private readonly List<IUITab> _tabs = new List<IUITab>();

        // State
        private bool _showMenu;
        private bool _isOperationInProgress;
        private string _currentSceneName = "";
        private int _currentTab;
        private bool _minimized;
        private Rect _windowRect;

        public bool ShowMenu { get => _showMenu; set => _showMenu = value; }
        public bool IsOperationInProgress { get => _isOperationInProgress; set => _isOperationInProgress = value; }
        public string CurrentSceneName { get => _currentSceneName; set => _currentSceneName = value; }

        public UIManager(MonoBehaviour runner,
            ObjectManager objectManager,
            TeleportInteractManager teleportInteractManager,
            TimeScaleManager timeScaleManager,
            ResolutionManager resolutionManager,
            FishingManager fishingManager,
            EquipmentModManager equipmentModManager)
        {
            _windowRect = new Rect(20, 20, UITheme.WindowWidth, UITheme.WindowMinHeight);

            _tabs.Add(new GeneralTab(timeScaleManager, resolutionManager));
            _tabs.Add(new ModsTab(fishingManager, equipmentModManager));
            _tabs.Add(new ObjectsTab(runner, objectManager, teleportInteractManager,
                () => _isOperationInProgress,
                v => _isOperationInProgress = v));
        }

        ~UIManager() { Cleanup(); }

        public void Cleanup()
        {
            TextureCache.Clear();
            _styles.Invalidate();
        }

        public void OnGUI()
        {
            if (!_showMenu) return;

            var sceneName = SceneManager.GetActiveScene().name;
            if (string.IsNullOrEmpty(sceneName)) return;

            _styles.EnsureBuilt();

            // Dynamic height
            float h;
            if (_minimized)
            {
                h = UITheme.HeaderHeight;
            }
            else
            {
                h = (_currentTab == 2) ? UITheme.WindowMaxHeight : UITheme.WindowMinHeight;
            }
            _windowRect.width = UITheme.WindowWidth;
            _windowRect.height = h;

            _windowRect = GUILayout.Window(UITheme.WindowId, _windowRect, DrawWindow, GUIContent.none, _styles.Window);
        }

        private void DrawWindow(int id)
        {
            // Tick interactive components
            foreach (var t in _tabs) t.Tick();

            // Reserve layout space cho header ở trên cùng
            GUILayout.Space(UITheme.HeaderHeight);

            if (!_minimized)
            {
                DrawTabBar();

                // Content area - chừa chỗ cho status bar phía dưới
                float contentHeight = _windowRect.height
                                      - UITheme.HeaderHeight
                                      - UITheme.TabHeight
                                      - UITheme.StatusBarHeight
                                      - UITheme.SpacingMd;
                if (contentHeight < 60f) contentHeight = 60f;

                GUILayout.BeginVertical(_styles.Panel, GUILayout.Height(contentHeight));
                if (_currentTab >= 0 && _currentTab < _tabs.Count)
                {
                    _tabs[_currentTab].Draw(_styles);
                }
                GUILayout.EndVertical();
            }

            // Overlay header & status bar (absolute) sau khi layout đã xong
            DrawHeader();
            if (!_minimized) DrawStatusBar();

            // Drag area = header (chừa vùng nút bên phải)
            GUI.DragWindow(new Rect(0, 0, _windowRect.width - 60, UITheme.HeaderHeight));
        }

        private void DrawHeader()
        {
            var headerRect = new Rect(0, 0, _windowRect.width, UITheme.HeaderHeight);
            GUI.DrawTexture(headerRect, TextureCache.Get(UITheme.HeaderBg));

            // Title left
            string title = $"BD2 MOD v2.0";
            string subtitle = string.IsNullOrEmpty(_currentSceneName) ? "" : _currentSceneName;
            GUI.Label(new Rect(0, 0, _windowRect.width - 80, UITheme.HeaderHeight),
                $"  {title}    |    {subtitle}", _styles.Header);

            // Buttons (minimize, close) - positioned absolute
            float btnSize = 24f;
            float btnY = (UITheme.HeaderHeight - btnSize) * 0.5f;
            float rightPad = 6f;

            // Close
            var closeRect = new Rect(_windowRect.width - btnSize - rightPad, btnY, btnSize, btnSize);
            if (GUI.Button(closeRect, "X", _styles.CloseButton))
            {
                _showMenu = false;
            }

            // Minimize
            var minRect = new Rect(closeRect.x - btnSize - 4, btnY, btnSize, btnSize);
            string minLabel = _minimized ? "+" : "-";
            if (GUI.Button(minRect, minLabel, _styles.CloseButton))
            {
                _minimized = !_minimized;
            }
        }

        private void DrawTabBar()
        {
            GUILayout.BeginHorizontal();
            for (int i = 0; i < _tabs.Count; i++)
            {
                var t = _tabs[i];
                var style = (_currentTab == i) ? _styles.TabActive : _styles.TabInactive;
                string label = string.IsNullOrEmpty(t.Icon) ? t.Title : $"{t.Icon}  {t.Title}";
                if (GUILayout.Button(label, style, GUILayout.ExpandWidth(true), GUILayout.Height(UITheme.TabHeight)))
                {
                    _currentTab = i;
                }
            }
            GUILayout.EndHorizontal();
            GUILayout.Space(UITheme.SpacingSm);
        }

        private void DrawStatusBar()
        {
            string status = _isOperationInProgress
                ? "Working..."
                : "Ready  |  Insert/Home: Toggle  |  1-5: Speed";

            var rect = new Rect(0, _windowRect.height - UITheme.StatusBarHeight,
                _windowRect.width, UITheme.StatusBarHeight);
            GUI.DrawTexture(rect, TextureCache.Get(UITheme.StatusBarBg));
            GUI.Label(rect, status, _styles.StatusBar);
        }
    }
}
