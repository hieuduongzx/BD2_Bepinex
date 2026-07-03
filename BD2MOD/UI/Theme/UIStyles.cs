using UnityEngine;

namespace BD2MOD.UI.Theme
{
    /// <summary>
    /// Cache GUIStyle dựng từ UITheme. Khởi tạo lazy 1 lần per session.
    /// </summary>
    public class UIStyles
    {
        private bool _ready;

        public GUIStyle Window { get; private set; }
        public GUIStyle Header { get; private set; }
        public GUIStyle HeaderHint { get; private set; }
        public GUIStyle SectionHeader { get; private set; }
        public GUIStyle Label { get; private set; }
        public GUIStyle LabelMuted { get; private set; }
        public GUIStyle Button { get; private set; }
        public GUIStyle ButtonActive { get; private set; }
        public GUIStyle SmallButton { get; private set; }
        public GUIStyle DangerButton { get; private set; }
        public GUIStyle WarningButton { get; private set; }
        public GUIStyle TabActive { get; private set; }
        public GUIStyle TabInactive { get; private set; }
        public GUIStyle Panel { get; private set; }
        public GUIStyle Item { get; private set; }
        public GUIStyle TextField { get; private set; }
        public GUIStyle TextFieldInvalid { get; private set; }
        public GUIStyle Separator { get; private set; }
        public GUIStyle StatusBar { get; private set; }
        public GUIStyle CloseButton { get; private set; }
        public GUIStyle IconButton { get; private set; }
        public GUIStyle Sidebar { get; private set; }
        public GUIStyle SidebarTab { get; private set; }
        public GUIStyle SidebarTabActive { get; private set; }
        public GUIStyle SidebarFooter { get; private set; }

        public void EnsureBuilt()
        {
            if (_ready) return;
            Build();
            _ready = true;
        }

        public void Invalidate() => _ready = false;

        private void Build()
        {
            // Window
            Window = new GUIStyle(GUI.skin.box)
            {
                padding = new RectOffset(0, 0, 0, 0),
                border = new RectOffset(0, 0, 0, 0),
                margin = new RectOffset(0, 0, 0, 0)
            };
            Window.normal.background = TextureCache.Get(UITheme.WindowBg);
            Window.onNormal.background = Window.normal.background;

            // Header label
            Header = new GUIStyle(GUI.skin.label)
            {
                fontSize = 14,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft,
                padding = new RectOffset(14, 14, 6, 6)
            };
            Header.normal.textColor = UITheme.Accent;

            HeaderHint = new GUIStyle(GUI.skin.label)
            {
                fontSize = 10,
                alignment = TextAnchor.MiddleRight,
                padding = new RectOffset(14, 50, 6, 6)
            };
            HeaderHint.normal.textColor = UITheme.TextSecondary;

            SectionHeader = new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft,
                padding = new RectOffset(6, 6, 4, 4)
            };
            SectionHeader.normal.textColor = UITheme.TextPrimary;

            // Labels
            Label = new GUIStyle(GUI.skin.label)
            {
                fontSize = 11,
                alignment = TextAnchor.MiddleLeft,
                padding = new RectOffset(4, 4, 2, 2),
                wordWrap = false
            };
            Label.normal.textColor = UITheme.TextPrimary;

            LabelMuted = new GUIStyle(Label);
            LabelMuted.normal.textColor = UITheme.TextMuted;

            // Buttons
            Button = new GUIStyle(GUI.skin.button)
            {
                fontSize = 11,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(8, 8, 4, 4),
                margin = new RectOffset(2, 2, 2, 2),
                border = new RectOffset(2, 2, 2, 2)
            };
            Button.normal.background = TextureCache.Get(UITheme.ButtonNormal);
            Button.normal.textColor = UITheme.TextPrimary;
            Button.hover.background = TextureCache.Get(UITheme.ButtonHover);
            Button.hover.textColor = UITheme.TextPrimary;
            Button.active.background = TextureCache.Get(UITheme.ButtonHover);
            Button.active.textColor = UITheme.TextPrimary;
            Button.focused.background = Button.normal.background;
            Button.focused.textColor = UITheme.TextPrimary;

            ButtonActive = new GUIStyle(Button) { fontStyle = FontStyle.Bold };
            ButtonActive.normal.background = TextureCache.Get(UITheme.ButtonActive);
            ButtonActive.hover.background = TextureCache.Get(UITheme.ButtonActive);
            ButtonActive.active.background = TextureCache.Get(UITheme.ButtonActive);
            ButtonActive.normal.textColor = Color.white;

            SmallButton = new GUIStyle(Button)
            {
                fontSize = 10,
                padding = new RectOffset(4, 4, 2, 2),
                fixedHeight = UITheme.SmallButtonHeight
            };

            DangerButton = new GUIStyle(SmallButton) { fontStyle = FontStyle.Bold };
            DangerButton.normal.background = TextureCache.Get(UITheme.ButtonDanger);
            DangerButton.hover.background = TextureCache.Get(UITheme.ButtonDanger);
            DangerButton.active.background = TextureCache.Get(UITheme.ButtonDanger);
            DangerButton.normal.textColor = Color.white;

            WarningButton = new GUIStyle(SmallButton) { fontStyle = FontStyle.Bold };
            WarningButton.normal.background = TextureCache.Get(UITheme.ButtonWarning);
            WarningButton.hover.background = TextureCache.Get(UITheme.ButtonWarning);
            WarningButton.active.background = TextureCache.Get(UITheme.ButtonWarning);
            WarningButton.normal.textColor = Color.white;

