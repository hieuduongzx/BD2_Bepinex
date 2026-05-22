using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using BD2MOD.Managers;
using BD2MOD.Managers.Features;
using BD2MOD.Managers.Features.Fishing;
using BD2MOD.Managers.Features.Equipment;
using BD2MOD.Constants;

namespace BD2MOD.UI
{
    /// <summary>
    /// Quản lý UI cho mod
    /// </summary>
    public class UIManager
    {
        private MonoBehaviour coroutineRunner;
        private ObjectManager objectManager;
        private TeleportInteractManager teleportInteractManager;
        private TimeScaleManager timeScaleManager;
        private ResolutionManager resolutionManager;
        private FishingManager fishingManager;
        private EquipmentModManager equipmentModManager;

        // UI State
        private bool showMenu = false;
        private bool isOperationInProgress = false;
        private Vector2 mainScrollPosition;
        private string searchText = "";
        private string currentSceneName = "";
        private string critRateText = "1.0";
        private string pendingConfirmActionKey = "";
        private float pendingConfirmExpireTime = 0f;
        
        // Custom speed inputs - dynamic list
        private List<string> customSpeedInputs = new List<string>();
        private const int MAX_SPEED_SLOTS = 10;
        private const int MIN_SPEED_SLOTS = 1;
        private const float MIN_VALID_SPEED = 0.1f;
        private const float MAX_VALID_SPEED = 20f;
        private const float CONFIRM_TIMEOUT_SECONDS = 2.5f;

        // Tab State
        private int currentTab = 0;
        private readonly string[] tabNames = { "General", "Mods", "Objects" };

        // Collapsible sections state
        private Dictionary<string, bool> expandedSections = new Dictionary<string, bool>();

        // Window
        private Rect windowRect;
        private const float WINDOW_WIDTH = 420f;
        private const float WINDOW_MIN_HEIGHT = 280f;
        private const float WINDOW_MAX_HEIGHT = 700f;

        // Colors
        private static readonly Color AccentColor = new Color(0.4f, 0.75f, 1f);
        private static readonly Color HeaderBgColor = new Color(0.15f, 0.15f, 0.2f, 0.95f);
        private static readonly Color PanelBgColor = new Color(0.12f, 0.12f, 0.15f, 0.95f);
        private static readonly Color ButtonColor = new Color(0.25f, 0.25f, 0.3f);
        private static readonly Color ButtonHoverColor = new Color(0.35f, 0.35f, 0.45f);
        private static readonly Color ActiveButtonColor = new Color(0.3f, 0.5f, 0.7f);
        private static readonly Color TabActiveColor = new Color(0.3f, 0.55f, 0.8f);
        private static readonly Color TabInactiveColor = new Color(0.18f, 0.18f, 0.22f);
        private static readonly Color SeparatorColor = new Color(0.4f, 0.4f, 0.5f, 0.5f);
        private static readonly Color ItemColor = new Color(0.2f, 0.2f, 0.25f, 0.8f);
        private static readonly Color PanelInnerColor = new Color(0.18f, 0.18f, 0.22f, 0.9f);
        private static readonly Color ErrorColor = new Color(1f, 0.4f, 0.4f);
        private static readonly Color ConfirmButtonColor = new Color(0.85f, 0.45f, 0.2f, 1f);

        // Cached styles
        private GUIStyle windowStyle;
        private GUIStyle headerStyle;
        private GUIStyle sectionHeaderStyle;
        private GUIStyle buttonStyle;
        private GUIStyle activeButtonStyle;
        private GUIStyle smallButtonStyle;
        private GUIStyle labelStyle;
        private GUIStyle searchFieldStyle;
        private GUIStyle panelStyle;
        private GUIStyle itemStyle;
        private GUIStyle toggleStyle;
        private GUIStyle tabActiveStyle;
        private GUIStyle tabInactiveStyle;
        private GUIStyle separatorStyle;
        private GUIStyle headerHintStyle;
        private GUIStyle invalidInputStyle;
        private GUIStyle confirmButtonStyle;
        private bool stylesInitialized = false;

