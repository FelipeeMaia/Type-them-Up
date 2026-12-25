using System;
using UnityEngine;

namespace TypemUp
{
    public class ScoreManager : MonoBehaviour
    {
        private const string BestScoreKey = "TypemUp.BestScore";
        private const string MobileBestScoreKey = "TypemUp.BestScore.Mobile";

        [SerializeField] PlayerTyping _playerTyping;
        [SerializeField] PlayerHealth _playerHealth;

        [Header("Scoring")]
        [SerializeField, Min(0)] int _pointsPerCorrectLetter = 10;
        [SerializeField, Min(0)] int _pointsPerCompletedWordLetter = 50;
        [SerializeField, Min(0)] int _pointsLostPerMistake = 5;

        [Header("Combo")]
        [SerializeField, Min(1)] int _lettersPerMultiplier = 20;
        [SerializeField, Min(1)] int _maxMultiplier = 5;

        private string _bestScoreKey = BestScoreKey;
        private int _correctLetters;
        private int _mistakes;
        private float _playTime;

        public int Score { get; private set; }
        public int BestScore { get; private set; }
        public int Combo { get; private set; }
        public int Words { get; private set; }
        public int Multiplier => Mathf.Min(1 + Combo / _lettersPerMultiplier, _maxMultiplier);
        public float MultiplierProgress => Multiplier == _maxMultiplier
            ? 1f : Combo % _lettersPerMultiplier / (float)_lettersPerMultiplier;
        public float Accuracy => _correctLetters + _mistakes == 0
            ? 0f : _correctLetters / (float)(_correctLetters + _mistakes);
        // Standard typing measure: five letters count as one word.
        public float WordsPerMinute => _playTime < 1f ? 0f : _correctLetters / 5f / (_playTime / 60f);

        public event Action<int> OnScoreChanged;
        public event Action OnComboChanged;
        public event Action<int> OnMultiplierUp;
        public event Action<EnemyTarget, int> OnWordScored;

        private void Awake()
        {
            BestScore = PlayerPrefs.GetInt(_bestScoreKey, 0);
        }

        // The phone version runs at another pace, so its record is kept apart.
        public void UseMobileRecord()
        {
            _bestScoreKey = MobileBestScoreKey;
            BestScore = PlayerPrefs.GetInt(_bestScoreKey, 0);
        }

        private void OnEnable()
        {
            _playerTyping.OnTypingResolved += HandleTypingResult;
            _playerHealth.OnDamaged += HandleDamage;
        }

        private void OnDisable()
        {
            _playerTyping.OnTypingResolved -= HandleTypingResult;
            _playerHealth.OnDamaged -= HandleDamage;
        }

        private void Update()
        {
            // Only time with something to type counts for the typing speed.
            if (_playerTyping.ActiveTarget != null)
                _playTime += Time.deltaTime;
        }

        public void ResetScore()
        {
            _correctLetters = 0;
            _mistakes = 0;
            _playTime = 0f;
            Words = 0;
            Score = 0;
            OnScoreChanged?.Invoke(Score);
            SetCombo(0);
        }

        public bool TrySaveBestScore()
        {
            if (Score <= BestScore)
                return false;

            BestScore = Score;
            PlayerPrefs.SetInt(_bestScoreKey, BestScore);
            PlayerPrefs.Save();
            return true;
        }

        private void HandleTypingResult(TypingResult result)
        {
            if (!result.IsCorrect)
            {
                _mistakes++;
                SetCombo(0);
                AddScore(-_pointsLostPerMistake);
                return;
            }

            _correctLetters++;
            SetCombo(Combo + 1);
            AddScore(_pointsPerCorrectLetter * Multiplier);

            if (!result.CompletedWord)
                return;

            Words++;
            int points = _pointsPerCompletedWordLetter * result.CompletedWordLength * Multiplier;
            AddScore(points);
            OnWordScored?.Invoke(result.Target, points);
        }

        private void HandleDamage(EnemyShip ship)
        {
            SetCombo(0);
        }

        private void SetCombo(int value)
        {
            int previous = Multiplier;
            Combo = value;
            OnComboChanged?.Invoke();

            if (Multiplier > previous)
                OnMultiplierUp?.Invoke(Multiplier);
        }

        private void AddScore(int points)
        {
            Score = Mathf.Max(0, Score + points);
            OnScoreChanged?.Invoke(Score);
        }
    }
}
