using System.Collections;
using UnityEngine;

namespace TypemUp.TypingMode
{
    // Single owner of Time.timeScale, so a hit stop never cancels a pause.
    public class TimeController : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)] float _freezeScale = 0.04f;

        private Coroutine _freezeRoutine;
        private float _freezeEnd;
        private bool _isPaused;

        public void SetPaused(bool paused)
        {
            _isPaused = paused;
            Apply();
        }

        public void Freeze(float duration)
        {
            _freezeEnd = Mathf.Max(_freezeEnd, Time.unscaledTime + duration);
            if (_freezeRoutine == null)
                _freezeRoutine = StartCoroutine(FreezeRoutine());
        }

        private IEnumerator FreezeRoutine()
        {
            Apply(true);
            while (Time.unscaledTime < _freezeEnd)
                yield return null;

            _freezeRoutine = null;
            Apply();
        }

        private void Apply(bool frozen = false)
        {
            Time.timeScale = _isPaused ? 0f : frozen || _freezeRoutine != null ? _freezeScale : 1f;
        }

        private void OnDisable()
        {
            Time.timeScale = 1f;
        }
    }
}
