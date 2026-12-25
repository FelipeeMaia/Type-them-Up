using System.Collections.Generic;
using UnityEngine;

namespace TypemUp.TypingMode
{
    [CreateAssetMenu(fileName = "WordBank", menuName = "TypemUp/Word Bank")]
    public class WordBank : ScriptableObject
    {
        [SerializeField] string[] _words;

        // Skips words that start with a blocked letter, so one key never matches two ships.
        // Skips used words too, so a word only comes back after the others had their turn.
        public bool TryGetRandomWord(int minLength, int maxLength, ICollection<char> blockedInitials, ICollection<string> usedWords, out string word)
        {
            word = null;
            int matches = 0;
            if (_words == null)
                return false;

            foreach (var entry in _words)
            {
                if (string.IsNullOrWhiteSpace(entry))
                    continue;

                var candidate = entry.Trim().ToUpperInvariant();
                if (candidate.Length < minLength || candidate.Length > maxLength || !IsOnlyLetters(candidate))
                    continue;

                if (blockedInitials != null && blockedInitials.Contains(candidate[0]))
                    continue;

                if (usedWords != null && usedWords.Contains(candidate))
                    continue;

                if (Random.Range(0, ++matches) == 0)
                    word = candidate;
            }

            return word != null;
        }

        private static bool IsOnlyLetters(string text)
        {
            foreach (char character in text)
            {
                if (!char.IsLetter(character))
                    return false;
            }

            return true;
        }
    }
}
