using TypemUp.TypingMode.Feedback;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TypemUp.TypingMode.UI
{
    // The shortcut is a digit because every letter belongs to the game.
    public class SoundButton : MonoBehaviour
    {
        [SerializeField] AudioManager _audio;
        [SerializeField] Button _button;
        [SerializeField] Image _icon;
        [SerializeField] Sprite _onIcon;
        [SerializeField] Sprite _offIcon;

        private void OnEnable()
        {
            _button.onClick.AddListener(_audio.ToggleMute);
            _audio.OnMuteChanged += UpdateIcon;
            UpdateIcon(_audio.IsMuted);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(_audio.ToggleMute);
            _audio.OnMuteChanged -= UpdateIcon;
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && (keyboard.digit0Key.wasPressedThisFrame || keyboard.numpad0Key.wasPressedThisFrame))
                _audio.ToggleMute();
        }

        private void UpdateIcon(bool muted)
        {
            _icon.sprite = muted ? _offIcon : _onIcon;
        }
    }
}
