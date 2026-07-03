using BepInEx;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;
using BD2MOD.Managers;
using BD2MOD.Managers.Features;
using BD2MOD.Managers.Features.Equipment;
using BD2MOD.Managers.Features.Fishing;
using BD2MOD.UI;
using BD2MOD.Patching;
using BD2MOD.Constants;

namespace BD2MOD.Core
{
    /// <summary>
    /// Main entry point cho BD2 Mod
    /// Quản lý lifecycle của toàn bộ mod
    /// </summary>
    [BepInPlugin("com.hieu.bd2mod", "BD2 Mod", "2.0.0")]
    public class BD2ModPlugin : BaseUnityPlugin
    {
        // Core Managers
        private TimeScaleManager _timeScaleManager;
        private ResolutionManager _resolutionManager;
        private ObjectManager _objectManager;
        private TeleportInteractManager _teleportInteractManager;
        private UIManager _uiManager;

        // Feature Managers
        private FishingManager _fishingManager;
        private EquipmentModManager _equipmentModManager;

        void Awake()
        {
            Logger.LogInfo("=== BD2 Mod v2.0 Starting ===");

            // Initialize Harmony patches
            HarmonyManager.Initialize();

            // Load configurations from JSON
            ConfigManager.LoadConfig();

            // Đảm bảo plugin không bị destroy khi chuyển scene
            DontDestroyOnLoad(this.gameObject);

            // Khởi tạo core managers
            InitializeCoreManagers();

            // Khởi tạo feature managers
            InitializeFeatureManagers();

            // Khởi tạo UI
            InitializeUI();

            // Đăng ký scene events
            RegisterSceneEvents();

            Logger.LogInfo("=== BD2 Mod Initialized Successfully ===");
        }

        private void InitializeCoreManagers()
        {
            _timeScaleManager = new TimeScaleManager();
            _resolutionManager = new ResolutionManager();
            _teleportInteractManager = new TeleportInteractManager(this);
            _objectManager = new ObjectManager(this, _teleportInteractManager);

            _resolutionManager.Initialize();

            Logger.LogInfo("Core managers initialized");
        }

        private void InitializeFeatureManagers()
        {
            _fishingManager = new FishingManager();
            _equipmentModManager = new EquipmentModManager();

            Logger.LogInfo("Feature managers initialized");
        }

        private void InitializeUI()
        {
            _uiManager = new UIManager(
                this,
                _objectManager,
                _teleportInteractManager,
                _timeScaleManager,
                _resolutionManager,
                _fishingManager,
                _equipmentModManager
            );

            Logger.LogInfo("UI initialized");
        }

        private void RegisterSceneEvents()
        {
            SceneManager.sceneUnloaded += OnSceneUnloaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnSceneUnloaded(Scene scene)
        {
            Debug.Log($"[BD2Mod] Scene '{scene.name}' unloading - cleaning up");
            _objectManager.ClearAllLists();
            _uiManager.IsOperationInProgress = false;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Debug.Log($"[BD2Mod] Scene '{scene.name}' loaded");
            _uiManager.CurrentSceneName = scene.name;
        }

        void Update()
        {
            HandleHotkeys();
            UpdateManagers();
            DetectSceneChange();
        }

        private void HandleHotkeys()
        {
            // Toggle menu: Insert, Home, hoặc F8 (dự phòng)
            bool toggle = Input.GetKeyDown(KeyCode.Insert)
                          || Input.GetKeyDown(KeyCode.Home)
                          || Input.GetKeyDown(KeyCode.F8);
            if (toggle)
            {
                _uiManager.ShowMenu = !_uiManager.ShowMenu;
            }

            // Time scale hotkeys (1-5)
            _timeScaleManager.HandleTimeScaleInput();
        }

        private void UpdateManagers()
        {
            _timeScaleManager.UpdateTimeScale();

            // Cập nhật resolution mỗi 60 frames
            if (Time.frameCount % ModConfiguration.ResolutionCheckIntervalFrames == 0)
            {
                _resolutionManager.UpdateCurrentResolutionIndex();
            }

            _objectManager.ProcessPendingUpdate();
        }

        private void DetectSceneChange()
        {
            var currentScene = SceneManager.GetActiveScene().name;
            if (_uiManager.CurrentSceneName != currentScene)
            {
                Debug.Log($"[BD2Mod] Scene changed to '{currentScene}'");
                _uiManager.CurrentSceneName = currentScene;
            }
        }

        void OnGUI()
        {
            _uiManager.OnGUI();
        }

        void OnDestroy()
        {
            // Cleanup
            SceneManager.sceneUnloaded -= OnSceneUnloaded;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            _uiManager?.Cleanup();

            Logger.LogInfo("BD2 Mod cleaned up");
        }
    }
}
