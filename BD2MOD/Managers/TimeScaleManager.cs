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

            // Xử lý phím 1-5 để điều chỉnh tốc độ game
            if (Input.GetKeyDown(KeyCode.Alpha1) && options.Length > 0)
            {
                SetTimeScale(0);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2) && options.Length > 1)
            {
                SetTimeScale(1);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha3) && options.Length > 2)
            {
                SetTimeScale(2);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha4) && options.Length > 3)
            {
                SetTimeScale(3);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha5) && options.Length > 4)
            {
                SetTimeScale(4);
            }
        }
    }
}

