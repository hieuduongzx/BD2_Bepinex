using UnityEngine;

namespace BD2MOD.Constants
{
    /// <summary>
    /// Centralized configuration cho toàn bộ mod
    /// Tập trung các constants và settings tại một nơi để dễ quản lý và tuning
    /// </summary>
    public static class ModConfiguration
    {
        #region Mod Info
        public const string ModName = "BD2 Mod";
        public const string ModVersion = "2.0.0";
        public const string HarmonyId = "com.hieu.bd2mod.harmony";
        #endregion

        #region Time Scale Settings
        public static float[] TimeScaleOptions = { 1.0f, 2.0f, 3.0f, 4.0f, 5.0f };
        public const float DefaultTimeScale = 1.0f;
        #endregion

        #region Object Manager Settings
        public const float UpdateCooldown = 0.5f;
        public const int MaxDisplayObjects = 300;
        public const int MaxExpandedItems = 100;
        #endregion

        #region Teleport & Interact Settings
        public const int TeleportBatchSize = 5;
        public const int InteractBatchSize = 3;
        public const float TeleportOffsetY = 0f;
        #endregion

        #region UI Settings
        public const float WindowWidth = 420f;
        public const float WindowMinHeight = 280f;
        public const float WindowMaxHeight = 700f;
        public const int WindowId = 19750;
        public const int HeaderHeight = 35;
        public const int TabHeight = 28;
        public const int ButtonHeight = 26;
        public const int SmallButtonHeight = 24;

        // UI Colors
        public static readonly Color AccentColor = new Color(0.4f, 0.75f, 1f);
        public static readonly Color HeaderBgColor = new Color(0.15f, 0.15f, 0.2f, 0.95f);
        public static readonly Color PanelBgColor = new Color(0.12f, 0.12f, 0.15f, 0.95f);
        public static readonly Color ButtonColor = new Color(0.25f, 0.25f, 0.3f);
        public static readonly Color ButtonHoverColor = new Color(0.35f, 0.35f, 0.45f);
        public static readonly Color ActiveButtonColor = new Color(0.3f, 0.5f, 0.7f);
        public static readonly Color TabActiveColor = new Color(0.3f, 0.55f, 0.8f);
        public static readonly Color TabInactiveColor = new Color(0.18f, 0.18f, 0.22f);
        public static readonly Color SeparatorColor = new Color(0.4f, 0.4f, 0.5f, 0.5f);
        public static readonly Color ItemColor = new Color(0.2f, 0.2f, 0.25f, 0.8f);
        public static readonly Color PanelInnerColor = new Color(0.18f, 0.18f, 0.22f, 0.9f);
        public static readonly Color TextColor = new Color(0.85f, 0.85f, 0.85f);

        // Object Category Colors
        public static readonly Color BaseObjectColor = new Color(0.4f, 0.8f, 1f);
        public static readonly Color RewardObjectColor = new Color(1f, 0.85f, 0.3f);
        public static readonly Color ResearchObjectColor = new Color(0.8f, 0.5f, 1f);
        public static readonly Color MonsterObjectColor = new Color(1f, 0.4f, 0.4f);
        public static readonly Color NPCObjectColor = new Color(0.3f, 1f, 0.8f);
        public static readonly Color WayPointObjectColor = new Color(1f, 0.6f, 0.3f);
        public static readonly Color ActionObjectColor = new Color(0.5f, 1f, 0.5f);
        #endregion

        #region Resolution Settings
        public static readonly Vector2[] ResolutionOptions = {
            new Vector2(1280, 720),
            new Vector2(1366, 768),
            new Vector2(1600, 900),
            new Vector2(1920, 1080),
            new Vector2(2560, 1440),
            new Vector2(3840, 2160),
            new Vector2(720, 1280),
            new Vector2(768, 1366),
            new Vector2(900, 1600),
            new Vector2(1080, 1920),
            new Vector2(1440, 2560),
            new Vector2(2160, 3840)
        };
        #endregion

        #region Fishing Settings
        public const float DefaultCritRate = 1.0f;
        public const float MinCritRate = 0.0f;
        public const float MaxCritRate = 1.0f;
        #endregion

        #region Performance Settings
        public const int ResolutionCheckIntervalFrames = 60;
        #endregion
    }
}
