using DG.Tweening;
using TypemUp.TypingMode.Feedback;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TypemUp.TypingMode.UI
{
    public class ButtonFeedback : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] AudioManager _audio;
        [SerializeField] float _hoverScale = 1.07f;
        [SerializeField] float _pressedScale = 0.93f;

        public void OnPointerEnter(PointerEventData eventData)
        {
            _audio.Play(Sfx.Hover);
            ScaleTo(_hoverScale);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            ScaleTo(1f);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _audio.Play(Sfx.Click);
            ScaleTo(_pressedScale);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            ScaleTo(1f);
        }

        private void ScaleTo(float scale)
        {
            transform.DOKill();
            transform.DOScale(scale, 0.12f).SetEase(Ease.OutQuad).SetUpdate(true).SetLink(gameObject);
        }
    }
}
