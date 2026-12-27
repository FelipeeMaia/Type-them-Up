using System;
using UnityEngine;

namespace TypemUp.Ads
{
    // Decides when ads appear: one optional continue per run, and an automatic ad only when leaving the results.
    public class AdBreaks : MonoBehaviour
    {
        private const string RunsKey = "TypemUp.Ads.Runs";
        private const string DefeatsKey = "TypemUp.Ads.Defeats";

        [SerializeField] GameManager _gameManager;
        [SerializeField] AdService _ads;

        [Header("Automatic ad")]
        [SerializeField, Min(1)] int _defeatsPerAd = 3;
        [SerializeField, Min(0f)] float _minSecondsBetween = 180f;
        [Tooltip("The first runs of a new player never have an automatic ad.")]
        [SerializeField, Min(0)] int _freeRuns = 3;

        private int _runs;
        private int _defeats;
        private float _lastAdTime;

        public bool CanContinue => _gameManager.CanContinue && _ads.IsRewardedReady;
        // Real time, because timeScale stops during a pause.
        private bool IsBreakDue => _runs > _freeRuns && _defeats >= _defeatsPerAd &&
            Time.realtimeSinceStartup - _lastAdTime >= _minSecondsBetween;

        private void Awake()
        {
            _runs = PlayerPrefs.GetInt(RunsKey, 0);
            _defeats = PlayerPrefs.GetInt(DefeatsKey, 0);
            _lastAdTime = Time.realtimeSinceStartup;
        }

        private void OnEnable()
        {
            _gameManager.OnStateChanged += HandleState;
        }

        private void OnDisable()
        {
            _gameManager.OnStateChanged -= HandleState;
        }

        // Watching the optional ad also delays the automatic one.
        public void WatchToContinue()
        {
            if (!CanContinue)
                return;

            _ads.ShowRewarded(() =>
            {
                RestartCount();
                _gameManager.ContinueGame();
            });
        }

        public void Leave(Action next)
        {
            if (_gameManager.State != GameState.GameOver || !IsBreakDue || !_ads.IsInterstitialReady)
            {
                next();
                return;
            }

            _ads.ShowInterstitial(() =>
            {
                RestartCount();
                next();
            });
        }

        private void HandleState(GameState state)
        {
            if (state != GameState.GameOver)
                return;

            if (!_gameManager.HasContinued)
                PlayerPrefs.SetInt(RunsKey, ++_runs);

            PlayerPrefs.SetInt(DefeatsKey, ++_defeats);
        }

        private void RestartCount()
        {
            _defeats = 0;
            _lastAdTime = Time.realtimeSinceStartup;
            PlayerPrefs.SetInt(DefeatsKey, 0);
        }
    }
}
