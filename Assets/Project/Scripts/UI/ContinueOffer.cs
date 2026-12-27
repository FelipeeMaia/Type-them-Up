using DG.Tweening;
using TypemUp.Ads;
using UnityEngine;
using UnityEngine.UI;

namespace TypemUp.UI
{
    // Shows the continue button on the results, only while there is an ad ready to play.
    public class ContinueOffer : MonoBehaviour
    {
        [SerializeField] GameManager _gameManager;
        [SerializeField] AdService _ads;
        [SerializeField] AdBreaks _adBreaks;
        [SerializeField] Button _button;
        [SerializeField, Min(0f)] float _delay = 1.6f;
        [SerializeField, Min(0f)] float _popTime = 0.35f;

        private bool _isOpen;

        private void OnEnable()
        {
            _gameManager.OnStateChanged += HandleState;
            _ads.OnRewardedChanged += Refresh;
            _button.onClick.AddListener(_adBreaks.WatchToContinue);
            _button.gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            _gameManager.OnStateChanged -= HandleState;
            _ads.OnRewardedChanged -= Refresh;
            _button.onClick.RemoveListener(_adBreaks.WatchToContinue);
        }

        private void HandleState(GameState state)
        {
            DOTween.Kill(this);
            _isOpen = false;
            // The other states fade the whole screen out, so the button leaves with it.
            if (state != GameState.GameOver)
                return;

            _button.gameObject.SetActive(false);
            DOVirtual.DelayedCall(_delay, Open).SetTarget(this).SetLink(gameObject);
        }

        private void Open()
        {
            _isOpen = true;
            Refresh();
        }

        private void Refresh()
        {
            if (!_isOpen)
                return;

            bool visible = _adBreaks.CanContinue;
            if (_button.gameObject.activeSelf == visible)
                return;

            _button.gameObject.SetActive(visible);
            _button.transform.DOKill(true);
            if (visible)
                _button.transform.DOScale(1f, _popTime).From(0f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(gameObject);
        }
    }
}
