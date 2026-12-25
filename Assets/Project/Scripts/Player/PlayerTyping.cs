using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TypemUp.Player
{
    public class PlayerTyping : MonoBehaviour
    {
        public Action<Char> OnType;

        private Keyboard _keyboard;

        private void OnEnable()
        {
            _keyboard = Keyboard.current;
            if (_keyboard != null)
                _keyboard.onTextInput += CheckForLetter;
        }

        private void OnDisable()
        {
            if (_keyboard != null)
                _keyboard.onTextInput -= CheckForLetter;
        }

        private void CheckForLetter(char character)
        {
            if (char.IsLetter(character))
                OnType?.Invoke(char.ToUpperInvariant(character));
        }
    }
}
