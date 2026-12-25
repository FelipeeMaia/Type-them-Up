using System.Collections.Generic;
using System.Text;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace TypemUp.UI
{
    // Repeats the locked word right above the keys, so the eyes do not have to leave them.
    public class LockedWordView : MonoBehaviour
    {
        [SerializeField] PlayerTyping _playerTyping;
        [SerializeField] TMP_Text _text;
        [SerializeField] Color _nextColor = Color.yellow;

        private readonly StringBuilder _builder = new StringBuilder();
        private EnemyTarget _target;
        private string _nextTag;

        private void Awake()
        {
            _nextTag = $"<color=#{ColorUtility.ToHtmlStringRGB(_nextColor)}>";
        }

        private void OnEnable()
        {
            _playerTyping.OnTargetLocked += Follow;
            _text.SetText(string.Empty);
        }

        private void OnDisable()
        {
            _playerTyping.OnTargetLocked -= Follow;
            Release();
        }

        private void Follow(EnemyTarget target)
        {
            Release();
            _target = target;
            _target.OnLettersChange += Refresh;
            Refresh(target.RemainingLetters);
        }

        private void Release()
        {
            if (_target != null)
                _target.OnLettersChange -= Refresh;

            _target = null;
        }

        private void Refresh(IReadOnlyList<char> letters)
        {
            _builder.Clear();
            for (int i = 0; i < letters.Count; i++)
            {
                if (i == 0)
                    _builder.Append(_nextTag).Append(letters[i]).Append("</color>");
                else
                    _builder.Append(letters[i]);
            }

            _text.SetText(_builder);
            if (letters.Count == 0)
            {
                Release();
                return;
            }

            _text.transform.DOKill(true);
            _text.transform.DOPunchScale(Vector3.one * 0.12f, 0.12f, 6).SetLink(gameObject);
        }
    }
}
