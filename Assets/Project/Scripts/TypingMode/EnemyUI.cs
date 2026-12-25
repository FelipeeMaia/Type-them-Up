using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace TypemUp.TypingMode
{
    public class EnemyUI : MonoBehaviour
    {
        [SerializeField] TMP_Text _lettersDisplay;
        [SerializeField] Vector3 _offset = new Vector3(0, 2, 0);
        [SerializeField] Color _lockedColor = Color.yellow;

        private EnemyTarget _target;
        private RectTransform _uiElement;
        private Canvas _canvas;
        private Camera _camera;
        private Color _defaultColor;

        public void SetUp(EnemyTarget target)
        {
            _target = target;
            _uiElement = GetComponent<RectTransform>();
            _canvas = GetComponentInParent<Canvas>();
            _camera = Camera.main;
            _defaultColor = _lettersDisplay.color;

            _target.OnLettersChange += UpdateDisplay;
            _target.OnLockChange += UpdateLock;
            UpdateDisplay(_target.RemainingLetters);
            UpdateLock(_target.IsLocked);
            UpdatePosition();
        }

        private void LateUpdate()
        {
            if (_target == null)
            {
                Destroy(gameObject);
                return;
            }

            UpdatePosition();
        }

        private void UpdatePosition()
        {
            if (_camera == null || _canvas == null)
                return;

            var screenPosition = _camera.WorldToScreenPoint(_target.transform.position + _offset);
            if (screenPosition.z < 0)
                return;

            var canvasCamera = _canvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null : _canvas.worldCamera;
            if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
                (RectTransform)_canvas.transform, screenPosition, canvasCamera, out var position))
                _uiElement.position = position;
        }

        private void UpdateDisplay(IReadOnlyList<char> letters)
        {
            if (letters.Count == 0)
            {
                _lettersDisplay.text = string.Empty;
                return;
            }

            var characters = new char[letters.Count];
            for (int i = 0; i < letters.Count; i++)
                characters[i] = letters[i];
            _lettersDisplay.text = new string(characters);
        }

        private void UpdateLock(bool locked)
        {
            _lettersDisplay.color = locked ? _lockedColor : _defaultColor;
        }

        private void OnDestroy()
        {
            if (_target == null)
                return;

            _target.OnLettersChange -= UpdateDisplay;
            _target.OnLockChange -= UpdateLock;
        }
    }
}
