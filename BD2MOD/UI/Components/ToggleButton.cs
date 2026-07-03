using UnityEngine;
using BD2MOD.UI.Theme;

namespace BD2MOD.UI.Components
{
    /// <summary>
    /// Toggle button hiển thị active/inactive theo state.
    /// </summary>
    public static class ToggleButton
    {
        /// <summary>
        /// Vẽ button toggle. Trả true nếu user click (caller tự đổi state).
        /// </summary>
        public static bool Draw(UIStyles styles, string label, bool isActive, float width, float height = 0f)
        {
            var style = isActive ? styles.ButtonActive : styles.Button;
            var options = new System.Collections.Generic.List<GUILayoutOption> { GUILayout.Width(width) };
            if (height > 0) options.Add(GUILayout.Height(height));
            return GUILayout.Button(label, style, options.ToArray());
        }
    }
}