        // Textures - Sử dụng cache để tránh tạo mới liên tục
        private Texture2D panelBgTex;
        private Texture2D headerBgTex;
        private Texture2D buttonTex;
        private Texture2D buttonHoverTex;
        private Texture2D activeButtonTex;
        private Texture2D tabActiveTex;
        private Texture2D tabInactiveTex;
        private Texture2D separatorTex;
        private Texture2D panelInnerTex;
        private Texture2D itemTex;
        private Texture2D confirmButtonTex;

        // Texture cache - tái sử dụng textures theo color
        private static Dictionary<Color, Texture2D> _textureCache = new Dictionary<Color, Texture2D>();

        public bool ShowMenu { get => showMenu; set => showMenu = value; }
        public bool IsOperationInProgress { get => isOperationInProgress; set => isOperationInProgress = value; }
        public string CurrentSceneName { get => currentSceneName; set => currentSceneName = value; }

        public UIManager(MonoBehaviour runner, ObjectManager objManager, TeleportInteractManager teleportManager, TimeScaleManager timeManager, ResolutionManager resManager, FishingManager fishManager, EquipmentModManager equipManager)
        {
            coroutineRunner = runner;
            objectManager = objManager;
            teleportInteractManager = teleportManager;
            timeScaleManager = timeManager;
            resolutionManager = resManager;
            fishingManager = fishManager;
            equipmentModManager = equipManager;
            windowRect = new Rect(20, 20, WINDOW_WIDTH, 400);
            
            // Initialize custom speed inputs from config
            RefreshSpeedInputsFromConfig();
        }

        /// <summary>
        /// Tạo hoặc lấy texture từ cache - tránh tạo mới liên tục
        /// </summary>
        private Texture2D GetOrCreateTexture(Color color)
        {
            if (!_textureCache.TryGetValue(color, out var texture))
            {
                texture = new Texture2D(1, 1);
                texture.SetPixel(0, 0, color);
                texture.Apply();
                _textureCache[color] = texture;
            }
            return texture;
        }

        /// <summary>
        /// Legacy method - giờ sử dụng cache
        /// </summary>
        private Texture2D MakeTex(Color color)
        {
            return GetOrCreateTexture(color);
        }

        /// <summary>
        /// Cleanup tất cả textures - gọi khi destroy
        /// </summary>
        public void Cleanup()
        {
            foreach (var texture in _textureCache.Values)
            {
                if (texture != null)
                {
                    Object.Destroy(texture);
                }
            }
            _textureCache.Clear();
            stylesInitialized = false;
        }

        private void InitStyles()
        {
            if (stylesInitialized) return;

            // Create textures using cache
            panelBgTex = GetOrCreateTexture(PanelBgColor);
            headerBgTex = GetOrCreateTexture(HeaderBgColor);
            buttonTex = GetOrCreateTexture(ButtonColor);
            buttonHoverTex = GetOrCreateTexture(ButtonHoverColor);
            activeButtonTex = GetOrCreateTexture(ActiveButtonColor);
            tabActiveTex = GetOrCreateTexture(TabActiveColor);
            tabInactiveTex = GetOrCreateTexture(TabInactiveColor);
            separatorTex = GetOrCreateTexture(SeparatorColor);
            panelInnerTex = GetOrCreateTexture(PanelInnerColor);
            itemTex = GetOrCreateTexture(ItemColor);
            confirmButtonTex = GetOrCreateTexture(ConfirmButtonColor);

            // Window style
            windowStyle = new GUIStyle(GUI.skin.window)
            {
                padding = new RectOffset(0, 0, 0, 0),
                border = new RectOffset(0, 0, 0, 0)
            };
            windowStyle.normal.background = panelBgTex;
            windowStyle.onNormal.background = panelBgTex;

            // Header style
            headerStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 14,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft,
                padding = new RectOffset(12, 12, 8, 8)
            };
            headerStyle.normal.textColor = AccentColor;

