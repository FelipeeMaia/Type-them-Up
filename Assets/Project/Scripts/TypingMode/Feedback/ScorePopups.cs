using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Pool;

namespace TypemUp.TypingMode.Feedback
{
    public class ScorePopups : MonoBehaviour
    {
        [SerializeField] ScoreManager _scoreManager;
        [SerializeField] TextMeshPro _prefab;
        [SerializeField] Vector2 _limits = new Vector2(3f, 4.3f);
        [SerializeField, Min(0.1f)] float _duration = 0.75f;
        [SerializeField, Min(0f)] float _rise = 0.9f;

        private ObjectPool<TextMeshPro> _pool;

        private void Awake()
        {
            _pool = new ObjectPool<TextMeshPro>(() => Instantiate(_prefab, transform), text => text.gameObject.SetActive(true),
                text => text.gameObject.SetActive(false), text => Destroy(text.gameObject), true, 8);
        }

        private void OnEnable()
        {
            _scoreManager.OnWordScored += Show;
        }

        private void OnDisable()
        {
            _scoreManager.OnWordScored -= Show;
        }

        private void Show(EnemyTarget target, int points)
        {
            var text = _pool.Get();
            var position = target.transform.position;
            position.x = Mathf.Clamp(position.x, -_limits.x, _limits.x);
            position.y = Mathf.Min(position.y, _limits.y);
            text.transform.position = position;
            text.transform.localScale = Vector3.zero;
            text.alpha = 1f;
            text.SetText("+{0}", points);

            DOTween.Sequence().SetLink(gameObject)
                .Append(text.transform.DOScale(1f, 0.18f).SetEase(Ease.OutBack))
                .Join(text.transform.DOMoveY(position.y + _rise, _duration).SetEase(Ease.OutCubic))
                .Insert(_duration * 0.6f, DOTween.To(() => text.alpha, value => text.alpha = value, 0f, _duration * 0.4f))
                .OnComplete(() => _pool.Release(text));
        }
    }
}
