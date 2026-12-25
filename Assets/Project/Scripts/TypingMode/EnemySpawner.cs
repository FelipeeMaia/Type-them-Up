using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace TypemUp.TypingMode
{
    public class EnemySpawner : MonoBehaviour
    {
        [Header("Prefabs")]
        [SerializeField] EnemyTarget _enemyPrefab;
        [SerializeField] EnemyUI _uiPrefab;

        [Header("Configs")]
        [SerializeField] WordBank _wordBank;
        [SerializeField] float[] _rowsPositions;
        [SerializeField] float _ySpawn = 3.87f;
        [SerializeField, Min(0.01f)] float _spawnInterval = 1f;
        [SerializeField, Min(1)] int _minLetters = 3;
        [SerializeField, Min(1)] int _maxLetters = 6;

        [Header("Containers")]
        [SerializeField] Transform _enemyContainer;
        [SerializeField] Transform _uiContainer;

        private readonly Dictionary<int, EnemyTarget> _occupiedRows = new Dictionary<int, EnemyTarget>();
        private readonly List<int> _freeRows = new List<int>();
        private Coroutine _spawnRoutine;

        public event Action<EnemyTarget, int> OnSpawn;

        public void StartSpawning()
        {
            if (_spawnRoutine != null || !isActiveAndEnabled)
                return;

            if (_enemyPrefab == null || _uiPrefab == null || _wordBank == null ||
                _enemyContainer == null || _uiContainer == null ||
                _rowsPositions == null || _rowsPositions.Length == 0)
            {
                Debug.LogError("EnemySpawner is missing required references or rows.", this);
                return;
            }

            if (!_wordBank.TryGetRandomWord(_minLetters, _maxLetters, out _))
            {
                Debug.LogError("No valid words in the configured length range.", this);
                return;
            }

            _spawnRoutine = StartCoroutine(SpawnRoutine());
        }

        public void StopSpawning()
        {
            if (_spawnRoutine == null)
                return;

            StopCoroutine(_spawnRoutine);
            _spawnRoutine = null;
        }

        private IEnumerator SpawnRoutine()
        {
            while (true)
            {
                Spawn();
                yield return new WaitForSeconds(Mathf.Max(0.01f, _spawnInterval));
            }
        }

        private void Spawn()
        {
            _freeRows.Clear();
            for (int row = 0; row < _rowsPositions.Length; row++)
            {
                if (!_occupiedRows.TryGetValue(row, out var target) || target == null || !target.IsAlive)
                    _freeRows.Add(row);
            }

            if (_freeRows.Count == 0 || !_wordBank.TryGetRandomWord(_minLetters, _maxLetters, out var word))
                return;

            int freeRow = _freeRows[Random.Range(0, _freeRows.Count)];
            var position = new Vector2(_rowsPositions[freeRow], _ySpawn);

            var enemy = Instantiate(_enemyPrefab, position, Quaternion.identity, _enemyContainer);
            enemy.SetUp(word);
            var ui = Instantiate(_uiPrefab, _uiContainer);
            ui.SetUp(enemy);

            _occupiedRows[freeRow] = enemy;
            OnSpawn?.Invoke(enemy, freeRow);
        }

        private void OnDisable()
        {
            StopSpawning();
        }
    }
}
