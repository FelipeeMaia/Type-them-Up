using UnityEngine;

namespace TypemUp.TypingMode
{
    // Keeps the whole playfield visible: extra width on wide screens, extra height on tall ones.
    [ExecuteAlways, RequireComponent(typeof(Camera))]
    public class PlayfieldCamera : MonoBehaviour
    {
        [SerializeField] Vector2 _playfield = new Vector2(7.5f, 10f);

        private Camera _camera;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
        }

        private void LateUpdate()
        {
            if (_camera == null)
                _camera = GetComponent<Camera>();

            _camera.orthographicSize = Mathf.Max(_playfield.y, _playfield.x / _camera.aspect) * 0.5f;
        }
    }
}
