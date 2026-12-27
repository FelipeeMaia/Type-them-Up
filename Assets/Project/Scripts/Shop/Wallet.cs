using System;
using UnityEngine;

namespace TypemUp
{
    // Coins come from words and waves, not from the score: the combo would make prices meaningless.
    public class Wallet : MonoBehaviour
    {
        private const string CoinsKey = "TypemUp.Coins";

        [SerializeField] GameManager _gameManager;
        [SerializeField] ScoreManager _scoreManager;
        [SerializeField] EnemySpawner _enemySpawner;

        [Header("Rewards")]
        [SerializeField, Min(0)] int _coinsPerWord = 1;
        [Tooltip("Multiplied by the number of the wave that was cleared.")]
        [SerializeField, Min(0)] int _coinsPerWave = 1;

        public int Coins { get; private set; }
        public int RunCoins { get; private set; }

        public event Action<int> OnCoinsChanged;

        private void Awake()
        {
            Coins = PlayerPrefs.GetInt(CoinsKey, 0);
        }

        private void OnEnable()
        {
            _gameManager.OnStateChanged += HandleState;
            _scoreManager.OnWordScored += HandleWord;
            _enemySpawner.OnWaveStarted += HandleWave;
        }

        private void OnDisable()
        {
            _gameManager.OnStateChanged -= HandleState;
            _scoreManager.OnWordScored -= HandleWord;
            _enemySpawner.OnWaveStarted -= HandleWave;
        }

        public bool TrySpend(int amount)
        {
            if (amount > Coins)
                return false;

            SetCoins(Coins - amount);
            return true;
        }

        private void HandleState(GameState state)
        {
            // Writing to disk is slow on phones, so it waits for a break in the action.
            if (state != GameState.Playing)
                PlayerPrefs.Save();
        }

        private void HandleWord(EnemyTarget target, int points)
        {
            Earn(_coinsPerWord);
        }

        private void HandleWave(int wave)
        {
            if (wave == 1)
                RunCoins = 0;
            else
                Earn(_coinsPerWave * (wave - 1));
        }

        private void Earn(int amount)
        {
            RunCoins += amount;
            SetCoins(Coins + amount);
        }

        private void SetCoins(int value)
        {
            Coins = value;
            PlayerPrefs.SetInt(CoinsKey, Coins);
            OnCoinsChanged?.Invoke(Coins);
        }
    }
}
