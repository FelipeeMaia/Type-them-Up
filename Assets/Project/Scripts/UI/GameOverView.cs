using DG.Tweening;
using TMPro;
using TypemUp.Feedback;
using UnityEngine;

namespace TypemUp.UI
{
    public class GameOverView : MonoBehaviour
    {
        [SerializeField] GameManager _gameManager;
        [SerializeField] ScoreManager _scoreManager;
        [SerializeField] EnemySpawner _enemySpawner;
        [SerializeField] Wallet _wallet;
        [SerializeField] AudioManager _audio;

        [Header("Texts")]
        [SerializeField] TMP_Text _scoreText;
        [SerializeField] TMP_Text _bestText;
        [SerializeField] TMP_Text _waveText;
        [SerializeField] TMP_Text _wordsText;
        [SerializeField] TMP_Text _accuracyText;
        [SerializeField] TMP_Text _speedText;
        [SerializeField] TMP_Text _coinsText;
        [SerializeField] RectTransform _recordBadge;

        [Header("Timing")]
        [SerializeField, Min(0f)] float _countDelay = 1.4f;
        [SerializeField, Min(0f)] float _countTime = 0.9f;

        private void OnEnable()
        {
            _gameManager.OnStateChanged += HandleState;
        }

        private void OnDisable()
        {
            _gameManager.OnStateChanged -= HandleState;
        }

        private void HandleState(GameState state)
        {
            DOTween.Kill(this);
            if (state != GameState.GameOver)
                return;

            _waveText.SetText("{0}", _enemySpawner.Wave);
            _wordsText.SetText("{0}", _scoreManager.Words);
            _accuracyText.SetText("{0}%", Mathf.RoundToInt(_scoreManager.Accuracy * 100f));
            _speedText.SetText("{0}", Mathf.RoundToInt(_scoreManager.WordsPerMinute));
            _bestText.SetText("BEST {0}", _scoreManager.BestScore);
            _bestText.enabled = !_gameManager.IsNewRecord;
            _recordBadge.localScale = Vector3.zero;
            _scoreText.SetText("0");
            _coinsText.SetText("+0");

            int shown = 0;
            int shownCoins = 0;
            var sequence = DOTween.Sequence().SetUpdate(true).SetTarget(this).SetLink(gameObject)
                .AppendInterval(_countDelay)
                .Append(DOTween.To(() => shown, value => _scoreText.SetText("{0}", shown = value), _scoreManager.Score, _countTime).SetEase(Ease.OutCubic))
                .Append(_scoreText.transform.DOPunchScale(Vector3.one * 0.25f, 0.3f, 6))
                .Append(DOTween.To(() => shownCoins, value => _coinsText.SetText("+{0}", shownCoins = value), _wallet.RunCoins, _countTime * 0.5f).SetEase(Ease.OutCubic));

            if (_gameManager.IsNewRecord)
            {
                sequence.AppendCallback(() => _audio.Play(Sfx.Record))
                    .Append(_recordBadge.DOScale(1f, 0.4f).SetEase(Ease.OutBack));
            }
        }
    }
}
