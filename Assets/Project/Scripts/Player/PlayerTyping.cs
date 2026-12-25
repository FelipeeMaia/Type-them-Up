using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TypemUp
{
    public readonly struct TypingResult
    {
        public char Character { get; }
        public EnemyTarget Target { get; }
        public bool IsCorrect { get; }
        public int CompletedWordLength { get; }
        public bool CompletedWord => CompletedWordLength > 0;

        public TypingResult(char character, EnemyTarget target, bool isCorrect, int completedWordLength = 0)
        {
            Character = character;
            Target = target;
            IsCorrect = isCorrect;
            CompletedWordLength = completedWordLength;
        }
    }

    public class PlayerTyping : MonoBehaviour
    {
        private readonly List<EnemyTarget> _targets = new List<EnemyTarget>();
        private EnemyTarget _activeTarget;
        private Keyboard _keyboard;

        public event Action<EnemyTarget> OnTargetLocked;
        public event Action<TypingResult> OnTypingResolved;
        public EnemyTarget ActiveTarget => _activeTarget != null && _activeTarget.IsAlive
            ? _activeTarget : null;

        public void RegisterTarget(EnemyTarget target)
        {
            _targets.RemoveAll(item => item == null || !item.IsAlive);
            if (target != null && target.IsAlive && !_targets.Contains(target))
                _targets.Add(target);
        }

        public void ResetTargets()
        {
            _targets.Clear();
            _activeTarget = null;
        }

        // True when the letter would hit something right now.
        public bool ExpectsLetter(char character)
        {
            if (ActiveTarget != null)
                return ActiveTarget.MatchesNextLetter(character);

            foreach (var target in _targets)
            {
                if (target != null && target.MatchesNextLetter(character))
                    return true;
            }

            return false;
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

            if (ActiveTarget == null)
            {
                _activeTarget = FindClosestTarget(character);
                if (_activeTarget == null)
                {
                    OnTypingResolved?.Invoke(new TypingResult(character, null, false));
                    return false;
                }

                _activeTarget.SetLocked(true);
                OnTargetLocked?.Invoke(_activeTarget);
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

            OnTypingResolved?.Invoke(new TypingResult(character, target, matched, completedWordLength));
            return matched;
        }

        private EnemyTarget FindClosestTarget(char character)
        {
            EnemyTarget closest = null;
            float closestDistance = float.MaxValue;

            foreach (var target in _targets)
            {
                if (target == null || !target.MatchesNextLetter(character))
                    continue;

                float distance = (target.transform.position - transform.position).sqrMagnitude;
                if (distance >= closestDistance)
                    continue;

                closest = target;
                closestDistance = distance;
            }

            return closest;
        }
    }
}