            CloseButton = new GUIStyle(GUI.skin.button)
            {
                fontSize = 12,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(0, 0, 0, 0),
                margin = new RectOffset(0, 4, 0, 0),
                fixedWidth = 24,
                fixedHeight = 24
            };
            CloseButton.normal.background = TextureCache.Get(UITheme.ButtonNormal);
            CloseButton.hover.background = TextureCache.Get(UITheme.ButtonDanger);
            CloseButton.active.background = TextureCache.Get(UITheme.ButtonDanger);
            CloseButton.normal.textColor = UITheme.TextSecondary;
            CloseButton.hover.textColor = Color.white;

            IconButton = new GUIStyle(SmallButton)
            {
                fixedWidth = 24,
                fixedHeight = 24,
                padding = new RectOffset(0, 0, 0, 0)
            };

            // Tabs
            TabActive = new GUIStyle(GUI.skin.button)
            {
                fontSize = 12,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(10, 10, 6, 6),
                margin = new RectOffset(0, 0, 0, 0)
            };
            TabActive.normal.background = TextureCache.Get(UITheme.TabActive);
            TabActive.hover.background = TextureCache.Get(UITheme.TabActive);
            TabActive.active.background = TextureCache.Get(UITheme.TabActive);
            TabActive.normal.textColor = Color.white;

            TabInactive = new GUIStyle(TabActive) { fontStyle = FontStyle.Normal };
            TabInactive.normal.background = TextureCache.Get(UITheme.TabInactive);
            TabInactive.hover.background = TextureCache.Get(UITheme.ButtonHover);
            TabInactive.active.background = TextureCache.Get(UITheme.ButtonHover);
            TabInactive.normal.textColor = UITheme.TextSecondary;

            // Panels
            Panel = new GUIStyle
            {
                padding = new RectOffset(8, 8, 6, 6),
                margin = new RectOffset(4, 4, 2, 2)
            };
            Panel.normal.background = TextureCache.Get(UITheme.PanelInnerBg);

            Item = new GUIStyle
            {
                padding = new RectOffset(6, 6, 3, 3),
                margin = new RectOffset(0, 0, 1, 1)
            };
            Item.normal.background = TextureCache.Get(UITheme.ItemBg);

            // TextField
            TextField = new GUIStyle(GUI.skin.textField)
            {
                fontSize = 11,
                padding = new RectOffset(8, 8, 4, 4),
                alignment = TextAnchor.MiddleLeft
            };
            TextField.normal.textColor = UITheme.TextPrimary;
            TextField.focused.textColor = UITheme.TextPrimary;

            TextFieldInvalid = new GUIStyle(TextField);
            TextFieldInvalid.normal.textColor = UITheme.TextError;
            TextFieldInvalid.focused.textColor = UITheme.TextError;

            // Separator
            Separator = new GUIStyle
            {
                fixedHeight = UITheme.SeparatorHeight,
                margin = new RectOffset(8, 8, 6, 6)
            };
            Separator.normal.background = TextureCache.Get(UITheme.Separator);

            // Status bar
            StatusBar = new GUIStyle(GUI.skin.label)
            {
                fontSize = 10,
                alignment = TextAnchor.MiddleLeft,
                padding = new RectOffset(10, 10, 4, 4)
            };
            StatusBar.normal.textColor = UITheme.TextMuted;
            StatusBar.normal.background = TextureCache.Get(UITheme.StatusBarBg);

            // Sidebar panel
            Sidebar = new GUIStyle
            {
                padding = new RectOffset(0, 0, 0, 0),
                margin = new RectOffset(0, 0, 0, 0)
            };
            Sidebar.normal.background = TextureCache.Get(UITheme.SidebarBg);

            // Sidebar tab buttons (vertical, left-aligned with indent for accent strip)
            SidebarTab = new GUIStyle(GUI.skin.button)
            {
                fontSize = 12,
                fontStyle = FontStyle.Normal,
                alignment = TextAnchor.MiddleLeft,
                padding = new RectOffset(14, 8, 8, 8),
                margin = new RectOffset(0, 0, 0, 2),
                border = new RectOffset(0, 0, 0, 0)
            };
            SidebarTab.normal.background = TextureCache.Get(UITheme.SidebarTabBg);
            SidebarTab.hover.background = TextureCache.Get(UITheme.SidebarTabHover);
            SidebarTab.active.background = TextureCache.Get(UITheme.SidebarTabHover);
            SidebarTab.normal.textColor = UITheme.TextSecondary;
            SidebarTab.hover.textColor = UITheme.TextPrimary;
            SidebarTab.focused.textColor = UITheme.TextPrimary;

            SidebarTabActive = new GUIStyle(SidebarTab)
            {
                fontStyle = FontStyle.Bold
            };
            SidebarTabActive.normal.background = TextureCache.Get(UITheme.SidebarTabActiveBg);
            SidebarTabActive.hover.background = TextureCache.Get(UITheme.SidebarTabActiveBg);
            SidebarTabActive.active.background = TextureCache.Get(UITheme.SidebarTabActiveBg);
            SidebarTabActive.normal.textColor = Color.white;
            SidebarTabActive.hover.textColor = Color.white;

            // Sidebar footer (small muted label)
            SidebarFooter = new GUIStyle(GUI.skin.label)
            {
                fontSize = 9,
                alignment = TextAnchor.LowerLeft,
                padding = new RectOffset(10, 6, 4, 6),
                wordWrap = true
            };
            SidebarFooter.normal.textColor = UITheme.TextMuted;
        }
    }
}
