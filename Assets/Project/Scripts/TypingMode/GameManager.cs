using UnityEngine;

namespace TypemUp.TypingMode
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] PlayerTyping _playerTyping;
        [SerializeField] EnemySpawner _enemySpawner;

        private void OnEnable()
        {
            _enemySpawner.OnSpawn += RegisterTarget;
        }

        // Start runs after every OnEnable, so the spawner is already active here.
        private void Start()
        {
            _enemySpawner.StartSpawning();
        }

        private void OnDisable()
        {
            _enemySpawner.OnSpawn -= RegisterTarget;
            _enemySpawner.StopSpawning();
        }

        private void RegisterTarget(EnemyTarget target, int row)
        {
            _playerTyping.RegisterTarget(target);
        }
    }
}
