using UnityEngine;

namespace BD2MOD.UI.Theme
{
    /// <summary>
    /// Palette + sizing tokens duy nhất của UI.
    /// Đổi giá trị ở đây sẽ áp dụng cho toàn bộ giao diện.
    /// </summary>
    public static class UITheme
    {
        #region Window

        public const float WindowWidth = 580f;
        public const float WindowMinHeight = 320f;
        public const float WindowMaxHeight = 720f;
        public const int WindowId = 19750;
        public const float HeaderHeight = 32f;
        public const float StatusBarHeight = 22f;

        // Sidebar (left vertical tab strip)
        public const float SidebarWidth = 112f;
        public const float SidebarTabHeight = 42f;
        public const float SidebarAccentWidth = 3f;

        #endregion

        #region Spacing

        public const float SpacingXs = 2f;
        public const float SpacingSm = 4f;
        public const float SpacingMd = 8f;
        public const float SpacingLg = 12f;

        #endregion

        #region Sizes

        public const float ButtonHeight = 26f;
        public const float SmallButtonHeight = 22f;
        public const float InputHeight = 24f;
        public const float SeparatorHeight = 1f;

        #endregion

        #region Color Palette - "Midnight Blue"

        // Backgrounds
        public static readonly Color WindowBg = new Color(0.10f, 0.11f, 0.14f, 0.97f);
        public static readonly Color HeaderBg = new Color(0.13f, 0.15f, 0.20f, 0.98f);
        public static readonly Color PanelBg = new Color(0.14f, 0.15f, 0.19f, 0.95f);
        public static readonly Color PanelInnerBg = new Color(0.15f, 0.16f, 0.20f, 0.95f);
        public static readonly Color ItemBg = new Color(0.20f, 0.21f, 0.26f, 0.85f);
        public static readonly Color StatusBarBg = new Color(0.08f, 0.09f, 0.12f, 0.95f);

        // Sidebar
        public static readonly Color SidebarBg = new Color(0.08f, 0.09f, 0.12f, 0.98f);
        public static readonly Color SidebarTabBg = new Color(0.00f, 0.00f, 0.00f, 0.00f);
        public static readonly Color SidebarTabHover = new Color(0.20f, 0.22f, 0.28f, 0.85f);
        public static readonly Color SidebarTabActiveBg = new Color(0.16f, 0.20f, 0.28f, 0.98f);
        public static readonly Color SidebarAccent = new Color(0.40f, 0.75f, 1.00f);

        // Accent / Brand
        public static readonly Color Accent = new Color(0.40f, 0.75f, 1.00f);
        public static readonly Color AccentMuted = new Color(0.30f, 0.55f, 0.78f);
        public static readonly Color AccentSubtle = new Color(0.22f, 0.40f, 0.58f);

        // Buttons
        public static readonly Color ButtonNormal = new Color(0.24f, 0.25f, 0.30f);
        public static readonly Color ButtonHover = new Color(0.34f, 0.36f, 0.44f);
        public static readonly Color ButtonActive = new Color(0.30f, 0.55f, 0.78f);
        public static readonly Color ButtonDanger = new Color(0.85f, 0.40f, 0.30f);
        public static readonly Color ButtonWarning = new Color(0.95f, 0.65f, 0.25f);
        public static readonly Color ButtonSuccess = new Color(0.35f, 0.75f, 0.45f);

        // Tabs (legacy top bar - kept for compatibility but unused)
        public static readonly Color TabActive = new Color(0.30f, 0.55f, 0.80f);
        public static readonly Color TabInactive = new Color(0.16f, 0.17f, 0.22f);

        // Text
        public static readonly Color TextPrimary = new Color(0.95f, 0.96f, 0.98f);
        public static readonly Color TextSecondary = new Color(0.78f, 0.80f, 0.85f);
        public static readonly Color TextMuted = new Color(0.55f, 0.58f, 0.65f);
        public static readonly Color TextError = new Color(1.00f, 0.45f, 0.45f);
        public static readonly Color TextSuccess = new Color(0.55f, 0.95f, 0.65f);

        // Separators / borders
        public static readonly Color Separator = new Color(0.35f, 0.40f, 0.50f, 0.45f);
        public static readonly Color BorderSubtle = new Color(0.30f, 0.32f, 0.40f, 0.50f);

        #endregion

        #region Object Category Colors

        public static readonly Color CategoryBase = new Color(0.45f, 0.80f, 1.00f);
        public static readonly Color CategoryReward = new Color(1.00f, 0.85f, 0.35f);
        public static readonly Color CategoryResearch = new Color(0.80f, 0.55f, 1.00f);
        public static readonly Color CategoryMonster = new Color(1.00f, 0.45f, 0.45f);
        public static readonly Color CategoryNpc = new Color(0.40f, 1.00f, 0.80f);
        public static readonly Color CategoryWayPoint = new Color(1.00f, 0.65f, 0.35f);
        public static readonly Color CategoryAction = new Color(0.55f, 1.00f, 0.55f);

        #endregion
    }
}
