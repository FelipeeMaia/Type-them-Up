using TMPro;
using UnityEngine;

namespace TypemUp.UI
{
    // Turns the phone version on: keyboard at the bottom, playfield above it and a slower pace.
    // On a computer it only hides the keyboard, so the original game stays the same.
    public class MobileControls : MonoBehaviour
    {
        public const string PreviewKey = "TypemUp.MobilePreview";

        [Header("Game")]
        [SerializeField] GameManager _gameManager;
        [SerializeField] EnemySpawner _enemySpawner;
        [SerializeField] ScoreManager _scoreManager;
        [SerializeField] PlayfieldCamera _playfieldCamera;
        [SerializeField] SpriteRenderer _background;

        [Header("UI")]
        [SerializeField] RectTransform _canvas;
        [SerializeField] UIScreen _keyboard;
        [SerializeField] RectTransform _keyboardContent;
        [SerializeField] RectTransform _hud;
        [SerializeField] RectTransform _soundColumn;
        [Tooltip("Centered on the playfield instead of the whole screen, clear of the player ship.")]
        [SerializeField] RectTransform[] _playfieldPanels;
        [SerializeField] GameObject[] _desktopOnly;
        [SerializeField] TMP_Text[] _shortcutLabels;

        [Header("Layout (canvas units)")]
        [SerializeField, Min(0f)] float _playfieldHeight = 800f;
        [SerializeField] Vector2 _keyboardHeight = new Vector2(330f, 430f);

        [Header("Pace")]
        [Tooltip("1 keeps the computer speed. Lower values slow the ships and space them out.")]
        [SerializeField, Range(0.3f, 1f)] float _pace = 0.65f;

        private Vector2 _lastCanvasSize;
        private Rect _lastSafeArea;
        private float keyboardTop;
        private float safeBottom;

        private static bool IsMobile
        {
            get
            {
#if UNITY_EDITOR
                if (UnityEditor.EditorPrefs.GetBool(PreviewKey, false))
                    return true;
#endif
                return Application.isMobilePlatform;
            }
        }

        private void Awake()
        {
            if (!IsMobile)
            {
                _keyboard.gameObject.SetActive(false);
                enabled = false;
                return;
            }

#if !UNITY_WEBGL
            Application.targetFrameRate = 60;
#endif
            _enemySpawner.Pace = _pace;
            _enemySpawner.AvoidNeighborInitials = true;
            _scoreManager.UseMobileRecord();

            foreach (var item in _desktopOnly)
                item.SetActive(false);

            // Button labels end with the keyboard shortcut in a smaller size.
            foreach (var label in _shortcutLabels)
            {
                int shortcut = label.text.IndexOf("<size");
                if (shortcut > 0)
                    label.text = label.text.Substring(0, shortcut).TrimEnd();
            }
        }

        private void OnEnable()
        {
            _gameManager.OnStateChanged += ShowState;
        }

        private void OnDisable()
        {
            _gameManager.OnStateChanged -= ShowState;
        }

        private void Update()
        {
            if (_canvas.rect.size != _lastCanvasSize || Screen.safeArea != _lastSafeArea)
                UpdateLayout();
        }

        private void ShowState(GameState state)
        {
            UpdateLayout();
            bool isPlaying = state == GameState.Playing || state == GameState.Paused;
            _keyboard.SetVisible(isPlaying);
            _soundColumn.anchoredPosition = new Vector2(_soundColumn.anchoredPosition.x, isPlaying ? keyboardTop : safeBottom);
        }

        private void UpdateLayout()
        {
            _lastCanvasSize = _canvas.rect.size;
            _lastSafeArea = Screen.safeArea;

            float height = _lastCanvasSize.y;
            float unitsPerPixel = height / Screen.height;
            float safeTop = (Screen.height - _lastSafeArea.yMax) * unitsPerPixel;
            safeBottom = _lastSafeArea.yMin * unitsPerPixel;

            float keys = Mathf.Clamp(height - safeTop - safeBottom - _playfieldHeight, _keyboardHeight.x, _keyboardHeight.y);
            keyboardTop = keys + safeBottom;

            var keyboard = (RectTransform)_keyboard.transform;
            keyboard.offsetMin = new Vector2(keyboard.offsetMin.x, 0f);
            keyboard.offsetMax = new Vector2(keyboard.offsetMax.x, keyboardTop);
            _keyboardContent.offsetMin = new Vector2(_keyboardContent.offsetMin.x, safeBottom);
            _hud.offsetMin = new Vector2(_hud.offsetMin.x, keyboardTop);

            foreach (var panel in _playfieldPanels)
                panel.anchoredPosition = new Vector2(panel.anchoredPosition.x, (keyboardTop - safeTop) * 0.5f);

            _playfieldCamera.SetInsets(keyboardTop / height, safeTop / height);
            _enemySpawner.SpawnOffset = _playfieldCamera.TopInsetHeight;
            CoverView();
        }

        private void CoverView()
        {
            const float shakeMargin = 1.5f;
            float spriteHeight = _background.sprite.bounds.size.y;
            float viewHeight = _playfieldCamera.ViewSize * 2f + shakeMargin;

            var background = _background.transform;
            var scale = background.localScale;
            scale.y = Mathf.Max(scale.y, viewHeight / spriteHeight);
            background.localScale = scale;
            background.position = new Vector3(background.position.x, _playfieldCamera.OffsetY, background.position.z);
        }
    }
}
