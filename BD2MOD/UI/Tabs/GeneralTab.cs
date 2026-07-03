using System.Collections.Generic;
using UnityEngine;
using BD2MOD.Constants;
using BD2MOD.Managers;
using BD2MOD.UI.Components;
using BD2MOD.UI.Theme;

namespace BD2MOD.UI.Tabs
{
    /// <summary>
    /// Tab General: Game Speed + Resolution.
    /// </summary>
    public class GeneralTab : IUITab
    {
        public string Title => "General";
        public string Icon => null;

        private const int MaxSpeedSlots = 10;
        private const int MinSpeedSlots = 1;
        private const float MinValidSpeed = 0.1f;
        private const float MaxValidSpeed = 20f;

        private readonly TimeScaleManager _timeScale;
        private readonly ResolutionManager _resolution;
        private readonly List<string> _speedInputs = new List<string>();

        public GeneralTab(TimeScaleManager timeScale, ResolutionManager resolution)
        {
            _timeScale = timeScale;
            _resolution = resolution;
            RefreshInputs();
        }

        public void Tick() { }

        public void Draw(UIStyles s)
        {
            DrawSpeedControl(s);
            GUILayout.Space(UITheme.SpacingMd);
            Section.DrawSeparator(s);
            GUILayout.Space(UITheme.SpacingSm);
            DrawResolutionControl(s);
        }

        #region Speed control

        private void DrawSpeedControl(UIStyles s)
        {
            int slotCount = ModConfiguration.TimeScaleOptions.Length;
            string title = $"Game Speed  ({slotCount}/{MaxSpeedSlots})";

            Section.BeginWithRight(s, title, () =>
            {
                bool canAdd = slotCount < MaxSpeedSlots;
                bool prev = GUI.enabled;
                GUI.enabled = prev && canAdd;
                if (GUILayout.Button("+ Add", s.SmallButton, GUILayout.Width(56)))
                {
                    AddSpeedSlot();
                }
                GUI.enabled = prev;
            });

            // Sync inputs nếu config thay đổi từ ngoài
            if (_speedInputs.Count != ModConfiguration.TimeScaleOptions.Length)
            {
                RefreshInputs();
            }

            for (int i = 0; i < ModConfiguration.TimeScaleOptions.Length; i++)
            {
                DrawSpeedRow(s, i);
            }

            Section.End();
        }

        private void DrawSpeedRow(UIStyles s, int index)
        {
            float scale = _timeScale.TimeScaleOptions[index];
            bool isActive = Mathf.Approximately(_timeScale.CurrentTimeScale, scale);
            bool isValid = TryParseSpeed(_speedInputs[index], out float parsed);

            GUILayout.BeginHorizontal();

            // Slot index label (hotkey 1-5)
            string slotLabel = index < 5 ? $"[{index + 1}]" : $"  {index + 1}";
            GUILayout.Label(slotLabel, s.LabelMuted, GUILayout.Width(28));

            // Apply button
            bool prev = GUI.enabled;
            GUI.enabled = prev && isValid;
            var applyStyle = isActive ? s.ButtonActive : s.Button;
            string applyLabel = isActive ? "Active" : "Apply";
            if (GUILayout.Button(applyLabel, applyStyle, GUILayout.Width(60), GUILayout.Height(UITheme.InputHeight)))
            {
                ModConfiguration.TimeScaleOptions[index] = parsed;
                ConfigManager.SaveCurrentConfig();
                _timeScale.SetTimeScale(index);
                _speedInputs[index] = parsed.ToString("0.##");
            }
            GUI.enabled = prev;

            // Input
            var fieldStyle = isValid ? s.TextField : s.TextFieldInvalid;
            _speedInputs[index] = GUILayout.TextField(_speedInputs[index], fieldStyle,
                GUILayout.Width(60), GUILayout.Height(UITheme.InputHeight));

            GUILayout.Label("x", s.LabelMuted, GUILayout.Width(14));

            GUILayout.FlexibleSpace();

            // Remove button (chỉ hiện khi > Min)
            if (ModConfiguration.TimeScaleOptions.Length > MinSpeedSlots)
            {
                if (GUILayout.Button("X", s.DangerButton, GUILayout.Width(24), GUILayout.Height(UITheme.InputHeight)))
                {
                    RemoveSpeedSlot(index);
                    GUILayout.EndHorizontal();
                    return;
                }
            }

            GUILayout.EndHorizontal();
        }

        private void RefreshInputs()
        {
            _speedInputs.Clear();
            foreach (var v in ModConfiguration.TimeScaleOptions)
            {
                _speedInputs.Add(v.ToString("0.##"));
            }
        }

        private void AddSpeedSlot()
        {
            if (ModConfiguration.TimeScaleOptions.Length >= MaxSpeedSlots) return;

            var list = new List<float>(ModConfiguration.TimeScaleOptions);
            float newValue = list[list.Count - 1] + 1.0f;
            if (newValue > MaxValidSpeed) newValue = MaxValidSpeed;
            list.Add(newValue);
            ModConfiguration.TimeScaleOptions = list.ToArray();
            _speedInputs.Add(newValue.ToString("0.##"));
            ConfigManager.SaveCurrentConfig();
        }

        private void RemoveSpeedSlot(int index)
        {
            if (ModConfiguration.TimeScaleOptions.Length <= MinSpeedSlots) return;

            var list = new List<float>(ModConfiguration.TimeScaleOptions);
            list.RemoveAt(index);
            ModConfiguration.TimeScaleOptions = list.ToArray();
            _speedInputs.RemoveAt(index);
            ConfigManager.SaveCurrentConfig();
        }

        private static bool TryParseSpeed(string input, out float speed)
        {
            if (!float.TryParse(input, out speed)) return false;
            return speed >= MinValidSpeed && speed <= MaxValidSpeed;
        }

        #endregion

        #region Resolution control

        private void DrawResolutionControl(UIStyles s)
        {
            Section.BeginWithRight(s, "Resolution", () =>
            {
                GUILayout.Label(_resolution.GetCurrentResolutionText(), s.LabelMuted);
            });

            const int maxButtonsPerRow = 4;
            var options = _resolution.ResolutionOptions;

            for (int rowStart = 0; rowStart < options.Length; rowStart += maxButtonsPerRow)
            {
                GUILayout.BeginHorizontal();

                int rowEnd = Mathf.Min(rowStart + maxButtonsPerRow, options.Length);
                for (int i = rowStart; i < rowEnd; i++)
                {
                    var res = options[i];
                    bool isActive = _resolution.CurrentResolutionIndex == i;
                    string label = string.IsNullOrEmpty(res.label) ? $"{res.width}x{res.height}" : res.label;
                    if (ToggleButton.Draw(s, label, isActive, 96f, UITheme.InputHeight))
                    {
                        _resolution.SetResolution(i);
                    }
                }
                GUILayout.FlexibleSpace();
                GUILayout.EndHorizontal();
            }

            Section.End();
        }

        #endregion
    }
}
