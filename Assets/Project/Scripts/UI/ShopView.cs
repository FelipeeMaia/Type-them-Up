using DG.Tweening;
using TMPro;
using TypemUp.Feedback;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TypemUp.UI
{
    public class ShopView : MonoBehaviour
    {
        [SerializeField] GameManager _gameManager;
        [SerializeField] Wallet _wallet;
        [SerializeField] SkinCollection _skins;
        [SerializeField] AudioManager _audio;
        [SerializeField] TMP_Text _coinsText;

        [Header("Preview")]
        [SerializeField] Image _ship;
        [SerializeField] Image _glow;
        [SerializeField] Image _shot;
        [SerializeField] Image _shotGlow;
        [SerializeField] TMP_Text _nameText;
        [SerializeField, Min(0f)] float _shotDistance = 190f;
        [SerializeField, Min(0.1f)] float _shotTime = 0.4f;
        [SerializeField, Min(0f)] float _shotInterval = 0.7f;

        [Header("Skins")]
        [Tooltip("Copied once per skin, so new skins need no scene work.")]
        [SerializeField] SkinTile _tileTemplate;

        [Header("Action")]
        [SerializeField] Button _actionButton;
        [SerializeField] TMP_Text _actionText;
        [SerializeField] Color _actionLabel = Color.black;
        [SerializeField] Color _disabledLabel = Color.white;

        private SkinTile[] _tiles;
        private Vector2 _shotStart;
        private int _selected;

        private void Awake()
        {
            _shotStart = _shot.rectTransform.anchoredPosition;
            _tiles = new SkinTile[_skins.Skins.Count];
            for (int i = 0; i < _tiles.Length; i++)
            {
                int index = i;
                _tiles[i] = Instantiate(_tileTemplate, _tileTemplate.transform.parent);
                _tiles[i].name = $"[Button] - {_skins.Skins[i].DisplayName}";
                _tiles[i].SetUp(_skins.Skins[i], () => Select(index));
            }

            _tileTemplate.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            _gameManager.OnStateChanged += HandleState;
            _actionButton.onClick.AddListener(BuyOrEquip);
        }

        private void OnDisable()
        {
            _gameManager.OnStateChanged -= HandleState;
            _actionButton.onClick.RemoveListener(BuyOrEquip);
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null || _gameManager.State != GameState.Shop)
                return;

            if (keyboard.rightArrowKey.wasPressedThisFrame)
                Select((_selected + 1) % _tiles.Length);
            else if (keyboard.leftArrowKey.wasPressedThisFrame)
                Select((_selected + _tiles.Length - 1) % _tiles.Length);
            else if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
                BuyOrEquip();
        }

        private void HandleState(GameState state)
        {
            DOTween.Kill(this);
            if (state != GameState.Shop)
                return;

            for (int i = 0; i < _tiles.Length; i++)
            {
                if (_skins.Skins[i] == _skins.Equipped)
                    Select(i);
            }
        }

        private void Select(int index)
        {
            _selected = index;
            var skin = _skins.Skins[index];

            _ship.sprite = skin.Ship;
            _shot.sprite = skin.Shot;
            _shot.color = skin.ShotTint;
            _shot.rectTransform.localScale = new Vector3(skin.ShotScale.x * skin.Shot.rect.width / skin.Shot.rect.height, skin.ShotScale.y, 1f);
            _glow.color = new Color(skin.Color.r, skin.Color.g, skin.Color.b, _glow.color.a);
            _shotGlow.color = new Color(skin.ShotGlow.r, skin.ShotGlow.g, skin.ShotGlow.b, _shotGlow.color.a);
            _nameText.SetText(skin.DisplayName);

            Refresh();
            PlayPreview();
        }

        private void Refresh()
        {
            var skin = _skins.Skins[_selected];
            for (int i = 0; i < _tiles.Length; i++)
            {
                var item = _skins.Skins[i];
                _tiles[i].Refresh(item, i == _selected, _skins.IsOwned(item), item == _skins.Equipped);
            }

            _coinsText.SetText("{0}", _wallet.Coins);
            bool owned = _skins.IsOwned(skin);
            _actionButton.interactable = owned ? skin != _skins.Equipped : _wallet.Coins >= skin.Price;
            _actionText.color = _actionButton.interactable ? _actionLabel : _disabledLabel;

            if (owned)
                _actionText.SetText(skin == _skins.Equipped ? "IN USE" : "USE");
            else if (_wallet.Coins >= skin.Price)
                _actionText.SetText("BUY FOR {0}", skin.Price);
            else
                _actionText.SetText("{0} COINS TO GO", skin.Price - _wallet.Coins);
        }

        private void BuyOrEquip()
        {
            var skin = _skins.Skins[_selected];
            if (_skins.TryBuy(skin))
                Celebrate();
            else if (_skins.IsOwned(skin))
                _skins.Equip(skin);
            else
                _audio.Play(Sfx.Error);

            Refresh();
        }

        private void Celebrate()
        {
            _audio.Play(Sfx.Record);
            _coinsText.transform.DOKill(true);
            _coinsText.transform.DOPunchScale(Vector3.one * 0.35f, 0.35f, 6).SetLink(gameObject);
            _ship.transform.DOKill(true);
            _ship.transform.DOPunchScale(Vector3.one * 0.4f, 0.5f, 6).SetLink(gameObject);
        }

        // The ship keeps shooting, because the shot is part of what is being sold.
        private void PlayPreview()
        {
            DOTween.Kill(this);
            var shot = _shot.rectTransform;
            shot.gameObject.SetActive(false);
            _ship.rectTransform.localScale = Vector3.one * 0.8f;

            _ship.rectTransform.DOKill();
            _ship.rectTransform.DOScale(1f, 0.25f).SetEase(Ease.OutBack).SetLink(gameObject);

            DOTween.Sequence().SetTarget(this).SetLink(gameObject).SetLoops(-1)
                .AppendInterval(_shotInterval)
                .AppendCallback(() =>
                {
                    shot.anchoredPosition = _shotStart;
                    shot.gameObject.SetActive(true);
                })
                .Append(shot.DOAnchorPosY(_shotStart.y + _shotDistance, _shotTime).SetEase(Ease.Linear))
                .AppendCallback(() => shot.gameObject.SetActive(false));
        }
    }
}
