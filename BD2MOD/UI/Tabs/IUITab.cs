using BD2MOD.UI.Theme;

namespace BD2MOD.UI.Tabs
{
    /// <summary>
    /// Interface chung cho mỗi tab trong UI.
    /// </summary>
    public interface IUITab
    {
        /// <summary>Tên hiển thị trên tab bar.</summary>
        string Title { get; }

        /// <summary>Icon (text/emoji) hiển thị bên trái Title. Có thể null.</summary>
        string Icon { get; }

        /// <summary>Vẽ nội dung tab.</summary>
        void Draw(UIStyles styles);

        /// <summary>Cập nhật state mỗi frame (timer, validation, ...).</summary>
        void Tick();
    }
}
