using System.Collections.Generic;
using UnityEngine;

namespace TypemUp
{
    // Keeps the words readable in a crowd. The locked word comes first, then the closest ships:
    // they stay in front and in place, and the others slide away from them.
    public class EnemyLabelLayout : MonoBehaviour
    {
        [SerializeField] EnemySpawner _enemySpawner;
        [SerializeField] Transform _player;

        [Header("Spacing")]
        [SerializeField, Min(0f)] float _gap = 0.06f;
        [Tooltip("How far a word may leave its ship before overlapping is the smaller problem.")]
        [SerializeField, Min(0f)] float _maxShift = 1.2f;
        [SerializeField, Range(1, 8)] int _passes = 6;

        [Header("Front to back")]
        [SerializeField] int _frontOrder = 38;
        [SerializeField, Min(1)] int _layers = 10;
        [SerializeField] Vector2 _opacity = new Vector2(0.92f, 0.62f);
        [SerializeField, Min(1)] int _opaqueWords = 3;

        private readonly List<EnemyShip> _ships = new List<EnemyShip>();
        private readonly List<Vector2> _placed = new List<Vector2>();
        private System.Comparison<EnemyShip> _byPriority;

        private void Awake()
        {
            _byPriority = ComparePriority;
        }

        private void LateUpdate()
        {
            _ships.Clear();
            _placed.Clear();
            foreach (var ship in _enemySpawner.Ships)
            {
                // A pushed ship may be above the screen; its word waits for it to come back.
                ship.Label.SetShown(ship.Label.IsLocked || ship.transform.position.y <= _enemySpawner.SpawnY);
                if (ship.Label.IsVisible)
                    _ships.Add(ship);
            }

            _ships.Sort(_byPriority);
            for (int i = 0; i < _ships.Count; i++)
            {
                var label = _ships[i].Label;
                var position = FindFreePosition(label);
                _placed.Add(position);
                label.Place(position - label.Anchor, _frontOrder - 2 * Mathf.Min(i, _layers - 1),
                    Mathf.Lerp(_opacity.x, _opacity.y, i / (float)_opaqueWords));
            }
        }

        private int ComparePriority(EnemyShip a, EnemyShip b)
        {
            if (a.Label.IsLocked != b.Label.IsLocked)
                return a.Label.IsLocked ? -1 : 1;

            return DistanceToPlayer(a).CompareTo(DistanceToPlayer(b));
        }

        private float DistanceToPlayer(EnemyShip ship)
        {
            return (ship.transform.position - _player.position).sqrMagnitude;
        }

        private Vector2 FindFreePosition(EnemyLabel label)
        {
            var anchor = label.Anchor;
            var position = anchor;
            for (int pass = 0; pass < _passes; pass++)
            {
                bool moved = false;
                for (int i = 0; i < _placed.Count; i++)
                {
                    var room = label.HalfSize + _ships[i].Label.HalfSize + Vector2.one * _gap;
                    var offset = position - _placed[i];
                    var overlap = new Vector2(room.x - Mathf.Abs(offset.x), room.y - Mathf.Abs(offset.y));
                    if (overlap.x <= 0.001f || overlap.y <= 0.001f)
                        continue;

                    // The shorter way out keeps the word near its ship.
                    if (overlap.x < overlap.y)
                        position.x += offset.x < 0f ? -overlap.x : overlap.x;
                    else
                        position.y += offset.y < 0f ? -overlap.y : overlap.y;

                    position = label.Clamp(anchor + Vector2.ClampMagnitude(position - anchor, _maxShift));
                    moved = true;
                }

                if (!moved)
                    break;
            }

            return position;
        }
    }
}
