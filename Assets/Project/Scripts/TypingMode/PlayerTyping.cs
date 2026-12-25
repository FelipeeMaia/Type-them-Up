using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TypemUp.TypingMode
{
    public readonly struct TypingResult
    {
        public char Character { get; }
        public bool IsCorrect { get; }
        public int CompletedWordLength { get; }

        public TypingResult(char character, bool isCorrect, int completedWordLength = 0)
        {
            Character = character;
            IsCorrect = isCorrect;
            CompletedWordLength = completedWordLength;
        }
    }

    public class PlayerTyping : MonoBehaviour
    {
        private readonly List<EnemyTarget> _targets = new List<EnemyTarget>();
        private EnemyTarget _activeTarget;
        private Keyboard _keyboard;

        public event Action<char> OnType;
        public event Action<TypingResult> OnTypingResolved;
        public EnemyTarget ActiveTarget => _activeTarget != null && _activeTarget.IsAlive
            ? _activeTarget : null;

        public void RegisterTarget(EnemyTarget target)
        {
            _targets.RemoveAll(item => item == null || !item.IsAlive);
            if (target != null && target.IsAlive && !_targets.Contains(target))
                _targets.Add(target);
        }

        private void OnEnable()
        {
            _keyboard = Keyboard.current;
            if (_keyboard != null)
                _keyboard.onTextInput += HandleTextInput;
        }

        private void OnDisable()
        {
            if (_keyboard != null)
                _keyboard.onTextInput -= HandleTextInput;
        }

        private void HandleTextInput(char character)
        {
            TypeLetter(character);
        }

        public bool TypeLetter(char character)
        {
            if (!char.IsLetter(character))
                return false;

            character = char.ToUpperInvariant(character);
            OnType?.Invoke(character);
            _targets.RemoveAll(target => target == null || !target.IsAlive);

            if (ActiveTarget == null)
            {
                if (_activeTarget != null)
                    _activeTarget.SetLocked(false);

                _activeTarget = _targets.Find(target => target.MatchesNextLetter(character));
                if (_activeTarget == null)
                {
                    OnTypingResolved?.Invoke(new TypingResult(character, false));
                    return false;
                }

                _activeTarget.SetLocked(true);
            }

            // A wrong letter never switches the active target.
            var target = _activeTarget;
            bool matched = target.CheckLetter(character);
            int completedWordLength = matched && target.RemainingLetters.Count == 0
                ? target.OriginalWordLength : 0;

            if (!target.IsAlive)
            {
                _targets.Remove(target);
                _activeTarget = null;
            }

            OnTypingResolved?.Invoke(new TypingResult(character, matched, completedWordLength));
            return matched;
        }
    }
}
