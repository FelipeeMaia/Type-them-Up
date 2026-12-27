using DG.Tweening;
using TMPro;
using UnityEngine;

namespace TypemUp.UI
{
    public class MenuView : MonoBehaviour
    {
        [SerializeField] GameManager _gameManager;
        [SerializeField] ScoreManager _scoreManager;
        [SerializeField] Wallet _wallet;
        [SerializeField] TMP_Text _bestText;
        [SerializeField] TMP_Text _coinsText;
        [SerializeField] RectTransform _title;

        private void OnEnable()
        {
            _gameManager.OnStateChanged += Refresh;
            _title.DORotate(new Vector3(0f, 0f, -2.5f), 1.6f).From(new Vector3(0f, 0f, 2.5f))
                .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetUpdate(true).SetLink(gameObject);
        }

        private void OnDisable()
        {
            _gameManager.OnStateChanged -= Refresh;
            _title.DOKill();
        }

        private void Refresh(GameState state)
        {
            if (state != GameState.Menu)
                return;

            _bestText.enabled = _scoreManager.BestScore > 0;
            _bestText.SetText("BEST {0}", _scoreManager.BestScore);
            _coinsText.SetText("{0}", _wallet.Coins);
        }
    }
}
