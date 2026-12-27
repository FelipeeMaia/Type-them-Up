using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Random = UnityEngine.Random;

namespace TypemUp
{
    public class EnemySpawner : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] EnemyShip _enemyPrefab;
        [SerializeField] WordBank _wordBank;
        [SerializeField] Transform _enemyContainer;
        [SerializeField] Transform _player;

        [Header("Waves")]
        [SerializeField, Min(1)] int _firstWaveSize = 6;
        [SerializeField, Min(0)] int _extraPerWave = 2;
        [SerializeField, Min(1)] int _maxWaveSize = 24;
        [SerializeField, Min(2)] int _hardestWave = 12;
        [SerializeField, Min(0f)] float _introTime = 1.6f;
        [SerializeField, Min(0f)] float _breakTime = 0.9f;

        [Header("Difficulty (first wave, hardest wave)")]
        [SerializeField] Vector2 _spawnInterval = new Vector2(2.1f, 0.95f);
        [SerializeField] Vector2 _speed = new Vector2(0.8f, 1.45f);
        [SerializeField] Vector2Int _shortestWord = new Vector2Int(3, 4);
        [SerializeField] Vector2Int _longestWord = new Vector2Int(4, 11);

        [Header("Word length (3 letters, 11 letters)")]
        [SerializeField] Vector2 _speedByLength = new Vector2(1.15f, 0.7f);
        [SerializeField] Vector2 _scaleByLength = new Vector2(0.85f, 1.35f);

        [Header("Spawn area")]
        [SerializeField, Min(0f)] float _halfWidth = 3f;
        [SerializeField] float _ySpawn = 5.6f;
        [SerializeField, Min(1)] int _positionTries = 16;
        [SerializeField, Min(0f)] float _letterWidth = 0.21f;

        [Header("Relief after damage")]
        [SerializeField, Min(0f)] float _pushDistance = 3f;
        [SerializeField, Min(0f)] float _spawnPause = 2f;

        private readonly List<EnemyShip> _ships = new List<EnemyShip>();
        private readonly HashSet<char> _initials = new HashSet<char>();
        private readonly HashSet<char> _nearInitials = new HashSet<char>();
        private readonly HashSet<string> _usedWords = new HashSet<string>();
        private ObjectPool<EnemyShip> _pool;
        private Coroutine _waveRoutine;
        private float _pauseEnd;
        private int _spawned;

        public int Wave { get; private set; }
        public IReadOnlyList<EnemyShip> Ships => _ships;
        public float SpawnY => _ySpawn + SpawnOffset;
        // Scales ship speed and spawn rate together, so the screen stays equally full.
        public float Pace { get; set; } = 1f;
        public float SpawnOffset { get; set; }
        public bool AvoidNeighborInitials { get; set; }

        public event Action<int> OnWaveStarted;
        public event Action<int> OnWaveResumed;
        public event Action<EnemyShip> OnSpawn;
        public event Action<EnemyShip> OnEnemyHit;
        public event Action<EnemyShip> OnEnemyDestroyed;
        public event Action<EnemyShip> OnEnemyReachedPlayer;

        private void Awake()
        {
            _pool = new ObjectPool<EnemyShip>(CreateShip, ship => ship.gameObject.SetActive(true),
                ship => ship.gameObject.SetActive(false), ship => Destroy(ship.gameObject), true, 16);
        }

        public void StartWaves()
        {
            Wave = 0;
            Restart(false);
        }

        // Brings the ships that were still to come in the current wave.
        public void ResumeWaves()
        {
            Restart(_spawned < GetWaveSize(Wave));
        }

        private void Restart(bool resuming)
        {
            StopWaves();
            for (int i = _ships.Count - 1; i >= 0; i--)
                Release(_ships[i]);

            _pauseEnd = 0f;
            _waveRoutine = StartCoroutine(WaveRoutine(resuming));
        }

        public void StopWaves()
        {
            if (_waveRoutine != null)
                StopCoroutine(_waveRoutine);

            _waveRoutine = null;
            foreach (var ship in _ships)
                ship.Leave();
        }

        private int GetWaveSize(int wave)
        {
            return Mathf.Min(_firstWaveSize + _extraPerWave * (wave - 1), _maxWaveSize);
        }

        private IEnumerator WaveRoutine(bool resuming)
        {
            while (true)
            {
                if (resuming)
                {
                    resuming = false;
                    OnWaveResumed?.Invoke(Wave);
                }
                else
                {
                    Wave++;
                    _spawned = 0;
                    OnWaveStarted?.Invoke(Wave);
                }

                yield return new WaitForSeconds(_introTime);

                float difficulty = Mathf.Clamp01((Wave - 1f) / (_hardestWave - 1f));
                int size = GetWaveSize(Wave);
                float interval = Mathf.Lerp(_spawnInterval.x, _spawnInterval.y, difficulty) / Pace;

                while (_spawned < size)
                {
                    _spawned++;
                    Spawn(difficulty);

                    // An empty screen brings the next ship earlier, so fast typists never wait.
                    float time = 0f;
                    while (Time.time < _pauseEnd || (time < interval && _ships.Count > 0))
                    {
                        if (Time.time >= _pauseEnd)
                            time += Time.deltaTime;
                        yield return null;
                    }
                }

                while (_ships.Count > 0)
                    yield return null;

                yield return new WaitForSeconds(_breakTime);
            }
        }

        private void Spawn(float difficulty)
        {
            int min = Mathf.RoundToInt(Mathf.Lerp(_shortestWord.x, _shortestWord.y, difficulty));
            int max = Mathf.RoundToInt(Mathf.Lerp(_longestWord.x, _longestWord.y, difficulty));

            _initials.Clear();
            foreach (var active in _ships)
            {
                if (active.Target.IsAlive)
                    _initials.Add(active.Target.RemainingLetters[0]);
            }

            if (!TryPickWord(min, max, out var word))
            {
                Debug.LogError("No valid words in the configured length range.", this);
                return;
            }

            float length = WordBank.GetLengthRatio(word.Length);
            float speed = Mathf.Lerp(_speed.x, _speed.y, difficulty) * Mathf.Lerp(_speedByLength.x, _speedByLength.y, length) * Pace;
            float scale = Mathf.Lerp(_scaleByLength.x, _scaleByLength.y, length);

            var ship = _pool.Get();
            _ships.Add(ship);
            ship.Launch(word, _player, new Vector2(PickX(word), SpawnY), speed, scale);
            OnSpawn?.Invoke(ship);
        }

        // Used words are kept between games, so a retry also brings new ones.
        private bool TryPickWord(int min, int max, out string word)
        {
            if (AvoidNeighborInitials && TryPickSpacedWord(min, max, out word))
                return true;

            if (!_wordBank.TryGetRandomWord(min, max, _initials, _usedWords, out word))
            {
                _usedWords.Clear();
                if (!_wordBank.TryGetRandomWord(min, max, _initials, null, out word) &&
                    !_wordBank.TryGetRandomWord(min, max, null, null, out word))
                    return false;
            }

            _usedWords.Add(word);
            return true;
        }

        // On a touch keyboard, two ships starting with keys side by side are easy to mix up.
        private bool TryPickSpacedWord(int min, int max, out string word)
        {
            _nearInitials.Clear();
            _nearInitials.UnionWith(_initials);
            foreach (var row in KeyboardLayout.Rows)
            {
                foreach (char letter in row)
                {
                    foreach (char initial in _initials)
                    {
                        if (KeyboardLayout.AreNeighbors(letter, initial))
                            _nearInitials.Add(letter);
                    }
                }
            }

            if (!_wordBank.TryGetRandomWord(min, max, _nearInitials, _usedWords, out word))
                return false;

            _usedWords.Add(word);
            return true;
        }

        // Tries random places and keeps the one where the new word has the most room.
        private float PickX(string word)
        {
            const float enoughRoom = 0.5f;
            float halfWord = word.Length * _letterWidth * 0.5f;
            float bestX = 0f;
            float bestRoom = float.MinValue;

            for (int i = 0; i < _positionTries && bestRoom < enoughRoom; i++)
            {
                float x = Random.Range(-_halfWidth, _halfWidth);
                float room = enoughRoom;
                foreach (var ship in _ships)
                {
                    var other = ship.Label;
                    var distance = other.Anchor - new Vector2(x, SpawnY);
                    float side = Mathf.Abs(distance.x) - halfWord - other.HalfSize.x;
                    float below = -distance.y - other.HalfSize.y * 4f;
                    room = Mathf.Min(room, Mathf.Max(side, below));
                }

                if (room <= bestRoom)
                    continue;

                bestX = x;
                bestRoom = room;
            }

            return bestX;
        }

        // A hit pushes everyone back by the same distance, so the ships keep their spacing.
        private void GiveRelief()
        {
            foreach (var ship in _ships)
                ship.Push(_pushDistance);

            _pauseEnd = Time.time + _spawnPause;
        }
        private EnemyShip CreateShip()
        {
            var ship = Instantiate(_enemyPrefab, _enemyContainer);
            ship.OnHit += enemy => OnEnemyHit?.Invoke(enemy);
            ship.OnDestroyed += enemy =>
            {
                OnEnemyDestroyed?.Invoke(enemy);
                Release(enemy);
            };
            ship.OnReachedPlayer += enemy =>
            {
                OnEnemyReachedPlayer?.Invoke(enemy);
                Release(enemy);
                GiveRelief();
            };
            ship.OnLeft += Release;
            return ship;
        }

        private void Release(EnemyShip ship)
        {
            if (_ships.Remove(ship))
                _pool.Release(ship);
        }
    }
}
