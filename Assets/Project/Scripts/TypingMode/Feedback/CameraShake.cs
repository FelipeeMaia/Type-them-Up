using UnityEngine;

namespace TypemUp.TypingMode.Feedback
{
    // Trauma-based shake: small hits add up, and the movement always fades out smoothly.
    public class CameraShake : MonoBehaviour
    {
        [SerializeField] Vector2 _maxOffset = new Vector2(0.45f, 0.45f);
        [SerializeField] float _maxAngle = 3.5f;
        [SerializeField, Min(0.1f)] float _frequency = 24f;
        [SerializeField, Min(0.1f)] float _decay = 1.9f;

        private float _trauma;

        public void Add(float trauma)
        {
            _trauma = Mathf.Clamp01(_trauma + trauma);
        }

        private void LateUpdate()
        {
            if (Time.timeScale == 0f)
                return;

            float power = _trauma * _trauma;
            float time = Time.unscaledTime * _frequency;
            transform.localPosition = new Vector3(_maxOffset.x * power * Noise(0f, time), _maxOffset.y * power * Noise(10f, time));
            transform.localRotation = Quaternion.Euler(0f, 0f, _maxAngle * power * Noise(20f, time));
            _trauma = Mathf.Max(0f, _trauma - _decay * Time.unscaledDeltaTime);
        }

        private static float Noise(float seed, float time)
        {
            return Mathf.PerlinNoise(seed, time) * 2f - 1f;
        }
    }
}
