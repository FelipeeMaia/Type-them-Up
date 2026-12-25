using System;
using UnityEngine;

namespace TypemUp.TypingMode
{
    public class Bullet : MonoBehaviour
    {
        [SerializeField, Min(1f)] float _speed = 30f;
        [SerializeField] TrailRenderer _trail;

        private EnemyShip _ship;
        private int _launchId;
        private bool _isFinal;
        private Action<Bullet> _onDone;

        public void Fire(Vector3 position, EnemyShip ship, bool isFinal, Action<Bullet> onDone)
        {
            transform.position = position;
            transform.up = ship.transform.position - position;
            _trail.Clear();
            _ship = ship;
            _launchId = ship.LaunchId;
            _isFinal = isFinal;
            _onDone = onDone;
        }

        private void Update()
        {
            // The ship may have gone back to the pool, or be flying again with another word.
            if (!_ship.isActiveAndEnabled || _ship.LaunchId != _launchId)
            {
                _onDone(this);
                return;
            }

            var toShip = _ship.transform.position - transform.position;
            float step = _speed * Time.deltaTime;
            if (toShip.magnitude > step)
            {
                transform.up = toShip;
                transform.position += toShip.normalized * step;
                return;
            }

            _ship.TakeHit(_isFinal);
            _onDone(this);
        }
    }
}
