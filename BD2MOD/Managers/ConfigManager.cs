using UnityEngine;
using System.IO;
using BD2MOD.Constants;
using BepInEx;

namespace BD2MOD.Managers
{
    [System.Serializable]
    public class ModConfigSettings
    {
        public float[] TimeScaleOptions = { 1.0f, 2.0f, 3.0f, 4.0f, 5.0f };
    }

    public static class ConfigManager
    {
        private static string ConfigPath => Path.Combine(Paths.ConfigPath, "BD2ModConfig.json");

        public static void LoadConfig()
        {
            try
            {
                ModConfigSettings settings;
                if (File.Exists(ConfigPath))
                {
                    string json = File.ReadAllText(ConfigPath);
                    settings = JsonUtility.FromJson<ModConfigSettings>(json);
                    
                    if (settings != null && settings.TimeScaleOptions != null && settings.TimeScaleOptions.Length > 0)
                    {
                        ModConfiguration.TimeScaleOptions = settings.TimeScaleOptions;
                        Debug.Log($"[BD2Mod] Loaded TimeScaleOptions from JSON: {string.Join(", ", settings.TimeScaleOptions)}");
                    }
                    else
                    {
                        SaveDefaultConfig();
                    }
                }
                else
                {
                    SaveDefaultConfig();
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[BD2Mod] Error loading config: {ex.Message}");
            }
        }

        public static void SaveDefaultConfig()
        {
            try
            {
                ModConfigSettings settings = new ModConfigSettings
                {
                    TimeScaleOptions = ModConfiguration.TimeScaleOptions
                };
                string json = JsonUtility.ToJson(settings, true);
                File.WriteAllText(ConfigPath, json);
                Debug.Log("[BD2Mod] Created default BD2ModConfig.json");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[BD2Mod] Error saving default config: {ex.Message}");
            }
        }

        public static void SaveCurrentConfig()
        {
            try
            {
                ModConfigSettings settings = new ModConfigSettings
                {
                    TimeScaleOptions = ModConfiguration.TimeScaleOptions
                };
                string json = JsonUtility.ToJson(settings, true);
                File.WriteAllText(ConfigPath, json);
                Debug.Log("[BD2Mod] Config saved");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[BD2Mod] Error saving config: {ex.Message}");
            }
        }
    }
}
