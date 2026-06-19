using UnityEngine;
using UnityEngine.InputSystem;
using CoachChess;

namespace CoachChess.Concepts.Constellation
{
    public class OrbitCamera : MonoBehaviour
    {
        [SerializeField] Transform target;
        [SerializeField] float distance = 13f;
        [SerializeField] float autoOrbitSpeed = 3.5f;
        [SerializeField] float dragOrbitSpeed = 0.18f;
        [SerializeField] float verticalAmplitude = 1.2f;
        [SerializeField] float minPitch = -10f;
        [SerializeField] float maxPitch = 45f;
        [SerializeField] float scrollZoomSpeed = 1.2f;
        [SerializeField] float minDistance = 6f;
        [SerializeField] float maxDistance = 25f;

        float _yaw;
        float _pitch = 10f;
        float _t;
        bool _dragging;
        Vector2 _lastMouse;

        void Start()
        {
            if (target == null)
            {
                var go = GameObject.Find("ConstellationRoot");
                if (go != null) target = go.transform;
            }
        }

        void LateUpdate()
        {
            if (target == null) return;
            _t += Time.deltaTime;
            var kb = Keyboard.current;
            var mouse = Mouse.current;

            if (kb != null && kb.escapeKey.wasPressedThisFrame)
            {
                SceneRouter.Instance?.GoHub();
                return;
            }

            if (mouse != null)
            {
                if (mouse.leftButton.wasPressedThisFrame)
                {
                    _dragging = true;
                    _lastMouse = mouse.position.ReadValue();
                }
                if (_dragging && mouse.leftButton.isPressed)
                {
                    Vector2 cur = mouse.position.ReadValue();
                    Vector2 delta = cur - _lastMouse;
                    _yaw   -= delta.x * dragOrbitSpeed;
                    _pitch -= delta.y * dragOrbitSpeed * 0.6f;
                    _lastMouse = cur;
                }
                if (mouse.leftButton.wasReleasedThisFrame) _dragging = false;

                float scroll = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(scroll) > 0.01f)
                    distance = Mathf.Clamp(distance - scroll * 0.01f * scrollZoomSpeed, minDistance, maxDistance);
            }

            if (!_dragging)
                _yaw += autoOrbitSpeed * Time.deltaTime;

            _pitch = Mathf.Clamp(_pitch, minPitch, maxPitch);
            float yawRad = _yaw * Mathf.Deg2Rad;
            float pitchRad = _pitch * Mathf.Deg2Rad;
            Vector3 offset = new Vector3(
                Mathf.Cos(pitchRad) * Mathf.Cos(yawRad),
                Mathf.Sin(pitchRad) + Mathf.Sin(_t * 0.15f) * 0.04f * verticalAmplitude,
                Mathf.Cos(pitchRad) * Mathf.Sin(yawRad)
            ) * distance;
            transform.position = target.position + offset;
            transform.LookAt(target.position);
        }
    }
}
