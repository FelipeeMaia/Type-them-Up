using UnityEngine;
using UnityEngine.UI;

namespace TypemUp.UI
{
    public class ScreenManager : MonoBehaviour
    {
        [SerializeField] GameManager _gameManager;

        [Header("Screens")]
        [SerializeField] UIScreen _menu;
        [SerializeField] UIScreen _shop;
        [SerializeField] UIScreen _hud;
        [SerializeField] UIScreen _pause;
        [SerializeField] UIScreen _gameOver;
        [SerializeField, Min(0f)] float _gameOverDelay = 1.1f;

        [Header("Buttons")]
        [SerializeField] Button _playButton;
        [SerializeField] Button _pauseButton;
        [SerializeField] Button _resumeButton;
        [SerializeField] Button _retryButton;
        [SerializeField] Button[] _menuButtons;
        [SerializeField] Button[] _shopButtons;

        private void OnEnable()
        {
            _gameManager.OnStateChanged += ShowState;
            _playButton.onClick.AddListener(_gameManager.StartGame);
            _pauseButton.onClick.AddListener(_gameManager.Pause);
            _resumeButton.onClick.AddListener(_gameManager.Resume);
            _retryButton.onClick.AddListener(_gameManager.StartGame);
            foreach (var button in _menuButtons)
                button.onClick.AddListener(_gameManager.ReturnToMenu);
            foreach (var button in _shopButtons)
                button.onClick.AddListener(_gameManager.OpenShop);
        }

        private void OnDisable()
        {
            _gameManager.OnStateChanged -= ShowState;
            _playButton.onClick.RemoveListener(_gameManager.StartGame);
            _pauseButton.onClick.RemoveListener(_gameManager.Pause);
            _resumeButton.onClick.RemoveListener(_gameManager.Resume);
            _retryButton.onClick.RemoveListener(_gameManager.StartGame);
            foreach (var button in _menuButtons)
                button.onClick.RemoveListener(_gameManager.ReturnToMenu);
            foreach (var button in _shopButtons)
                button.onClick.RemoveListener(_gameManager.OpenShop);
        }

        private void ShowState(GameState state)
        {
            _menu.SetVisible(state == GameState.Menu);
            _shop.SetVisible(state == GameState.Shop);
            _hud.SetVisible(state == GameState.Playing || state == GameState.Paused);
            _pause.SetVisible(state == GameState.Paused);
            _gameOver.SetVisible(state == GameState.GameOver, _gameOverDelay);
        }
    }
}
