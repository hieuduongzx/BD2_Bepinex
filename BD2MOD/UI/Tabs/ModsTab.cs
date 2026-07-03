using UnityEngine;
using BD2MOD.Constants;
using BD2MOD.Managers.Features.Equipment;
using BD2MOD.Managers.Features.Fishing;
using BD2MOD.UI.Components;
using BD2MOD.UI.Theme;

namespace BD2MOD.UI.Tabs
{
    /// <summary>
    /// Tab Mods: Fishing + Equipment.
    /// </summary>
    public class ModsTab : IUITab
    {
        public string Title => "Mods";
        public string Icon => null;

        private readonly FishingManager _fishing;
        private readonly EquipmentModManager _equipment;
        private string _critRateText = "1.0";

        public ModsTab(FishingManager fishing, EquipmentModManager equipment)
        {
            _fishing = fishing;
            _equipment = equipment;
            _critRateText = _fishing.CritRate.ToString("F2");
        }

        public void Tick() { }

        public void Draw(UIStyles s)
        {
            DrawFishing(s);
            GUILayout.Space(UITheme.SpacingSm);
            Section.DrawSeparator(s);
            GUILayout.Space(UITheme.SpacingSm);
            DrawEquipment(s);
        }

        private void DrawFishing(UIStyles s)
        {
            Section.Begin(s, "Fishing");

            GUILayout.BeginHorizontal();
            if (ToggleButton.Draw(s, "Always Crit", _fishing.AlwaysCrit, 110f, UITheme.InputHeight))
            {
                _fishing.ToggleCrit();
            }

            if (_fishing.AlwaysCrit)
            {
                GUILayout.Space(UITheme.SpacingMd);
                GUILayout.Label("Rate:", s.Label, GUILayout.Width(38));

                bool isValid = TryParseCritRate(_critRateText, out float rate);
                var fieldStyle = isValid ? s.TextField : s.TextFieldInvalid;
                _critRateText = GUILayout.TextField(_critRateText, fieldStyle,
                    GUILayout.Width(50), GUILayout.Height(UITheme.InputHeight));

                bool prev = GUI.enabled;
                GUI.enabled = prev && isValid;
                if (GUILayout.Button("Set", s.SmallButton, GUILayout.Width(40)))
                {
                    _fishing.CritRate = rate;
                    _critRateText = rate.ToString("F2");
                }
                GUI.enabled = prev;

                GUILayout.Label($"({_fishing.CritRate * 100:F0}%)", s.LabelMuted, GUILayout.Width(50));
            }
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();

            // Status row
            GUILayout.Space(UITheme.SpacingXs);
            GUILayout.BeginHorizontal();
            string status = _fishing.AlwaysCrit ? "ON" : "OFF";
            var statusStyle = new GUIStyle(s.Label);
            statusStyle.normal.textColor = _fishing.AlwaysCrit ? UITheme.TextSuccess : UITheme.TextMuted;
            GUILayout.Label($"Status: {status}", statusStyle);
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();

            Section.End();
        }

        private void DrawEquipment(UIStyles s)
        {
            Section.Begin(s, "Equipment");

            GUILayout.BeginHorizontal();
            if (ToggleButton.Draw(s, "Unlimited Upgrade", EquipmentModManager.IsUnlimitedEquipment, 170f, UITheme.InputHeight))
            {
                _equipment.ToggleUnlimitedEquipment();
            }
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();

            GUILayout.Space(UITheme.SpacingXs);
            var hintStyle = new GUIStyle(s.LabelMuted) { fontSize = 10 };
            GUILayout.Label("Note: feature pending re-patch after game update.", hintStyle);

            Section.End();
        }

        private static bool TryParseCritRate(string input, out float rate)
        {
            if (!float.TryParse(input, out rate)) return false;
            return rate >= ModConfiguration.MinCritRate && rate <= ModConfiguration.MaxCritRate;
        }
    }
}
