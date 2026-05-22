using HarmonyLib;
using BD2MOD.Constants;

namespace BD2MOD.Patching
{
    /// <summary>
    /// Singleton quản lý Harmony patches
    /// Tránh tạo nhiều Harmony instance không cần thiết
    /// </summary>
    public static class HarmonyManager
    {
        private static HarmonyLib.Harmony _instance;
        private static bool _initialized = false;

        public static HarmonyLib.Harmony Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new HarmonyLib.Harmony(ModConfiguration.HarmonyId);
                }
                return _instance;
            }
        }

        public static void Initialize()
        {
            if (_initialized) return;

            Instance.PatchAll();
            UnityEngine.Debug.Log($"[HarmonyManager] Harmony patches applied with ID: {ModConfiguration.HarmonyId}");
            _initialized = true;
        }
    }
}
