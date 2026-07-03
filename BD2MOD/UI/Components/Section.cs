using UnityEngine;
using BD2MOD.UI.Theme;

namespace BD2MOD.UI.Components
{
    /// <summary>
    /// Helper draw section header + panel begin/end.
    /// </summary>
    public static class Section
    {
        /// <summary>
        /// Bắt đầu section panel với title bên trái.
        /// </summary>
        public static void Begin(UIStyles s, string title)
        {
            GUILayout.BeginVertical(s.Panel);
            GUILayout.Label(title, s.SectionHeader);
            GUILayout.Space(UITheme.SpacingXs);
        }

        /// <summary>
        /// Bắt đầu section + cho phép vẽ thêm widget bên phải header (callback).
        /// </summary>
        public static void BeginWithRight(UIStyles s, string title, System.Action drawRight)
        {
            GUILayout.BeginVertical(s.Panel);
            GUILayout.BeginHorizontal();
            GUILayout.Label(title, s.SectionHeader);
            GUILayout.FlexibleSpace();
            drawRight?.Invoke();
            GUILayout.EndHorizontal();
            GUILayout.Space(UITheme.SpacingXs);
        }

        public static void End()
        {
            GUILayout.EndVertical();
        }

        /// <summary>
        /// Vẽ separator ngang.
        /// </summary>
        public static void DrawSeparator(UIStyles s)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Space(UITheme.SpacingMd);
            GUILayout.Box(GUIContent.none, s.Separator,
                GUILayout.ExpandWidth(true),
                GUILayout.Height(UITheme.SeparatorHeight));
            GUILayout.Space(UITheme.SpacingMd);
            GUILayout.EndHorizontal();
        }
    }
}
