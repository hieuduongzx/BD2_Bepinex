using UnityEngine;
using BD2MOD.Constants;

namespace BD2MOD.Managers
{
    /// <summary>
    /// Một option độ phân giải.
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

    /// <summary>
    /// Quản lý screen resolution: list options + apply/detect.
    /// Chỉ recompute index khi Screen size thực sự thay đổi.
    /// </summary>
    public class ResolutionManager
    {
        private static readonly ResolutionOption[] _options = new ResolutionOption[]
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

        private int _currentIndex = -1;
        private int _lastWidth = -1;
        private int _lastHeight = -1;

        public ResolutionOption[] ResolutionOptions => _options;
        public int CurrentResolutionIndex => _currentIndex;

        public void Initialize()
        {
            UpdateCurrentResolutionIndex();
        }

        public void SetResolution(int index)
        {
            if (index < 0 || index >= _options.Length) return;

            var r = _options[index];
            Screen.SetResolution(r.width, r.height, Screen.fullScreen);
            _currentIndex = index;
            _lastWidth = r.width;
            _lastHeight = r.height;
            Debug.Log($"[BD2Mod] Resolution set to {r.label}");
        }

        /// <summary>
        /// Recompute index nếu Screen.width/height thay đổi từ lần check trước.
        /// Có thể gọi mỗi frame nhưng cost thực tế chỉ 2 int compare.
        /// </summary>
        public void UpdateCurrentResolutionIndex()
        {
            int w = Screen.width;
            int h = Screen.height;

            if (w == _lastWidth && h == _lastHeight) return;

            _lastWidth = w;
            _lastHeight = h;

            for (int i = 0; i < _options.Length; i++)
            {
                if (_options[i].width == w && _options[i].height == h)
                {
                    _currentIndex = i;
                    return;
                }
            }
            _currentIndex = -1;
        }

        public string GetCurrentResolutionText()
        {
            return _currentIndex >= 0
                ? _options[_currentIndex].label
                : $"{Screen.width}x{Screen.height} (Custom)";
        }
    }
}
