using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace TypemUp
{
    // World-space word that follows the ship and always stays readable inside the playfield.
    public class EnemyLabel : MonoBehaviour
    {
        [SerializeField] EnemyTarget _target;
        [SerializeField] Transform _shipPivot;
        [SerializeField] TextMeshPro _text;
        [SerializeField] SpriteRenderer _background;

        [Header("Placement")]
        [SerializeField] Vector2 _offset = new Vector2(0f, 0.78f);
        [SerializeField] Vector2 _padding = new Vector2(0.3f, 0.12f);
        [SerializeField] Vector2 _limits = new Vector2(3.65f, 4.55f);

        [Header("Colors")]
        [SerializeField] Color _defaultColor = Color.white;
        [SerializeField] Color _lockedColor = Color.yellow;
        [SerializeField] Color _defaultBackground = new Color(0f, 0f, 0f, 0.45f);
        [SerializeField] Color _lockedBackground = new Color(0f, 0f, 0f, 0.8f);

        [Header("Shift")]
        [SerializeField, Min(0f)] float _shiftSpeed = 5f;

        private Vector2 _halfSize;
        private Vector2 _shift;
        private bool _hasLetters;
        private bool _isShown = true;

        public Vector2 HalfSize => _halfSize;
        public bool IsLocked => _target.IsLocked;
        public bool IsVisible => _hasLetters && _isShown;

        // Where the word wants to be: above its ship and inside the playfield.
        public Vector2 Anchor => Clamp((Vector2)_target.transform.position + _offset * _shipPivot.localScale.x);

        private void Awake()
        {
            _target.OnLettersChange += UpdateLetters;
            _target.OnLockChange += UpdateLock;
        }

        private void OnEnable()
        {
            UpdateLock(false);
        }

        private void OnDestroy()
        {
            _target.OnLettersChange -= UpdateLetters;
            _target.OnLockChange -= UpdateLock;
        }

        public Vector2 Clamp(Vector2 position)
        {
            float maxX = Mathf.Max(0f, _limits.x - _halfSize.x);
            position.x = Mathf.Clamp(position.x, -maxX, maxX);
            position.y = Mathf.Min(position.y, _limits.y);
            return position;
        }

        public void SetShown(bool shown)
        {
            _isShown = shown;
            _text.enabled = IsVisible;
            _background.enabled = IsVisible;
        }

        // Moves toward the shift instead of jumping, so the words never flicker.
        public void Place(Vector2 shift, int order, float opacity)
        {
            _shift = Vector2.MoveTowards(_shift, shift, _shiftSpeed * Time.deltaTime);
            transform.position = Clamp(Anchor + _shift);
            _background.sortingOrder = order;
            _text.sortingOrder = order + 1;

            var color = _background.color;
            color.a = opacity;
            _background.color = color;
        }

        private void UpdateLetters(IReadOnlyList<char> letters)
        {
            _hasLetters = letters.Count > 0;
            SetShown(_isShown);
            if (!_hasLetters)
                return;

            var characters = new char[letters.Count];
            for (int i = 0; i < letters.Count; i++)
                characters[i] = letters[i];
            _text.SetText(characters);

            var size = _text.GetPreferredValues(new string(characters));
            _background.size = size + _padding;
            _halfSize = Vector2.Scale(_background.size, transform.lossyScale) * 0.5f;

            if (letters.Count == _target.OriginalWordLength)
            {
                _shift = Vector2.zero;
                return;
            }

            _text.transform.DOKill(true);
            _text.transform.DOPunchScale(Vector3.one * 0.22f, 0.14f, 6).SetLink(gameObject);
        }

        private void UpdateLock(bool locked)
        {
            _text.color = locked ? _lockedColor : _defaultColor;
            _background.color = locked ? _lockedBackground : _defaultBackground;
        }
    }
}
