using UnityEngine;
using BD2MOD.Constants;

namespace BD2MOD.Managers
{
    /// <summary>
    /// Quản lý screen resolution
    /// </summary>
    public struct ResolutionOption
    {
        public int width;
        public int height;
        public string label;

        public ResolutionOption(int w, int h, string l)
        {
            width = w;
            height = h;
            label = l;
        }
    }

    public class ResolutionManager
    {
        private readonly ResolutionOption[] resolutionOptions = new ResolutionOption[]
        {
            new ResolutionOption(1280, 720, "1280x720"),
            new ResolutionOption(1366, 768, "1366x768"),
            new ResolutionOption(1600, 900, "1600x900"),
            new ResolutionOption(1920, 1080, "1920x1080"),
            new ResolutionOption(2560, 1440, "2560x1440"),
            new ResolutionOption(3840, 2160, "3840x2160"),
            new ResolutionOption(720, 1280, "720x1280"),
            new ResolutionOption(768, 1366, "768x1366"),
            new ResolutionOption(900, 1600, "900x1600"),
            new ResolutionOption(1080, 1920, "1080x1920"),
            new ResolutionOption(1440, 2560, "1440x2560"),
            new ResolutionOption(2160, 3840, "2160x3840")
        };
        
        private int currentResolutionIndex = -1;

        public ResolutionOption[] ResolutionOptions => resolutionOptions;
        public int CurrentResolutionIndex => currentResolutionIndex;

        public void Initialize()
        {
            UpdateCurrentResolutionIndex();
        }

        public void SetResolution(int index)
        {
            if (index >= 0 && index < resolutionOptions.Length)
            {
                var resolution = resolutionOptions[index];
                Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
                currentResolutionIndex = index;
                Debug.Log($"[AmriMod] Resolution set to {resolution.label}");
            }
        }

        public void UpdateCurrentResolutionIndex()
        {
            int currentWidth = Screen.width;
            int currentHeight = Screen.height;
            
            for (int i = 0; i < resolutionOptions.Length; i++)
            {
                if (resolutionOptions[i].width == currentWidth && resolutionOptions[i].height == currentHeight)
                {
                    currentResolutionIndex = i;
                    return;
                }
            }
            // Nếu không tìm thấy, đặt về -1 (không khớp với bất kỳ option nào)
            currentResolutionIndex = -1;
        }

        public string GetCurrentResolutionText()
        {
            return currentResolutionIndex >= 0 
                ? resolutionOptions[currentResolutionIndex].label 
                : $"{Screen.width}x{Screen.height} (Custom)";
        }
    }
}

