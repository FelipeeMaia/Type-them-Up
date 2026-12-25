using DG.Tweening;
using UnityEngine;

namespace TypemUp.TypingMode.UI
{
    // Fades a group of UI in and out. Runs on unscaled time, so it also works while paused.
    [RequireComponent(typeof(CanvasGroup))]
    public class UIScreen : MonoBehaviour
    {
        [SerializeField] RectTransform _panel;
        [SerializeField, Min(0f)] float _duration = 0.28f;
        [SerializeField, Range(0.5f, 1.5f)] float _hiddenScale = 0.85f;

        private CanvasGroup _group;
        private bool _isVisible;

        private void Awake()
        {
            _group = GetComponent<CanvasGroup>();
            _group.alpha = 0f;
            SetInteractive(false);
        }

        public void SetVisible(bool visible, float delay = 0f)
        {
            if (_isVisible == visible)
                return;

            _isVisible = visible;
            DOTween.Kill(this);
            SetInteractive(false);

            var sequence = DOTween.Sequence().SetUpdate(true).SetTarget(this).SetLink(gameObject);
            if (visible)
            {
                if (_panel != null)
                    _panel.localScale = Vector3.one * _hiddenScale;

                sequence.AppendInterval(delay).Append(_group.DOFade(1f, _duration));
                if (_panel != null)
                    sequence.Join(_panel.DOScale(1f, _duration * 1.4f).SetEase(Ease.OutBack));
                sequence.InsertCallback(delay + _duration * 0.5f, () => SetInteractive(true));
            }
            else
            {
                sequence.Append(_group.DOFade(0f, _duration * 0.6f));
            }
        }

        private void SetInteractive(bool interactive)
        {
            _group.interactable = interactive;
            _group.blocksRaycasts = interactive;
        }
    }
}
