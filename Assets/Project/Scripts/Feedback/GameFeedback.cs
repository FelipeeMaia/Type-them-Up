using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace TypemUp.Feedback
{
    // Listens to the game and answers with shake, hit stop, particles, flashes and sound.
    public class GameFeedback : MonoBehaviour
    {
        [Header("Game")]
        [SerializeField] GameManager _gameManager;
        [SerializeField] EnemySpawner _enemySpawner;
        [SerializeField] PlayerTyping _playerTyping;
        [SerializeField] PlayerShooter _playerShooter;
        [SerializeField] ShipAppearance _playerAppearance;
        [SerializeField] PlayerHealth _playerHealth;
        [SerializeField] ScoreManager _scoreManager;

        [Header("Output")]
        [SerializeField] AudioManager _audio;
        [SerializeField] CameraShake _shake;
        [SerializeField] TimeController _time;
        [SerializeField] Image _damageEdge;
        [SerializeField] SpriteRenderer _playerFlash;
        [SerializeField] Transform _playerVisual;

        [Header("Particles")]
        [SerializeField] ParticleSystem _explosion;
        [SerializeField] ParticleSystem _shards;
        [SerializeField] ParticleSystem _sparks;
        [SerializeField] ParticleSystem _ring;
        [SerializeField] ParticleSystem _glow;
        [SerializeField] ParticleSystem _squares;
        [SerializeField] ParticleSystemRenderer _debris;

        [Header("Colors")]
        [SerializeField] Color _enemyColor = Color.red;
        [SerializeField] Color _comboColor = Color.yellow;

        [Header("Strength")]
        [SerializeField, Range(0f, 1f)] float _shotShake = 0.06f;
        [SerializeField, Range(0f, 1f)] float _errorShake = 0.2f;
        [SerializeField] Vector2 _defeatShake = new Vector2(0.4f, 0.65f);
        [SerializeField] Vector2 _defeatFreeze = new Vector2(0.035f, 0.08f);
        [SerializeField, Range(0f, 1f)] float _damageShake = 0.85f;
        [SerializeField, Min(0f)] float _damageFreeze = 0.12f;
        [SerializeField, Min(0f)] float _shockwaveSize = 9f;
        [SerializeField, Min(0)] int _debrisCount = 16;

        [Header("Background squares per second")]
        [SerializeField, Min(0f)] float _quietSquares = 0.7f;
        [SerializeField, Min(0f)] float _endSquares = 14f;

        private Color PlayerColor => _playerAppearance.Skin.Color;

        private void OnEnable()
        {
            _gameManager.OnStateChanged += HandleState;
            _enemySpawner.OnWaveStarted += HandleWave;
            _enemySpawner.OnWaveResumed += HandleWave;
            _enemySpawner.OnEnemyHit += HandleEnemyHit;
            _enemySpawner.OnEnemyDestroyed += HandleEnemyDestroyed;
            _playerTyping.OnTargetLocked += HandleLock;
            _playerTyping.OnTypingResolved += HandleTyping;
            _playerShooter.OnShoot += HandleShoot;
            _playerHealth.OnDamaged += HandleDamage;
            _playerHealth.OnDied += HandleDeath;
            _scoreManager.OnMultiplierUp += HandleMultiplier;
        }

        private void OnDisable()
        {
            _gameManager.OnStateChanged -= HandleState;
            _enemySpawner.OnWaveStarted -= HandleWave;
            _enemySpawner.OnWaveResumed -= HandleWave;
            _enemySpawner.OnEnemyHit -= HandleEnemyHit;
            _enemySpawner.OnEnemyDestroyed -= HandleEnemyDestroyed;
            _playerTyping.OnTargetLocked -= HandleLock;
            _playerTyping.OnTypingResolved -= HandleTyping;
            _playerShooter.OnShoot -= HandleShoot;
            _playerHealth.OnDamaged -= HandleDamage;
            _playerHealth.OnDied -= HandleDeath;
            _scoreManager.OnMultiplierUp -= HandleMultiplier;
        }

        private void HandleState(GameState state)
        {
            _audio.SetMusicIntensity(state == GameState.Playing ? 1f : state == GameState.Paused ? 0.25f : 0.55f);

            var emission = _squares.emission;
            emission.rateOverTime = state == GameState.GameOver ? _endSquares : _quietSquares;

            if (state == GameState.GameOver)
            {
                _audio.SetMusicPitch(0.7f, 1.2f);
                return;
            }

            _audio.SetMusicPitch(1f, 0.3f);
            if (state == GameState.Shop)
            {
                // The shop shows its own ship, and this one would leak through the backdrop.
                _playerVisual.gameObject.SetActive(false);
                return;
            }

            if (!_playerVisual.gameObject.activeSelf)
            {
                _playerVisual.gameObject.SetActive(true);
                _playerVisual.DOKill(true);
                _playerVisual.DOScale(0f, 0.35f).From().SetEase(Ease.OutBack).SetLink(gameObject);
            }
        }

        private void HandleWave(int wave)
        {
            _audio.Play(wave == 1 ? Sfx.Start : Sfx.Wave);
        }

        private void HandleLock(EnemyTarget target)
        {
            _audio.Play(Sfx.Lock);
            Emit(_ring, target.transform.position, _comboColor, 1, 0.55f);
        }

        private void HandleTyping(TypingResult result)
        {
            if (result.IsCorrect)
                return;

            _audio.Play(Sfx.Error);
            _shake.Add(_errorShake);
            _playerVisual.DOKill(true);
            _playerVisual.DOPunchPosition(Vector3.right * 0.16f, 0.22f, 18).SetLink(gameObject);
        }

        private void HandleShoot(Vector3 position, Vector3 direction)
        {
            // Pitch climbs with the combo, so a clean streak can be heard.
            _audio.Play(Sfx.Shot, 1f + Mathf.Min(_scoreManager.Combo, 80) * 0.004f);
            _shake.Add(_shotShake);
            Emit(_glow, position, PlayerColor, 1, 0.7f);
        }

        private void HandleEnemyHit(EnemyShip ship)
        {
            _audio.Play(Sfx.Hit);
            Emit(_sparks, ship.transform.position, _enemyColor, 7);
        }

        private void HandleEnemyDestroyed(EnemyShip ship)
        {
            float size = WordBank.GetLengthRatio(ship.Target.OriginalWordLength);
            _audio.Play(Sfx.Explosion, Mathf.Lerp(1.15f, 0.75f, size));
            _shake.Add(Mathf.Lerp(_defeatShake.x, _defeatShake.y, size));
            _time.Freeze(Mathf.Lerp(_defeatFreeze.x, _defeatFreeze.y, size));
            Explode(ship.transform.position, _enemyColor, Mathf.Lerp(1f, 1.7f, size));
        }

        private void HandleDamage(EnemyShip ship)
        {
            _audio.Play(Sfx.Damage);
            _shake.Add(_damageShake);
            _time.Freeze(_damageFreeze);
            Explode(ship.transform.position, _enemyColor, 1.2f);
            Emit(_ring, _playerVisual.position, PlayerColor, 1, _shockwaveSize);
            _damageEdge.DOKill();
            _damageEdge.DOFade(0f, 0.7f).From(0.5f).SetEase(Ease.OutQuad).SetLink(gameObject);
            _playerFlash.DOKill();
            _playerFlash.DOFade(0f, 0.45f).From(1f).SetEase(Ease.OutQuad).SetLink(gameObject);
        }

        private void HandleDeath()
        {
            _playerVisual.DOKill(true);
            _playerVisual.gameObject.SetActive(false);
            Explode(_playerVisual.position, PlayerColor, 2.2f);
            ThrowDebris(_playerVisual.position);
            _time.Freeze(_damageFreeze * 2f);
            _audio.Play(Sfx.Explosion, 0.6f);
            _audio.Play(Sfx.GameOver);
        }

        private void ThrowDebris(Vector3 position)
        {
            var piece = _playerAppearance.Skin.Debris;
            if (piece == null)
                return;

            _debris.material.mainTexture = piece.texture;
            Emit(_debris.GetComponent<ParticleSystem>(), position, Color.white, _debrisCount);
        }

        private void HandleMultiplier(int multiplier)
        {
            _audio.Play(Sfx.Combo, 1f + (multiplier - 2) * 0.12f);
            Emit(_ring, _playerVisual.position, _comboColor, 1, 1.3f);
        }

        private void Explode(Vector3 position, Color color, float size)
        {
            Emit(_glow, position, color, 1, 2.6f * size);
            Emit(_ring, position, Color.white, 1, 1.6f * size);
            Emit(_explosion, position, color, Mathf.RoundToInt(22 * size));
            Emit(_shards, position, color, Mathf.RoundToInt(9 * size));
        }

        // Every effect shares one particle system, so nothing is created during play.
        private static void Emit(ParticleSystem system, Vector3 position, Color color, int count, float size = 0f)
        {
            var parameters = new ParticleSystem.EmitParams { position = position, startColor = color, applyShapeToPosition = true };
            if (size > 0f)
                parameters.startSize = size;

            system.Emit(parameters, count);
        }
    }
}
