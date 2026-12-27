using System;
using UnityEngine;

namespace TypemUp
{
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] EnemySpawner _enemySpawner;
        [SerializeField, Min(1)] int _maxLives = 3;

        public int Lives { get; private set; }
        public int MaxLives => _maxLives;

        public event Action<int> OnLivesChanged;
        public event Action<EnemyShip> OnDamaged;
        public event Action OnDied;

        private void OnEnable()
        {
            _enemySpawner.OnEnemyReachedPlayer += TakeDamage;
        }

        private void OnDisable()
        {
            _enemySpawner.OnEnemyReachedPlayer -= TakeDamage;
        }

        public void ResetLives()
        {
            Revive(_maxLives);
        }

        public void Revive(int lives)
        {
            Lives = Mathf.Min(lives, _maxLives);
            OnLivesChanged?.Invoke(Lives);
        }

        private void TakeDamage(EnemyShip ship)
        {
            if (Lives <= 0)
                return;

            Lives--;
            OnLivesChanged?.Invoke(Lives);
            OnDamaged?.Invoke(ship);

            if (Lives == 0)
                OnDied?.Invoke();
        }
    }
}
