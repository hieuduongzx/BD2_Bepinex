using UnityEngine;
using System.Collections.Generic;

namespace BD2MOD
{
    /// <summary>
    /// Extension methods cho validation objects
    /// Tránh code duplication cho các null checks và validation logic
    /// </summary>
    public static class ComponentExtensions
    {
        /// <summary>
        /// Kiểm tra xem object có hợp lệ không (không null, active)
        /// </summary>
        public static bool IsValidObject(this object obj)
        {
            if (obj == null) return false;

            var comp = obj as Component;
            if (comp == null) return false;

            try
            {
                return comp.gameObject != null && comp.gameObject.activeInHierarchy;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Kiểm tra xem Component có inactive hoặc destroyed không
        /// </summary>
        public static bool IsInactiveOrDestroyed(this Component comp)
        {
            if (comp == null) return true;
            try
            {
                return comp.gameObject == null || !comp.gameObject.activeInHierarchy;
            }
            catch
            {
                return true;
            }
        }

        /// <summary>
        /// Lấy GameObject từ object một cách an toàn
        /// </summary>
        public static GameObject GetGameObjectSafely(this object obj)
        {
            if (obj == null) return null;
            var comp = obj as Component;
            try
            {
                return comp?.gameObject;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Lấy tên object một cách an toàn
        /// </summary>
        public static string GetNameSafely(this object obj)
        {
            var go = obj.GetGameObjectSafely();
            return go?.name ?? "Unknown";
        }

        /// <summary>
        /// Kiểm tra xem object có match search text không (case-insensitive, no allocation)
        /// </summary>
        public static bool MatchesSearch(this object obj, string searchText)
        {
            if (string.IsNullOrEmpty(searchText)) return true;
            if (obj == null) return false;

            var go = obj.GetGameObjectSafely();
            if (go == null) return false;

            // IndexOf với OrdinalIgnoreCase: không allocate string mới
            return obj.GetType().Name.IndexOf(searchText, System.StringComparison.OrdinalIgnoreCase) >= 0
                || go.name.IndexOf(searchText, System.StringComparison.OrdinalIgnoreCase) >= 0;
        }

        /// <summary>
        /// Xóa các object không hợp lệ khỏi list
        /// </summary>
        public static void RemoveInvalidObjects(this List<object> list)
        {
            if (list == null) return;
            list.RemoveAll(obj => !obj.IsValidObject());
        }

        /// <summary>
        /// Lấy danh sách objects đã được filter và giới hạn số lượng
        /// </summary>
        public static List<object> GetFilteredAndLimited(
            this List<object> source,
            string searchText,
            int maxCount)
        {
            var result = new List<object>();
            if (source == null) return result;

            foreach (var obj in source)
            {
                if (result.Count >= maxCount) break;
                if (obj.IsValidObject() && obj.MatchesSearch(searchText))
                {
                    result.Add(obj);
                }
            }
            return result;
        }
    }
}
