using System;
using UnityEngine;

namespace TypemUp
{
    public class Bullet : MonoBehaviour
    {
        [SerializeField, Min(1f)] float _speed = 30f;
        [SerializeField] TrailRenderer _trail;
        [SerializeField] SpriteRenderer _bolt;
        [SerializeField] SpriteRenderer _glow;

        private ShipSkin _skin;
        private EnemyShip _ship;
        private int _launchId;
        private bool _isFinal;
        private Action<Bullet> _onDone;

        // Pooled bullets keep their look, so the work only happens after a skin change.
        public void Dress(ShipSkin skin)
        {
            if (_skin == skin)
                return;

            _skin = skin;
            _bolt.sprite = skin.Shot;
            _bolt.color = skin.ShotTint;
            _bolt.transform.localScale = new Vector3(skin.ShotScale.x, skin.ShotScale.y, 1f);
            _glow.color = new Color(skin.ShotGlow.r, skin.ShotGlow.g, skin.ShotGlow.b, _glow.color.a);

            var gradient = _trail.colorGradient;
            gradient.SetKeys(new[] { new GradientColorKey(skin.ShotGlow, 0f) }, gradient.alphaKeys);
            _trail.colorGradient = gradient;
        }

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
