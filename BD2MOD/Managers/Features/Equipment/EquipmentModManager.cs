using HarmonyLib;
using UnityEngine;
using System.Reflection;
using BD2MOD.Constants;

namespace BD2MOD.Managers.Features.Equipment
{
    /// <summary>
    /// Quản lý equipment mod feature.
    /// Patch method thật: EquipmentAutoSettingPopupUI.ὯὠὫὪὧὠὪὥὡὪὫ(int max, bool reset = true)
    /// Body gốc: _sliderAutoCount.SetMinMax(1f, max); if (reset) _sliderAutoCount.ResetCount();
    /// </summary>
    public class EquipmentModManager
    {
        private static bool isUnlimitedEquipment = false;
        public static bool IsUnlimitedEquipment { get => isUnlimitedEquipment; set => isUnlimitedEquipment = value; }

        public void ToggleUnlimitedEquipment()
        {
            isUnlimitedEquipment = !isUnlimitedEquipment;
            Debug.Log($"[BD2Mod] Unlimited Equipment -> {isUnlimitedEquipment}");
        }

        [HarmonyPatch(typeof(EquipmentAutoSettingPopupUI), EquipmentConstant.AutoSettingMethod)]
        public static class EquipmentAutoSettingPopupUI_Patch
        {
            private static FieldInfo _sliderField;

            // Method thật: void Ὧ...(int max, bool reset = true). Tên param là ký tự Greek
            // không hợp lệ trong C# nên dùng __0/__1 theo vị trí tham số.
            static bool Prefix(EquipmentAutoSettingPopupUI __instance, int __0, bool __1)
            {
                if (!IsUnlimitedEquipment) return true;

                if (_sliderField == null)
                {
                    _sliderField = AccessTools.Field(typeof(EquipmentAutoSettingPopupUI), "_sliderAutoCount");
                }

                var slider = _sliderField?.GetValue(__instance) as SliderSelectCount;
                if (slider != null)
                {
                    // Mở giới hạn nâng cấp về 1..9999, reset count theo flag gốc.
                    slider.SetMinMax(1f, 10000);
                    if (__1)
                    {
                        slider.ResetCount();
                    }
                }

                return false;
            }
        }
    }
}