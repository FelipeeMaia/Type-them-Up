using UnityEngine;

namespace TypemUp.TypingMode
{
    [CreateAssetMenu(fileName = "WordBank", menuName = "TypemUp/Word Bank")]
    public class WordBank : ScriptableObject
    {
        [SerializeField] string[] _words;

        public bool TryGetRandomWord(int minLength, int maxLength, out string word)
        {
            word = null;
            int matches = 0;
            if (_words == null)
                return false;

            foreach (var entry in _words)
            {
                if (string.IsNullOrWhiteSpace(entry))
                    continue;

                var candidate = entry.Trim();
                if (candidate.Length < minLength || candidate.Length > maxLength)
                    continue;

                bool valid = true;
                foreach (char character in candidate)
                {
                    if (char.IsLetter(character))
                        continue;

                    valid = false;
                    break;
                }

                if (valid && Random.Range(0, ++matches) == 0)
                    word = candidate;
            }

            return word != null;
        }
    }
}
