using System;
using DG.Tweening;
using UnityEngine;

namespace TypemUp
{
    [RequireComponent(typeof(EnemyTarget))]
    public class EnemyShip : MonoBehaviour
    {
        private enum Phase { Attacking, Leaving, Gone }

        [SerializeField] Transform _pivot;
        [SerializeField] Transform _body;
        [SerializeField] SpriteRenderer _flash;
        [SerializeField] EnemyLabel _label;

        [Header("Movement")]
        [SerializeField, Min(0f)] float _reachDistance = 0.75f;
        [SerializeField, Range(0f, 1f)] float _defeatedSpeed = 0.35f;
        [SerializeField, Min(0f)] float _knockback = 0.13f;
        [SerializeField, Min(0f)] float _flashFade = 7f;
        [SerializeField, Min(0.1f)] float _pushSharpness = 7f;
        [SerializeField] float _exitY = -6.5f;

        private Transform _player;
        private Vector2 _direction;
        private float _speed;
        private float _pushLeft;
        private Phase _phase = Phase.Gone;

        public event Action<EnemyShip> OnHit;
        public event Action<EnemyShip> OnDestroyed;
        public event Action<EnemyShip> OnReachedPlayer;
        public event Action<EnemyShip> OnLeft;

        public EnemyTarget Target { get; private set; }
        public EnemyLabel Label => _label;
        public int LaunchId { get; private set; }

        private void Awake()
        {
            Target = GetComponent<EnemyTarget>();
        }

        public void Launch(string word, Transform player, Vector2 position, float speed, float scale)
        {
            LaunchId++;
            _player = player;
            _speed = speed;
            _pushLeft = 0f;
            _phase = Phase.Attacking;
            transform.position = position;
            _pivot.localScale = Vector3.one * scale;
            _body.DOKill();
            _body.localScale = Vector3.one;
            SetFlash(0f);
            Aim();
            Target.SetUp(word);
        }

        // Called when the round ends: the ship ignores the player and flies away.
        public void Leave()
        {
            if (_phase != Phase.Attacking)
                return;

            _phase = Phase.Leaving;
            _direction = Vector2.down;
            Target.Clear();
        }

        // Sends the ship back along its path: a strong start that eases out.
        public void Push(float distance)
        {
            if (_phase == Phase.Attacking)
                _pushLeft += distance;
        }

        public void TakeHit(bool isFinal)
        {
            if (_phase == Phase.Gone)
                return;

            if (isFinal)
            {
                _phase = Phase.Gone;
                OnDestroyed?.Invoke(this);
                return;
            }

            SetFlash(1f);
            transform.position -= (Vector3)(_direction * _knockback);
            _body.DOKill(true);
            _body.DOPunchScale(new Vector3(0.25f, -0.2f), 0.16f, 8).SetLink(gameObject);
            OnHit?.Invoke(this);
        }

        private void Update()
        {
            if (_flash.color.a > 0f)
                SetFlash(_flash.color.a - _flashFade * Time.deltaTime);

            if (_phase == Phase.Attacking)
            {
                Aim();
                float speed = Target.IsAlive ? _speed : _speed * _defeatedSpeed;
                float push = _pushLeft * (1f - Mathf.Exp(-_pushSharpness * Time.deltaTime));
                _pushLeft -= push;
                transform.position += (Vector3)(_direction * (speed * Time.deltaTime - push));

                if (Target.IsAlive && Vector2.Distance(transform.position, _player.position) <= _reachDistance)
                {
                    _phase = Phase.Gone;
                    Target.Clear();
                    OnReachedPlayer?.Invoke(this);
                }
            }
            else if (_phase == Phase.Leaving)
            {
                _speed += 9f * Time.deltaTime;
                transform.position += (Vector3)(_direction * (_speed * Time.deltaTime));
                _body.up = Vector3.Slerp(_body.up, -_direction, 6f * Time.deltaTime);

                if (transform.position.y < _exitY)
                {
                    _phase = Phase.Gone;
                    OnLeft?.Invoke(this);
                }
            }
        }

        private void Aim()
        {
            _direction = ((Vector2)(_player.position - transform.position)).normalized;
            _body.up = -_direction;
        }

        private void SetFlash(float alpha)
        {
            var color = _flash.color;
            color.a = Mathf.Clamp01(alpha);
            _flash.color = color;
        }
    }
}
