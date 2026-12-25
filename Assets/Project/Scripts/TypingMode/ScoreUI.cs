using TMPro;
using UnityEngine;

namespace TypemUp.TypingMode
{
    public class ScoreUI : MonoBehaviour
    {
        [SerializeField] ScoreManager _scoreManager;
        [SerializeField] TMP_Text _scoreText;

        private void OnEnable()
        {
            _scoreManager.OnScoreChanged += UpdateScore;
            UpdateScore(_scoreManager.Score);
        }

        private void OnDisable()
        {
            _scoreManager.OnScoreChanged -= UpdateScore;
        }

        private void UpdateScore(int score)
        {
            _scoreText.text = $"SCORE: {score}";
        }
    }
}
