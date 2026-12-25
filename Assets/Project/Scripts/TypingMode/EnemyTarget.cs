using System;
using System.Collections.Generic;
using UnityEngine;

namespace TypemUp.TypingMode
{
    public class EnemyTarget : MonoBehaviour
    {
        private readonly List<char> _letters = new List<char>();

        public event Action<IReadOnlyList<char>> OnLettersChange;
        public event Action<bool> OnLockChange;

        public IReadOnlyList<char> RemainingLetters => _letters;
        public bool IsAlive => isActiveAndEnabled && _letters.Count > 0;
        public bool IsLocked { get; private set; }
        public int OriginalWordLength { get; private set; }

        public void SetUp(string word)
        {
            if (string.IsNullOrWhiteSpace(word))
                throw new ArgumentException("A target needs a word.", nameof(word));

            _letters.Clear();
            _letters.AddRange(word.ToUpperInvariant());
            OriginalWordLength = _letters.Count;
            SetLocked(false);
            OnLettersChange?.Invoke(_letters);
        }

        public bool MatchesNextLetter(char typed)
        {
            return IsAlive && _letters[0] == char.ToUpperInvariant(typed);
        }

        public bool CheckLetter(char typed)
        {
            if (!MatchesNextLetter(typed))
                return false;

            _letters.RemoveAt(0);
            OnLettersChange?.Invoke(_letters);

            if (_letters.Count == 0)
                SetLocked(false);

            return true;
        }

        // Takes the target out of play without completing the word.
        public void Clear()
        {
            _letters.Clear();
            SetLocked(false);
            OnLettersChange?.Invoke(_letters);
        }

        public void SetLocked(bool locked)
        {
            if (IsLocked == locked)
                return;

            IsLocked = locked;
            OnLockChange?.Invoke(locked);
        }
    }
}
