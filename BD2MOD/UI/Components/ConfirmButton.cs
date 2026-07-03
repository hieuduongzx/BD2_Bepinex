using System.Collections.Generic;
using UnityEngine;
using BD2MOD.UI.Theme;

namespace BD2MOD.UI.Components
{
    /// <summary>
    /// Stateful "click twice to confirm" button. State chia sẻ qua actionKey.
    /// </summary>
    public class ConfirmButton
    {
        private const float DefaultTimeout = 2.5f;

        private string _pendingKey = "";
        private float _expireAt = 0f;
        private readonly float _timeout;

        public ConfirmButton(float timeoutSeconds = DefaultTimeout)
        {
            _timeout = timeoutSeconds;
        }

        /// <summary>
        /// Cập nhật state (gọi đầu mỗi frame OnGUI). Reset key nếu đã quá hạn.
        /// </summary>
        public void Tick()
        {
            if (string.IsNullOrEmpty(_pendingKey)) return;
            if (Time.unscaledTime > _expireAt)
            {
                _pendingKey = "";
                _expireAt = 0f;
            }
        }

        /// <summary>
        /// Vẽ button có 2-step confirm. Trả true nếu user đã xác nhận lần 2.
        /// </summary>
        public bool Draw(UIStyles styles, string label, string confirmLabel, string actionKey,
            float width, bool isEnabled = true)
        {
            bool isConfirming = _pendingKey == actionKey && Time.unscaledTime <= _expireAt;
            string display = isConfirming ? confirmLabel : label;
            GUIStyle style = isConfirming ? styles.WarningButton : styles.SmallButton;

            bool prev = GUI.enabled;
            GUI.enabled = prev && isEnabled;
            bool clicked = GUILayout.Button(display, style, GUILayout.Width(width));
            GUI.enabled = prev;

            if (!isEnabled || !clicked) return false;

            if (isConfirming)
            {
                _pendingKey = "";
                _expireAt = 0f;
                return true;
            }

            _pendingKey = actionKey;
            _expireAt = Time.unscaledTime + _timeout;
            return false;
        }
    }
}
