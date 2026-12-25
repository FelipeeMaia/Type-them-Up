using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TypemUp.UI
{
    // One touch surface for every key: each finger types on contact and picks the closest key.
    public class TouchKeyboard : MonoBehaviour, IPointerDownHandler
    {
        [SerializeField] PlayerTyping _playerTyping;
        [SerializeField] KeyboardKey _keyPrefab;
        [SerializeField] RectTransform _keyArea;
        [SerializeField] Vector2 _spacing = new Vector2(6f, 10f);

        [Header("Touch")]
        [Tooltip("How much closer an expected letter counts, in keys. Forgives near misses without showing it.")]
        [SerializeField, Range(0f, 0.6f)] float _assist = 0.3f;
        [Tooltip("Touches farther than this from every key are ignored, in keys.")]
        [SerializeField, Min(0.5f)] float _reach = 0.95f;

        private readonly List<KeyboardKey> _keys = new List<KeyboardKey>();
        private Vector2 _cell;

        private void Awake()
        {
            foreach (var row in KeyboardLayout.Rows)
            {
                foreach (char letter in row)
                {
                    var key = Instantiate(_keyPrefab, _keyArea);
                    key.name = $"[Key] - {letter}";
                    key.SetUp(letter);
                    _keys.Add(key);
                }
            }

            PlaceKeys();
        }

        private void OnRectTransformDimensionsChange()
        {
            PlaceKeys();
        }

        private void LateUpdate()
        {
            bool showHints = _playerTyping.enabled && _playerTyping.ActiveTarget == null;
            foreach (var key in _keys)
                key.SetHinted(showHints && _playerTyping.ExpectsLetter(key.Letter));
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!_playerTyping.enabled)
                return;

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_keyArea, eventData.position, eventData.pressEventCamera, out var point))
                return;

            var key = FindKey(point - _keyArea.rect.center);
            if (key == null)
                return;

            key.Press(_playerTyping.TypeLetter(key.Letter));
            Haptics.Tap();
        }

        private KeyboardKey FindKey(Vector2 point)
        {
            KeyboardKey closest = null;
            float closestDistance = float.MaxValue;

            foreach (var key in _keys)
            {
                var offset = point - key.Center;
                float distance = new Vector2(offset.x / _cell.x, offset.y / _cell.y).magnitude;
                if (distance > _reach)
                    continue;

                if (_playerTyping.ExpectsLetter(key.Letter))
                    distance -= _assist;

                if (distance >= closestDistance)
                    continue;

                closest = key;
                closestDistance = distance;
            }

            return closest;
        }

        private void PlaceKeys()
        {
            if (_keys.Count == 0)
                return;

            var area = _keyArea.rect.size;
            _cell = new Vector2(area.x / KeyboardLayout.Columns, area.y / KeyboardLayout.Rows.Length);
            foreach (var key in _keys)
            {
                KeyboardLayout.TryGetPosition(key.Letter, out var position);
                key.Place(Vector2.Scale(position, _cell), _cell - _spacing);
            }
        }
    }
}
