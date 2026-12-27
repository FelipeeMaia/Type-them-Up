using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Pool;

namespace TypemUp
{
    // Turns every correct letter into a shot at the locked ship.
    public class PlayerShooter : MonoBehaviour
    {
        [SerializeField] PlayerTyping _playerTyping;
        [SerializeField] Bullet _bulletPrefab;
        [SerializeField] Transform _bulletContainer;
        [SerializeField] Transform _body;
        [SerializeField] Transform _recoil;
        [SerializeField] Transform _muzzle;

        [Header("Feel")]
        [SerializeField, Min(0f)] float _turnSpeed = 14f;
        [SerializeField, Min(0f)] float _recoilDistance = 0.14f;
        [SerializeField, Min(0f)] float _recoilTime = 0.12f;

        private ObjectPool<Bullet> _pool;
        private Vector3 _aim = Vector3.up;

        public ShipSkin Skin { get; set; }

        public event Action<Vector3, Vector3> OnShoot;

        private void Awake()
        {
            _pool = new ObjectPool<Bullet>(() => Instantiate(_bulletPrefab, _bulletContainer),
                bullet => bullet.gameObject.SetActive(true), bullet => bullet.gameObject.SetActive(false),
                bullet => Destroy(bullet.gameObject), true, 16);
        }

        private void OnEnable()
        {
            _playerTyping.OnTypingResolved += HandleTyping;
        }

        private void OnDisable()
        {
            _playerTyping.OnTypingResolved -= HandleTyping;
        }

        private void Update()
        {
            var target = _playerTyping.ActiveTarget;
            if (target != null)
                _aim = (target.transform.position - _body.position).normalized;
            else
                _aim = Vector3.Slerp(_aim, Vector3.up, 3f * Time.deltaTime);

            _body.up = Vector3.Slerp(_body.up, _aim, _turnSpeed * Time.deltaTime);
        }

        private void HandleTyping(TypingResult result)
        {
            if (!result.IsCorrect || !result.Target.TryGetComponent(out EnemyShip ship))
                return;

            // Snap to the target so the shot always leaves from the nose.
            _aim = (ship.transform.position - _body.position).normalized;
            _body.up = _aim;

            var bullet = _pool.Get();
            bullet.Dress(Skin);
            bullet.Fire(_muzzle.position, ship, result.CompletedWord, _pool.Release);

            _recoil.DOKill(true);
            _recoil.DOPunchPosition(Vector3.down * _recoilDistance, _recoilTime, 1, 0f).SetLink(gameObject);
            OnShoot?.Invoke(_muzzle.position, _aim);
        }
    }
}
