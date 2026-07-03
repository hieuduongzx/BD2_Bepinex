using System.Collections.Generic;
using UnityEngine;

namespace BD2MOD.UI.Theme
{
    /// <summary>
    /// Cache 1x1 textures theo Color để tái sử dụng (tránh leak GC khi tạo lại liên tục).
    /// </summary>
    public static class TextureCache
    {
        private static readonly Dictionary<Color, Texture2D> _cache = new Dictionary<Color, Texture2D>();

        /// <summary>
        /// Lấy hoặc tạo mới Texture2D 1x1 cho color truyền vào.
        /// </summary>
        public static Texture2D Get(Color color)
        {
            if (_cache.TryGetValue(color, out var tex) && tex != null)
            {
                return tex;
            }

            tex = new Texture2D(1, 1, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave,
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            tex.SetPixel(0, 0, color);
            tex.Apply();

            _cache[color] = tex;
            return tex;
        }

        /// <summary>
        /// Hủy toàn bộ texture đã cache (gọi khi UI tear-down).
        /// </summary>
        public static void Clear()
        {
            foreach (var tex in _cache.Values)
            {
                if (tex != null)
                {
                    Object.Destroy(tex);
                }
            }
            _cache.Clear();
        }
    }
}
