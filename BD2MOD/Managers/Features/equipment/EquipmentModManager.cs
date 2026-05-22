using HarmonyLib;
using UnityEngine;
using System;
using System.Reflection;
using BD2MOD.Constants;

namespace BD2MOD.Managers.Features.Equipment
{
    /// <summary>
    /// Quản lý equipment mod feature
    /// </summary>
    public class EquipmentModManager
    {
        private static bool isUnlimitedEquipment = false;
        public static bool IsUnlimitedEquipment { get => isUnlimitedEquipment; set => isUnlimitedEquipment = value; }

        public void ToggleUnlimitedEquipment()
        {
            isUnlimitedEquipment = !isUnlimitedEquipment;
        }

        // TODO: Fix later - method name changed after game update
        // [HarmonyPatch(typeof(EquipmentAutoSettingPopupUI), EquipmentConstant.AutoSettingMethod)]
        // public static class EquipmentAutoSettingPopupUI_Patch
        // {
        //     static bool Prefix(EquipmentAutoSettingPopupUI __instance, ref int ...)
        //     {
        //         if (IsUnlimitedEquipment)
        //         {
        //             var slider = AccessTools.Field(typeof(EquipmentAutoSettingPopupUI), "_sliderAutoCount").GetValue(__instance) as SliderSelectCount;
        //             if (slider != null)
        //             {
        //                 slider.SetMinMax(1, 9999);
        //
        //                 if (ὣὫὧὮὬὦὯὠὪὢὭ)
        //                 {
        //                     slider.ResetCount();
        //                 }
        //             }
        //             return false;
        //         }
        //         return true;
        //     }
        // }
    }
}
