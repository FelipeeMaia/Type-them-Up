using UnityEngine;

namespace TypemUp
{
    // Keeps the whole playfield visible: extra width on wide screens, extra height on tall ones.
    [ExecuteAlways, RequireComponent(typeof(Camera))]
    public class PlayfieldCamera : MonoBehaviour
    {
        [SerializeField] Vector2 _playfield = new Vector2(7.5f, 10f);

        private Camera _camera;
        private float _bottomInset;
        private float _topInset;

        private Camera View => _camera != null ? _camera : _camera = GetComponent<Camera>();
        private bool HasInsets => _bottomInset > 0f || _topInset > 0f;

        public float ViewSize => Mathf.Max(_playfield.y / (1f - _bottomInset - _topInset), _playfield.x / View.aspect) * 0.5f;
        public float TopInsetHeight => ViewSize * 2f * _topInset;
        public float OffsetY => HasInsets ? _playfield.y * 0.5f + TopInsetHeight - ViewSize : 0f;

        // Fractions of the screen height covered by other things. The playfield sticks to the top of what is left.
        public void SetInsets(float bottom, float top)
        {
            _bottomInset = Mathf.Clamp(bottom, 0f, 0.6f);
            _topInset = Mathf.Clamp(top, 0f, 0.2f);
        }

        private void LateUpdate()
        {
            View.orthographicSize = ViewSize;
            if (!HasInsets)
                return;

            var position = transform.localPosition;
            position.y = OffsetY;
            transform.localPosition = position;
        }
    }
}
