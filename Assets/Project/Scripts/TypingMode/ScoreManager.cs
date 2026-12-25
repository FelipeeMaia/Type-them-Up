using System;
using UnityEngine;

namespace TypemUp.TypingMode
{
    public class ScoreManager : MonoBehaviour
    {
        [SerializeField] PlayerTyping _playerTyping;

        [Header("Scoring")]
        [SerializeField, Min(0)] int _pointsPerCorrectLetter = 10;
        [SerializeField, Min(0)] int _pointsPerCompletedWordLetter = 50;
        [SerializeField, Min(0)] int _pointsLostPerMistake = 5;

        public int Score { get; private set; }
        public event Action<int> OnScoreChanged;

        private void OnEnable()
        {
            _playerTyping.OnTypingResolved += HandleTypingResult;
        }

        private void OnDisable()
        {
            _playerTyping.OnTypingResolved -= HandleTypingResult;
        }

        public void ResetScore()
        {
            SetScore(0);
        }

        private void HandleTypingResult(TypingResult result)
        {
            long delta = result.IsCorrect
                ? _pointsPerCorrectLetter + (long)_pointsPerCompletedWordLetter * result.CompletedWordLength
                : -(long)_pointsLostPerMistake;

            SetScore((int)Math.Max(0L, Math.Min(int.MaxValue, Score + delta)));
        }

        private void SetScore(int value)
        {
            if (Score == value)
                return;

            Score = value;
            OnScoreChanged?.Invoke(Score);
        }
    }
}
