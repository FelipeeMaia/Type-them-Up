using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace TypemUp.TypingMode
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

        [Header("Sorting")]
        [SerializeField] int _defaultOrder = 20;
        [SerializeField] int _lockedOrder = 30;

        private float _halfWidth;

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

        private void LateUpdate()
        {
            var position = (Vector2)_target.transform.position + _offset * _shipPivot.localScale.x;
            float maxX = Mathf.Max(0f, _limits.x - _halfWidth);
            position.x = Mathf.Clamp(position.x, -maxX, maxX);
            position.y = Mathf.Min(position.y, _limits.y);
            transform.position = position;
        }

        private void UpdateLetters(IReadOnlyList<char> letters)
        {
            bool visible = letters.Count > 0;
            _text.enabled = visible;
            _background.enabled = visible;
            if (!visible)
                return;

            var characters = new char[letters.Count];
            for (int i = 0; i < letters.Count; i++)
                characters[i] = letters[i];
            _text.SetText(characters);

            var size = _text.GetPreferredValues(new string(characters));
            _background.size = size + _padding;
            _halfWidth = _background.size.x * 0.5f * transform.lossyScale.x;

            if (letters.Count == _target.OriginalWordLength)
                return;

            _text.transform.DOKill(true);
            _text.transform.DOPunchScale(Vector3.one * 0.22f, 0.14f, 6).SetLink(gameObject);
        }

        private void UpdateLock(bool locked)
        {
            _text.color = locked ? _lockedColor : _defaultColor;
            _background.color = locked ? _lockedBackground : _defaultBackground;
            int order = locked ? _lockedOrder : _defaultOrder;
            _background.sortingOrder = order;
            _text.sortingOrder = order + 1;
        }
    }
}
