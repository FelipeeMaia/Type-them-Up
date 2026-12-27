using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TypemUp
{
    public enum GameState { Menu, Shop, Playing, Paused, GameOver }

    public class GameManager : MonoBehaviour
    {
        [SerializeField] PlayerTyping _playerTyping;
        [SerializeField] PlayerHealth _playerHealth;
        [SerializeField] EnemySpawner _enemySpawner;
        [SerializeField] ScoreManager _scoreManager;
        [SerializeField] TimeController _time;
        [SerializeField, Min(0f)] float _gameOverInputDelay = 1.4f;
        [SerializeField, Min(1)] int _continueLives = 1;

        private float _stateTime;

        public GameState State { get; private set; }
        public bool IsNewRecord { get; private set; }
        public bool HasContinued { get; private set; }
        public bool CanContinue => State == GameState.GameOver && !HasContinued;

        public event Action<GameState> OnStateChanged;

        private void OnEnable()
        {
            _enemySpawner.OnSpawn += RegisterTarget;
            _playerHealth.OnDied += EndGame;
        }

        private void OnDisable()
        {
            _enemySpawner.OnSpawn -= RegisterTarget;
            _playerHealth.OnDied -= EndGame;
        }

        // Start runs after every OnEnable, so every listener is ready here.
        private void Start()
        {
            SetState(GameState.Menu);
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            bool confirm = keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame;
            bool back = keyboard.backspaceKey.wasPressedThisFrame;
            bool escape = keyboard.escapeKey.wasPressedThisFrame;

            switch (State)
            {
                case GameState.Menu when confirm:
                    StartGame();
                    break;
                case GameState.Shop when back || escape:
                    ReturnToMenu();
                    break;
                case GameState.Playing when confirm || escape:
                    Pause();
                    break;
                case GameState.Paused when confirm || escape:
                    Resume();
                    break;
                case GameState.Paused when back:
                    ReturnToMenu();
                    break;
                case GameState.GameOver when Time.unscaledTime - _stateTime > _gameOverInputDelay:
                    if (confirm)
                        StartGame();
                    else if (back)
                        ReturnToMenu();
                    break;
            }
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
                Pause();
        }

        public void StartGame()
        {
            IsNewRecord = false;
            HasContinued = false;
            _playerTyping.ResetTargets();
            _scoreManager.ResetScore();
            _playerHealth.ResetLives();
            SetState(GameState.Playing);
            _enemySpawner.StartWaves();
        }

        // Goes on from the wave where the run ended, with the same score. Only once per run.
        public void ContinueGame()
        {
            if (!CanContinue)
                return;

            HasContinued = true;
            _playerTyping.ResetTargets();
            _playerHealth.Revive(_continueLives);
            SetState(GameState.Playing);
            _enemySpawner.ResumeWaves();
        }

        public void OpenShop()
        {
            if (State == GameState.Menu || State == GameState.GameOver)
                SetState(GameState.Shop);
        }

        public void Pause()
        {
            if (State == GameState.Playing)
                SetState(GameState.Paused);
        }

        public void Resume()
        {
            if (State == GameState.Paused)
                SetState(GameState.Playing);
        }

        public void ReturnToMenu()
        {
            _enemySpawner.StopWaves();
            _playerTyping.ResetTargets();
            SetState(GameState.Menu);
        }

        private void EndGame()
        {
            // A continued run may already have beaten the record in its first part.
            IsNewRecord |= _scoreManager.TrySaveBestScore();
            _enemySpawner.StopWaves();
            _playerTyping.ResetTargets();
            SetState(GameState.GameOver);
        }

        private void RegisterTarget(EnemyShip ship)
        {
            _playerTyping.RegisterTarget(ship.Target);
        }

        private void SetState(GameState state)
        {
            State = state;
            _stateTime = Time.unscaledTime;
            _playerTyping.enabled = state == GameState.Playing;
            _time.SetPaused(state == GameState.Paused);
            OnStateChanged?.Invoke(state);
        }
    }
}