            headerHintStyle = new GUIStyle(headerStyle)
            {
                fontSize = 10,
                fontStyle = FontStyle.Normal,
                alignment = TextAnchor.MiddleRight,
                padding = new RectOffset(12, 12, 8, 8)
            };
            headerHintStyle.normal.textColor = new Color(0.8f, 0.85f, 0.95f);

            // Section header style
            sectionHeaderStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft,
                padding = new RectOffset(8, 8, 6, 6)
            };
            sectionHeaderStyle.normal.textColor = Color.white;

            // Button style
            buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 11,
                fontStyle = FontStyle.Normal,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(8, 8, 4, 4),
                margin = new RectOffset(2, 2, 2, 2)
            };
            buttonStyle.normal.background = buttonTex;
            buttonStyle.normal.textColor = Color.white;
            buttonStyle.hover.background = buttonHoverTex;
            buttonStyle.hover.textColor = Color.white;
            buttonStyle.active.background = buttonHoverTex;

            // Active button style
            activeButtonStyle = new GUIStyle(buttonStyle);
            activeButtonStyle.normal.background = activeButtonTex;
            activeButtonStyle.normal.textColor = Color.white;
            activeButtonStyle.fontStyle = FontStyle.Bold;

            // Small button style
            smallButtonStyle = new GUIStyle(buttonStyle)
            {
                fontSize = 10,
                padding = new RectOffset(4, 4, 2, 2),
                fixedHeight = 22
            };

            confirmButtonStyle = new GUIStyle(smallButtonStyle);
            confirmButtonStyle.normal.background = confirmButtonTex;
            confirmButtonStyle.hover.background = confirmButtonTex;
            confirmButtonStyle.active.background = confirmButtonTex;
            confirmButtonStyle.normal.textColor = Color.white;
            confirmButtonStyle.fontStyle = FontStyle.Bold;

            // Label style
            labelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 11,
                alignment = TextAnchor.MiddleLeft,
                padding = new RectOffset(4, 4, 2, 2)
            };
            labelStyle.normal.textColor = new Color(0.85f, 0.85f, 0.85f);

            // Search field style
            searchFieldStyle = new GUIStyle(GUI.skin.textField)
            {
                fontSize = 11,
                padding = new RectOffset(8, 8, 4, 4)
            };
            searchFieldStyle.normal.textColor = Color.white;

            invalidInputStyle = new GUIStyle(searchFieldStyle);
            invalidInputStyle.normal.textColor = ErrorColor;
            invalidInputStyle.focused.textColor = ErrorColor;

            // Panel style
            panelStyle = new GUIStyle()
            {
                padding = new RectOffset(8, 8, 6, 6),
                margin = new RectOffset(4, 4, 4, 4)
            };
            panelStyle.normal.background = panelInnerTex;

            // Item style
            itemStyle = new GUIStyle()
            {
                padding = new RectOffset(6, 6, 3, 3),
                margin = new RectOffset(0, 0, 1, 1)
            };
            itemStyle.normal.background = itemTex;

            // Toggle style
            toggleStyle = new GUIStyle(GUI.skin.toggle)
            {
                fontSize = 12,
                fontStyle = FontStyle.Bold
            };
            toggleStyle.normal.textColor = Color.white;

            // Tab styles
            tabActiveStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 12,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(12, 12, 6, 6),
                margin = new RectOffset(0, 0, 0, 0)
            };
            tabActiveStyle.normal.background = tabActiveTex;
            tabActiveStyle.normal.textColor = Color.white;
            tabActiveStyle.hover.background = tabActiveTex;
            tabActiveStyle.active.background = tabActiveTex;

            tabInactiveStyle = new GUIStyle(tabActiveStyle);
            tabInactiveStyle.normal.background = tabInactiveTex;
            tabInactiveStyle.normal.textColor = new Color(0.7f, 0.7f, 0.7f);
            tabInactiveStyle.hover.background = buttonHoverTex;
            tabInactiveStyle.fontStyle = FontStyle.Normal;

            // Separator style
            separatorStyle = new GUIStyle()
            {
                fixedHeight = 1,
                margin = new RectOffset(8, 8, 8, 8)
            };
            separatorStyle.normal.background = separatorTex;

            stylesInitialized = true;
        }

        ~UIManager()
        {
            Cleanup();
        }

        public void OnGUI()
        {
            if (!showMenu) return;

            var currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            if (string.IsNullOrEmpty(currentScene) || currentScene == "Empty") return;

            InitStyles();

            // Calculate dynamic height based on current tab
            float height = (currentTab == 2) ? WINDOW_MAX_HEIGHT : WINDOW_MIN_HEIGHT;
            windowRect.height = height;

            windowRect = GUILayout.Window(19750, windowRect, DrawWindow, "", windowStyle);
        }

        private void DrawWindow(int id)
        {
            UpdateConfirmState();
            GUILayout.BeginVertical();
            
            // Header
            DrawHeader();
            
            // Tab Bar
            DrawTabBar();
            
            // Content based on selected tab
            GUILayout.BeginVertical(panelStyle);
            switch (currentTab)
            {
                case 0:
                    DrawGeneralTab();
                    break;
                case 1:
                    DrawModsTab();
                    break;
                case 2:
                    DrawObjectsTab();
                    break;
            }
            GUILayout.EndVertical();
            
            GUILayout.EndVertical();

            // Draggable from header area
            GUI.DragWindow(new Rect(0, 0, windowRect.width, 35));
        }

        private void DrawHeader()
        {
            GUILayout.BeginHorizontal();
            GUILayout.Box("", GUILayout.ExpandWidth(true), GUILayout.Height(35));
            GUILayout.EndHorizontal();

            var headerRect = GUILayoutUtility.GetLastRect();
            GUI.DrawTexture(headerRect, headerBgTex);
            GUI.Label(headerRect, $"BD2 MOD v1.0  |  {currentSceneName}", headerStyle);
            GUI.Label(headerRect, "Toggle: Insert/Home  |  Speed: 1-5", headerHintStyle);
        }

        private void DrawTabBar()
        {
            GUILayout.BeginHorizontal();
            for (int i = 0; i < tabNames.Length; i++)
            {
                var style = (currentTab == i) ? tabActiveStyle : tabInactiveStyle;
                if (GUILayout.Button(tabNames[i], style, GUILayout.ExpandWidth(true), GUILayout.Height(28)))
                {
                    currentTab = i;
                }
            }
            GUILayout.EndHorizontal();
            GUILayout.Space(4);
        }

        // ==================== TAB 1: GENERAL ====================
        private void DrawGeneralTab()
        {
            DrawSpeedControl();
            GUILayout.Space(6);
            DrawSeparator();
            GUILayout.Space(6);
            DrawResolutionControl();
        }

        private void RefreshSpeedInputsFromConfig()
        {
            customSpeedInputs.Clear();
            for (int i = 0; i < ModConfiguration.TimeScaleOptions.Length; i++)
            {
                customSpeedInputs.Add(ModConfiguration.TimeScaleOptions[i].ToString());
            }
        }

        private void AddSpeedSlot()
        {
            if (ModConfiguration.TimeScaleOptions.Length >= MAX_SPEED_SLOTS)
            {
                Debug.LogWarning("[BD2MOD] Maximum speed slots reached (" + MAX_SPEED_SLOTS + ")");
                return;
            }

            // Add new slot with default value
            var newList = new List<float>(ModConfiguration.TimeScaleOptions);
            newList.Add(newList[newList.Count - 1] + 1.0f);
            ModConfiguration.TimeScaleOptions = newList.ToArray();
            customSpeedInputs.Add(newList[newList.Count - 1].ToString());

            // Save to config
            ConfigManager.SaveCurrentConfig();
            Debug.Log("[BD2MOD] Added new speed slot. Total slots: " + ModConfiguration.TimeScaleOptions.Length);
        }

        private void RemoveSpeedSlot(int index)
        {
            if (ModConfiguration.TimeScaleOptions.Length <= MIN_SPEED_SLOTS)
            {
                Debug.LogWarning("[BD2MOD] Cannot remove. Minimum speed slots (" + MIN_SPEED_SLOTS + ") required.");
                return;
            }

            var newList = new List<float>(ModConfiguration.TimeScaleOptions);
            newList.RemoveAt(index);
            ModConfiguration.TimeScaleOptions = newList.ToArray();
            customSpeedInputs.RemoveAt(index);

            // Save to config
            ConfigManager.SaveCurrentConfig();
            Debug.Log("[BD2MOD] Removed speed slot at index " + index + ". Total slots: " + ModConfiguration.TimeScaleOptions.Length);
        }

        private void DrawSpeedControl()
        {
            GUILayout.BeginVertical(panelStyle);
            
            // Header with + button
            GUILayout.BeginHorizontal();
            GUILayout.Label($"Game Speed ({ModConfiguration.TimeScaleOptions.Length}/{MAX_SPEED_SLOTS})", sectionHeaderStyle);
            GUILayout.FlexibleSpace();
            
            if (GUILayout.Button("+", smallButtonStyle, GUILayout.Width(28), GUILayout.Height(24)))
            {
                AddSpeedSlot();
            }
            GUILayout.EndHorizontal();
            
            // Speed slots
            for (int i = 0; i < ModConfiguration.TimeScaleOptions.Length; i++)
            {
                GUILayout.BeginHorizontal();
                
                var scale = timeScaleManager.TimeScaleOptions[i];
                var isActive = Mathf.Approximately(timeScaleManager.CurrentTimeScale, scale);
                var style = isActive ? activeButtonStyle : buttonStyle;
                bool isInputValid = TryParseValidSpeedInput(customSpeedInputs[i], out float parsedSpeed);
                
                GUILayout.Label($"{i + 1}:", labelStyle, GUILayout.Width(20));

                bool previousEnabled = GUI.enabled;
                GUI.enabled = previousEnabled && isInputValid;
                if (GUILayout.Button($"Apply", style, GUILayout.Width(50), GUILayout.Height(24)))
                {
                    ModConfiguration.TimeScaleOptions[i] = parsedSpeed;
                    ConfigManager.SaveCurrentConfig();
                    timeScaleManager.SetTimeScale(i);
                    customSpeedInputs[i] = parsedSpeed.ToString("0.##");
                    Debug.Log($"[BD2MOD] Custom speed {i + 1} set to: {parsedSpeed}x");
                }
                GUI.enabled = previousEnabled;

                var inputStyle = isInputValid ? searchFieldStyle : invalidInputStyle;
                customSpeedInputs[i] = GUILayout.TextField(customSpeedInputs[i], inputStyle, GUILayout.Width(55));
                
                // Remove button (don't show if only 1 slot left)
                if (ModConfiguration.TimeScaleOptions.Length > MIN_SPEED_SLOTS)
                {
                    if (GUILayout.Button("x", smallButtonStyle, GUILayout.Width(22), GUILayout.Height(24)))
                    {
                        RemoveSpeedSlot(i);
                        break; // Break to avoid index issues after removal
                    }
                }
                
                GUILayout.EndHorizontal();
            }
            
            GUILayout.EndVertical();
        }

        private void DrawResolutionControl()
        {
            GUILayout.BeginVertical(panelStyle);
            GUILayout.BeginHorizontal();
            GUILayout.Label("Resolution", sectionHeaderStyle);
            GUILayout.FlexibleSpace();
            GUILayout.Label(resolutionManager.GetCurrentResolutionText(), labelStyle);
            GUILayout.EndHorizontal();
            
            const int maxButtonsPerRow = 6;
            var options = resolutionManager.ResolutionOptions;

            for (int rowStart = 0; rowStart < options.Length; rowStart += maxButtonsPerRow)
            {
                GUILayout.BeginHorizontal();

                int rowEnd = Mathf.Min(rowStart + maxButtonsPerRow, options.Length);
                for (int i = rowStart; i < rowEnd; i++)
                {
                    var res = options[i];
                    var isActive = resolutionManager.CurrentResolutionIndex == i;
                    var style = isActive ? activeButtonStyle : buttonStyle;

                    var resolutionLabel = string.IsNullOrEmpty(res.label)
                        ? $"{res.width}x{res.height}"
                        : res.label;
                    if (GUILayout.Button(resolutionLabel, style, GUILayout.Width(84), GUILayout.Height(24)))
                    {
                        resolutionManager.SetResolution(i);
                    }
                }

                GUILayout.FlexibleSpace();
                GUILayout.EndHorizontal();
            }
            GUILayout.EndVertical();
        }

        // ==================== TAB 2: MODS ====================
        private void DrawModsTab()
        {
            DrawFishingControl();
            GUILayout.Space(6);
            DrawSeparator();
            GUILayout.Space(6);
            DrawEquipmentControl();
        }

        private void DrawFishingControl()
        {
            GUILayout.BeginVertical(panelStyle);
            
            // Header with icon
            GUILayout.Label("Fishing Mod", sectionHeaderStyle);
            
            // Always Crit toggle + Crit Rate input
            GUILayout.BeginHorizontal();
            var critStyle = fishingManager.AlwaysCrit ? activeButtonStyle : buttonStyle;
            if (GUILayout.Button("Always Crit", critStyle, GUILayout.Width(90), GUILayout.Height(24)))
            {
                fishingManager.ToggleCrit();
            }
            
            // Crit Rate input (only show when Always Crit is ON)
            if (fishingManager.AlwaysCrit)
            {
                GUILayout.Space(12);
                GUILayout.Label("Rate:", labelStyle, GUILayout.Width(35));

                bool isCritRateValid = TryParseValidCritRate(critRateText, out float critRateValue);
                var critInputStyle = isCritRateValid ? searchFieldStyle : invalidInputStyle;
                critRateText = GUILayout.TextField(critRateText, critInputStyle, GUILayout.Width(40));

                bool previousEnabled = GUI.enabled;
                GUI.enabled = previousEnabled && isCritRateValid;
                if (GUILayout.Button("Set", smallButtonStyle, GUILayout.Width(35)))
                {
                    fishingManager.CritRate = critRateValue;
                    critRateText = critRateValue.ToString("F2");
                    Debug.Log($"[BD2MOD] Crit Rate set to: {critRateValue * 100}%");
                }
                GUI.enabled = previousEnabled;
                GUILayout.Label($"({fishingManager.CritRate * 100:F0}%)", labelStyle, GUILayout.Width(45));
            }
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();
            
            GUILayout.EndVertical();
        }

        private void DrawEquipmentControl()
        {
            GUILayout.BeginVertical(panelStyle);
            GUILayout.Label("Equipment Mod", sectionHeaderStyle);
            
            GUILayout.BeginHorizontal();
            var style = EquipmentModManager.IsUnlimitedEquipment ? activeButtonStyle : buttonStyle;
            if (GUILayout.Button("Unlimited Upgrade", style, GUILayout.Width(160), GUILayout.Height(24)))
            {
                equipmentModManager.ToggleUnlimitedEquipment();
            }
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();
            
            GUILayout.EndVertical();
        }

        // ==================== TAB 3: OBJECTS ====================
        private void DrawObjectsTab()
        {
            DrawFieldObjectsSection();
        }
        private void DrawFieldObjectsSection()
        {
            GUILayout.BeginVertical(panelStyle);
            
            // Header with Clear All button
            GUILayout.BeginHorizontal();
            GUILayout.Label("Field Objects", sectionHeaderStyle);
            GUILayout.FlexibleSpace();
            if (DrawConfirmButton("Clear All", "Confirm?", "clear_all", 70f, !isOperationInProgress))
            {
                objectManager.ClearAllLists();
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(6);
            DrawSearchBar();
            GUILayout.Space(4);
            DrawObjectLists();
            
            GUILayout.EndVertical();
        }
        private void DrawSearchBar()
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label("Search:", labelStyle, GUILayout.Width(50));
            searchText = GUILayout.TextField(searchText, searchFieldStyle, GUILayout.ExpandWidth(true));
            if (GUILayout.Button("x", smallButtonStyle, GUILayout.Width(24)))
            {
                searchText = "";
            }
            GUILayout.EndHorizontal();
        }
        private void DrawObjectLists()
        {
            mainScrollPosition = GUILayout.BeginScrollView(mainScrollPosition, GUILayout.ExpandHeight(true));

            if (!objectManager.IsUpdating)
            {
                DrawObjectCategory("Base", objectManager.baseObjects, new Color(0.4f, 0.8f, 1f), FieldObjectConstants.FieldObjectBase);
                DrawObjectCategory("Reward", objectManager.rewardObjects, new Color(1f, 0.85f, 0.3f), FieldObjectConstants.FieldRewardObjectController);
                DrawObjectCategory("Research", objectManager.researchObjects, new Color(0.8f, 0.5f, 1f), FieldObjectConstants.FieldResearchObjectController);
                DrawObjectCategory("Monster", objectManager.monsterObjects, new Color(1f, 0.4f, 0.4f), FieldObjectConstants.FieldMonsterController);
                DrawObjectCategory("NPC", objectManager.npcObjects, new Color(0.3f, 1f, 0.8f), "NPCObjects");
                DrawObjectCategory("WayPoint", objectManager.wayPointObjects, new Color(1f, 0.6f, 0.3f), FieldObjectConstants.WayPointController);
                DrawObjectCategory("Action", objectManager.actionObjects, new Color(0.5f, 1f, 0.5f), FieldObjectConstants.FieldActionObjectController);
            }

            GUILayout.EndScrollView();
        }
        private void DrawObjectCategory(string title, List<object> objects, Color color, string propertyName)
        {
            if (objects == null) return;

            int count = objectManager.GetValidObjectCount(objects);
            string key = propertyName;
            
            if (!expandedSections.ContainsKey(key))
                expandedSections[key] = false;

            GUILayout.BeginVertical(itemStyle);
            
            // Category header row
            GUILayout.BeginHorizontal();
            
            // Expand/collapse toggle
            var arrow = expandedSections[key] ? "v" : ">";
            var titleLabel = new GUIStyle(labelStyle);
            titleLabel.normal.textColor = color;
            titleLabel.fontStyle = FontStyle.Bold;
            
            if (GUILayout.Button($"{arrow} {title} ({count})", titleLabel, GUILayout.ExpandWidth(true)))
            {
                expandedSections[key] = !expandedSections[key];
            }

            // Status indicator
            if (isOperationInProgress || (objectManager.NeedsUpdate && objectManager.PendingUpdateList == objects))
            {
                GUILayout.Label("...", labelStyle, GUILayout.Width(20));
            }

            // Refresh button
            if (GUILayout.Button("R", smallButtonStyle, GUILayout.Width(26)))
            {
                objectManager.RequestUpdate(propertyName, objects);
                expandedSections[key] = true;
            }

            // Action buttons based on type
            bool isInteractOnly = IsInteractOnlyType(propertyName);
            
            if (isInteractOnly)
            {
                if (DrawConfirmButton("Interact", "Confirm?", $"interact_{propertyName}", 60f, !isOperationInProgress))
                {
                    coroutineRunner.StartCoroutine(objectManager.InteractAllWithAutoUpdate(
                        objects, propertyName, p => isOperationInProgress = p));
                }
            }
            else
            {
                if (DrawConfirmButton("TP All", "Confirm?", $"tpall_{propertyName}", 50f, !isOperationInProgress))
                {
                    coroutineRunner.StartCoroutine(objectManager.TeleportAllWithAutoUpdate(
                        objects, propertyName, p => isOperationInProgress = p));
                }

                if (propertyName == FieldObjectConstants.FieldRewardObjectController)
                {
                    if (DrawConfirmButton("Interact", "Confirm?", $"interact_{propertyName}", 55f, !isOperationInProgress))
                    {
                        coroutineRunner.StartCoroutine(objectManager.InteractAllWithAutoUpdate(
                            objects, propertyName, p => isOperationInProgress = p));
                    }
                }
            }
            
            GUILayout.EndHorizontal();

            // Expanded items list
            if (expandedSections[key] && !isOperationInProgress)
            {
                DrawExpandedItems(objects, propertyName, isInteractOnly);
            }

            GUILayout.EndVertical();
            GUILayout.Space(2);
        }
        private bool IsInteractOnlyType(string propertyName)
        {
            return propertyName == FieldObjectConstants.WayPointController ||
                   propertyName == FieldObjectConstants.FieldResearchObjectController ||
                   propertyName == FieldObjectConstants.FieldPointPositionController ||
                   propertyName == FieldObjectConstants.FieldBoardObjectController ||
                   propertyName == FieldObjectConstants.FieldTriggerController;
        }
        private void DrawExpandedItems(List<object> objects, string propertyName, bool isInteractOnly)
        {
            var filtered = objectManager.GetFilteredObjects(objects, searchText, 100);
            
            foreach (var obj in filtered)
            {
                var comp = obj as Component;
                var go = comp?.gameObject;
                if (go == null) continue;

                GUILayout.BeginHorizontal();
                GUILayout.Space(16);
                
                // Truncate long names
                var name = go.name;
                if (name.Length > 25) name = name.Substring(0, 22) + "...";
                
                GUILayout.Label(name, labelStyle, GUILayout.ExpandWidth(true));

                if (GUILayout.Button("Tele", smallButtonStyle, GUILayout.Width(40)))
                {
                    teleportInteractManager.TeleportToPlayer(go);
                }

                if (GUILayout.Button("Interact", smallButtonStyle, GUILayout.Width(55)))
                {
                    teleportInteractManager.InteractWithObject(obj);
                }
                
                GUILayout.EndHorizontal();
            }

            int total = objectManager.GetValidObjectCount(objects);
            if (total > 100)
            {
                GUILayout.Label($"  ... +{total - 100} more", labelStyle);
            }
        }

        // ==================== UTILITIES ====================
        private bool TryParseValidSpeedInput(string input, out float speed)
        {
            if (!float.TryParse(input, out speed))
            {
                return false;
            }

            return speed >= MIN_VALID_SPEED && speed <= MAX_VALID_SPEED;
        }

        private bool TryParseValidCritRate(string input, out float rate)
        {
            if (!float.TryParse(input, out rate))
            {
                return false;
            }

            return rate >= ModConfiguration.MinCritRate && rate <= ModConfiguration.MaxCritRate;
        }

        private void UpdateConfirmState()
        {
            if (string.IsNullOrEmpty(pendingConfirmActionKey))
            {
                return;
            }

            if (Time.unscaledTime > pendingConfirmExpireTime)
            {
                pendingConfirmActionKey = "";
                pendingConfirmExpireTime = 0f;
            }
        }

        private bool DrawConfirmButton(string label, string confirmLabel, string actionKey, float width, bool isEnabled)
        {
            bool isConfirming = pendingConfirmActionKey == actionKey && Time.unscaledTime <= pendingConfirmExpireTime;
            string displayLabel = isConfirming ? confirmLabel : label;
            GUIStyle style = isConfirming ? confirmButtonStyle : smallButtonStyle;

            bool previousEnabled = GUI.enabled;
            GUI.enabled = previousEnabled && isEnabled;
            bool clicked = GUILayout.Button(displayLabel, style, GUILayout.Width(width));
            GUI.enabled = previousEnabled;

            if (!isEnabled)
            {
                return false;
            }

            if (!clicked)
            {
                return false;
            }

            if (isConfirming)
            {
                pendingConfirmActionKey = "";
                pendingConfirmExpireTime = 0f;
                return true;
            }

            pendingConfirmActionKey = actionKey;
            pendingConfirmExpireTime = Time.unscaledTime + CONFIRM_TIMEOUT_SECONDS;
            return false;
        }

        private void DrawSeparator()
        {
            GUILayout.BeginHorizontal();
            GUILayout.Space(8);
            GUILayout.Box("", separatorStyle, GUILayout.ExpandWidth(true), GUILayout.Height(1));
            GUILayout.Space(8);
            GUILayout.EndHorizontal();
        }
    }
}
