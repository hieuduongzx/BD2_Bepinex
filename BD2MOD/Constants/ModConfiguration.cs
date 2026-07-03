using UnityEngine;

namespace BD2MOD.Constants
{
    /// <summary>
    /// Centralized configuration cho behavior/logic của mod.
    /// (Các style/màu/sizing UI nằm trong BD2MOD.UI.Theme.UITheme)
    /// </summary>
    public static class ModConfiguration
    {
        #region Mod Info

        public const string ModName = "BD2 Mod";
        public const string ModVersion = "2.0.0";
        public const string HarmonyId = "com.hieu.bd2mod.harmony";

        #endregion

        #region Time Scale Settings

        /// <summary>Mảng speed slot (sửa được runtime, có persist qua ConfigManager).</summary>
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

        #region Resolution Settings

        /// <summary>Danh sách độ phân giải hiển thị trong UI.</summary>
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

        /// <summary>Khoảng cách (frames) giữa 2 lần check resolution thay đổi.</summary>
        public const int ResolutionCheckIntervalFrames = 60;

        #endregion
    }
}
