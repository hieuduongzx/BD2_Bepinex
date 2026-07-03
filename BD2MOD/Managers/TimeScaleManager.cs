using UnityEngine;
using BD2MOD.Constants;

namespace BD2MOD.Managers
{
    /// <summary>
    /// Quản lý game speed/time scale
    /// </summary>
    public class TimeScaleManager
    {
        private float currentTimeScale = ModConfiguration.DefaultTimeScale;

        // Cache để tránh gán lại không cần thiết
        private float lastAppliedTimeScale = 1.0f;
        private float lastGameTimeScale = 1.0f;

        public float CurrentTimeScale => currentTimeScale;
        public float[] TimeScaleOptions => ModConfiguration.TimeScaleOptions;

        public void SetTimeScale(int index)
        {
            var options = ModConfiguration.TimeScaleOptions;
            if (index >= 0 && index < options.Length)
            {
                currentTimeScale = options[index];
                Time.timeScale = currentTimeScale;
                lastAppliedTimeScale = currentTimeScale;
                Debug.Log($"[AmriMod] Time scale set to {currentTimeScale}x");
            }
        }

        /// <summary>
        /// Chỉ update Time.timeScale khi:
        /// 1. Giá trị currentTimeScale đã thay đổi, HOẶC
        /// 2. Game đã thay đổi Time.timeScale (ví dụ khi pause/unpause)
        /// </summary>
        public void UpdateTimeScale()
        {
            // Kiểm tra xem game có đang tự thay đổi timeScale không
            float currentGameTimeScale = Time.timeScale;

            // Chỉ gán lại khi cần thiết
            if (currentGameTimeScale != currentTimeScale ||
                lastAppliedTimeScale != currentTimeScale)
            {
                Time.timeScale = currentTimeScale;
                lastAppliedTimeScale = currentTimeScale;
            }

            lastGameTimeScale = currentGameTimeScale;
        }

        public void HandleTimeScaleInput()
        {
            var options = ModConfiguration.TimeScaleOptions;

            // Phím 1-5 (Alpha1..Alpha5) bind tới slot 0..4
            const int hotkeyCount = 5;
            int max = options.Length < hotkeyCount ? options.Length : hotkeyCount;

            for (int i = 0; i < max; i++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                {
                    SetTimeScale(i);
                    return;
                }
            }
        }
    }
}

