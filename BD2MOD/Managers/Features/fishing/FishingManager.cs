using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using BD2MOD.Constants;
using BD2MOD.Patching;

namespace BD2MOD.Managers.Features.Fishing
{
    /// <summary>
    /// Quản lý fishing mod feature
    /// </summary>
    public class FishingManager
    {
        public static FishingManager Instance { get; private set; }

        public bool AlwaysCrit { get; set; } = false;
        public float CritRate { get; set; } = ModConfiguration.DefaultCritRate;

        private HarmonyLib.Harmony harmony;
        private bool critPatchApplied = false;

        public FishingManager()
        {
            Instance = this;
            harmony = HarmonyManager.Instance;
        }

        public void ToggleCrit()
        {
            AlwaysCrit = !AlwaysCrit;
            if (AlwaysCrit && !critPatchApplied) ApplyCritPatch();
        }

        private void ApplyCritPatch()
        {
            if (critPatchApplied) return;
            try
            {
                Type fishingManagerType = FindType(FishingConstant.FishingManagerType);
                if (fishingManagerType == null) return;

                var tryHitMethod = fishingManagerType.GetMethod(FishingConstant.TryHitMethod,
                    BindingFlags.Public | BindingFlags.Instance, null,
                    new Type[] { typeof(bool), typeof(bool), typeof(bool) }, null);

                if (tryHitMethod != null)
                {
                    var prefix = typeof(FishingPatches).GetMethod("TryHit_Prefix", BindingFlags.Static | BindingFlags.Public);
                    harmony.Patch(tryHitMethod, new HarmonyMethod(prefix));
                    critPatchApplied = true;
                    Debug.Log("[BD2MOD] TryHit patch applied!");
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[BD2MOD] Crit patch error: {ex.Message}");
            }
        }

        private Type FindType(string typeName)
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                try
                {
                    var type = assembly.GetType(typeName);
                    if (type != null) return type;
                }
                catch { }
            }
            return null;
        }

        public bool IsCritPatchApplied => critPatchApplied;
    }

    public static class FishingPatches
    {
        private static System.Random random = new System.Random();

        public static void TryHit_Prefix(ref bool __0, ref bool __1, ref bool __2)
        {
            if (FishingManager.Instance != null && FishingManager.Instance.AlwaysCrit)
            {
                // Random theo tỷ lệ CritRate
                float roll = (float)random.NextDouble();
                bool shouldCrit = roll < FishingManager.Instance.CritRate;

                __0 = true;  // isHit luôn true
                __1 = shouldCrit; // isCrit theo tỷ lệ
                __2 = false; // isBlocked luôn false
            }
        }
    }
}
