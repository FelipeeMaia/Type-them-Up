using System;
using System.Collections;
using UnityEngine;
#if UNITY_ANDROID || UNITY_IOS
using Unity.Services.LevelPlay;
#endif

namespace TypemUp.Ads
{
    // The only script that talks to LevelPlay. Without a key, a connection or a phone, no ad is ever ready and the game goes on.
    public class AdService : MonoBehaviour
    {
        [Header("LevelPlay dashboard, Android app")]
        [SerializeField] string _appKey;
        [SerializeField] string _rewardedId;
        [SerializeField] string _interstitialId;
#pragma warning disable 0414, 0067 // Not used where there are no ads, but the field and the event have to exist.
        [SerializeField, Min(5f)] float _retryDelay = 30f;

        public event Action OnRewardedChanged;
#pragma warning restore 0414, 0067

#if UNITY_ANDROID || UNITY_IOS
        private Action _onEarned;
        private Action _onInterstitialClosed;
        private bool _isEarned;
        private bool _isClosed;
        private LevelPlayRewardedAd _rewarded;
        private LevelPlayInterstitialAd _interstitial;

        public bool IsRewardedReady => _rewarded != null && _rewarded.IsAdReady();
        public bool IsInterstitialReady => _interstitial != null && _interstitial.IsAdReady();

        private void Start()
        {
#if UNITY_EDITOR
            // Mock ads accept any key.
            if (string.IsNullOrEmpty(_appKey))
                _appKey = _rewardedId = _interstitialId = "editor";
#endif
            if (string.IsNullOrEmpty(_appKey))
            {
                Debug.Log("Ads are off: AdService has no app key.");
                return;
            }

            LevelPlay.OnInitSuccess += CreateAds;
            LevelPlay.OnInitFailed += HandleInitFailed;
            // No personalized ads until the game has a consent screen.
            LevelPlayPrivacySettings.SetGDPRConsent(false);
            LevelPlay.Init(_appKey);
        }

        private void OnDestroy()
        {
            LevelPlay.OnInitSuccess -= CreateAds;
            LevelPlay.OnInitFailed -= HandleInitFailed;
            _rewarded?.DestroyAd();
            _interstitial?.DestroyAd();
        }

        // The reward can arrive before or after the ad closes, and the game only goes on after both.
        public void ShowRewarded(Action onEarned)
        {
            if (!IsRewardedReady)
                return;

            _onEarned = onEarned;
            _isEarned = false;
            _isClosed = false;
            _rewarded.ShowAd();
        }

        public void ShowInterstitial(Action onClosed)
        {
            // A second tap means that no ad is covering the screen, so the player is never stuck.
            if (_onInterstitialClosed != null || !IsInterstitialReady)
            {
                _onInterstitialClosed = null;
                onClosed();
                return;
            }

            _onInterstitialClosed = onClosed;
            _interstitial.ShowAd();
        }

        private void HandleInitFailed(LevelPlayInitError error)
        {
            Debug.LogWarning($"Ads did not start: {error.ErrorMessage}");
            StartCoroutine(Retry(() => LevelPlay.Init(_appKey)));
        }

        private void CreateAds(LevelPlayConfiguration configuration)
        {
            if (_rewarded != null)
                return;

            _rewarded = new LevelPlayRewardedAd(_rewardedId);
            _rewarded.OnAdLoaded += _ => OnRewardedChanged?.Invoke();
            _rewarded.OnAdLoadFailed += error => HandleLoadFailed("Rewarded", error, _rewarded.LoadAd);
            _rewarded.OnAdRewarded += (_, _) =>
            {
                _isEarned = true;
                TryGiveReward();
            };
            _rewarded.OnAdClosed += _ =>
            {
                _isClosed = true;
                TryGiveReward();
                ReloadRewarded();
            };
            _rewarded.OnAdDisplayFailed += (_, error) =>
            {
                Debug.LogWarning($"Rewarded ad did not show: {error.ErrorMessage}");
                _onEarned = null;
                ReloadRewarded();
            };

            _interstitial = new LevelPlayInterstitialAd(_interstitialId);
            _interstitial.OnAdLoadFailed += error => HandleLoadFailed("Interstitial", error, _interstitial.LoadAd);
            _interstitial.OnAdClosed += _ => FinishInterstitial();
            _interstitial.OnAdDisplayFailed += (_, error) =>
            {
                Debug.LogWarning($"Interstitial ad did not show: {error.ErrorMessage}");
                FinishInterstitial();
            };

            _rewarded.LoadAd();
            _interstitial.LoadAd();
        }

        private void TryGiveReward()
        {
            if (!_isEarned || !_isClosed)
                return;

            var onEarned = _onEarned;
            _onEarned = null;
            onEarned?.Invoke();
        }

        private void ReloadRewarded()
        {
            _rewarded.LoadAd();
            OnRewardedChanged?.Invoke();
        }

        private void FinishInterstitial()
        {
            var onClosed = _onInterstitialClosed;
            _onInterstitialClosed = null;
            _interstitial.LoadAd();
            onClosed?.Invoke();
        }

        private void HandleLoadFailed(string ad, LevelPlayAdError error, Action load)
        {
            Debug.LogWarning($"{ad} ad did not load: {error.ErrorMessage}");
            StartCoroutine(Retry(load));
        }

        private IEnumerator Retry(Action action)
        {
            yield return new WaitForSecondsRealtime(_retryDelay);
            action();
        }
#else
        public bool IsRewardedReady => false;
        public bool IsInterstitialReady => false;

        public void ShowRewarded(Action onEarned) { }
        public void ShowInterstitial(Action onClosed) => onClosed();
#endif
    }
}
