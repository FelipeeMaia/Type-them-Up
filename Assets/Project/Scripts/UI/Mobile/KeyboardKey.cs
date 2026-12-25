using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TypemUp.UI
{
    public class KeyboardKey : MonoBehaviour
    {
        [SerializeField] Image _background;
        [SerializeField] TMP_Text _label;

        [Header("Colors")]
        [SerializeField] Color _normalColor = new Color(1f, 1f, 1f, 0.16f);
        [SerializeField] Color _hintColor = Color.cyan;
        [SerializeField] Color _correctColor = Color.yellow;
        [SerializeField] Color _wrongColor = Color.red;
        [SerializeField] Color _normalLabel = Color.white;
        [SerializeField] Color _hintLabel = Color.black;

        [Header("Press")]
        [SerializeField, Range(0.5f, 1.5f)] float _pressedScale = 0.88f;
        [SerializeField, Min(0f)] float _releaseTime = 0.18f;

        private bool _isHinted;

        public char Letter { get; private set; }
        public Vector2 Center { get; private set; }

        public void SetUp(char letter)
        {
            Letter = letter;
            _label.SetText(letter.ToString());
            ApplyColors();
        }

        public void Place(Vector2 center, Vector2 size)
        {
            Center = center;
            var rect = (RectTransform)transform;
            rect.anchoredPosition = center;
            rect.sizeDelta = size;
        }

        // Marks the letters that start a ship while no word is locked.
        public void SetHinted(bool hinted)
        {
            if (_isHinted == hinted)
                return;

            _isHinted = hinted;
            _background.DOKill();
            ApplyColors();
        }

        public void Press(bool correct)
        {
            _background.DOKill();
            _background.color = correct ? _correctColor : _wrongColor;
            _background.DOColor(_isHinted ? _hintColor : _normalColor, _releaseTime).SetUpdate(true).SetLink(gameObject);

            transform.DOKill();
            transform.localScale = Vector3.one * _pressedScale;
            transform.DOScale(1f, _releaseTime).SetEase(Ease.OutBack).SetUpdate(true).SetLink(gameObject);
        }

        private void ApplyColors()
        {
            _background.color = _isHinted ? _hintColor : _normalColor;
            _label.color = _isHinted ? _hintLabel : _normalLabel;
        }
    }
}
