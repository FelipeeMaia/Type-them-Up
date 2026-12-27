using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TypemUp.UI
{
    public class HudView : MonoBehaviour
    {
        [SerializeField] ScoreManager _scoreManager;
        [SerializeField] PlayerHealth _playerHealth;
        [SerializeField] EnemySpawner _enemySpawner;
        [SerializeField] SkinCollection _skins;

        [Header("Score")]
        [SerializeField] TMP_Text _scoreText;
        [SerializeField] TMP_Text _waveText;
        [SerializeField, Min(0f)] float _countTime = 0.25f;

        [Header("Combo")]
        [SerializeField] CanvasGroup _comboGroup;
        [SerializeField] TMP_Text _multiplierText;
        [SerializeField] Image _comboFill;

        [Header("Lives")]
        [SerializeField] Image[] _lives;
        [SerializeField] Color _lostColor = new Color(1f, 1f, 1f, 0.15f);

        [Header("Wave banner")]
        [SerializeField] CanvasGroup _banner;
        [SerializeField] TMP_Text _bannerText;

        private int _shownScore;

        private void OnEnable()
        {
            _scoreManager.OnScoreChanged += UpdateScore;
            _scoreManager.OnComboChanged += UpdateCombo;
            _scoreManager.OnMultiplierUp += PunchMultiplier;
            _playerHealth.OnLivesChanged += UpdateLives;
            _enemySpawner.OnWaveStarted += ShowWave;
            _enemySpawner.OnWaveResumed += ShowWave;
            _skins.OnEquipped += UpdateLifeIcons;
            _banner.alpha = 0f;
        }

        private void OnDisable()
        {
            _scoreManager.OnScoreChanged -= UpdateScore;
            _scoreManager.OnComboChanged -= UpdateCombo;
            _scoreManager.OnMultiplierUp -= PunchMultiplier;
            _playerHealth.OnLivesChanged -= UpdateLives;
            _enemySpawner.OnWaveStarted -= ShowWave;
            _enemySpawner.OnWaveResumed -= ShowWave;
            _skins.OnEquipped -= UpdateLifeIcons;
        }

        private void Start()
        {
            UpdateLifeIcons(_skins.Equipped);
        }

        private void UpdateScore(int score)
        {
            DOTween.Kill(_scoreText);
            DOTween.To(() => _shownScore, SetShownScore, score, score == 0 ? 0f : _countTime)
                .SetTarget(_scoreText).SetLink(gameObject);
        }

        private void SetShownScore(int score)
        {
            _shownScore = score;
            _scoreText.SetText("{0}", score);
        }

        private void UpdateCombo()
        {
            _comboGroup.alpha = _scoreManager.Combo > 0 ? 1f : 0.35f;
            _multiplierText.SetText("x{0}", _scoreManager.Multiplier);
            _comboFill.fillAmount = _scoreManager.MultiplierProgress;
        }

        private void PunchMultiplier(int multiplier)
        {
            _multiplierText.transform.DOKill(true);
            _multiplierText.transform.DOPunchScale(Vector3.one * 0.7f, 0.35f, 6).SetLink(gameObject);
        }

        private void UpdateLives(int lives)
        {
            for (int i = 0; i < _lives.Length; i++)
            {
                bool hasLife = i < lives;
                bool justLost = i == lives && lives < _playerHealth.MaxLives;
                _lives[i].color = hasLife ? Color.white : _lostColor;
                if (!justLost)
                    continue;

                _lives[i].transform.DOKill(true);
                _lives[i].transform.DOPunchScale(Vector3.one * 0.9f, 0.4f, 5).SetLink(gameObject);
            }
        }

        private void UpdateLifeIcons(ShipSkin skin)
        {
            foreach (var life in _lives)
                life.sprite = skin.Ship;
        }

        private void ShowWave(int wave)
        {
            _waveText.SetText("WAVE {0}", wave);
            _bannerText.SetText("WAVE {0}", wave);

            var banner = _banner.transform;
            DOTween.Kill(_banner);
            _banner.alpha = 0f;
            banner.localScale = Vector3.one * 1.6f;
            DOTween.Sequence().SetTarget(_banner).SetLink(gameObject)
                .Append(_banner.DOFade(1f, 0.18f))
                .Join(banner.DOScale(1f, 0.32f).SetEase(Ease.OutBack))
                .AppendInterval(0.75f)
                .Append(_banner.DOFade(0f, 0.25f))
                .Join(banner.DOScale(0.8f, 0.25f).SetEase(Ease.InQuad));
        }
    }
}
