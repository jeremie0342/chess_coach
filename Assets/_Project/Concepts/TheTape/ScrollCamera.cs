using UnityEngine;
using UnityEngine.InputSystem;
using CoachChess;

namespace CoachChess.Concepts.TheTape
{
    public class ScrollCamera : MonoBehaviour
    {
        [SerializeField] TapeController tape;
        [SerializeField] float scrollSpeed = 3.5f;
        [SerializeField] float dragSpeed = 0.015f;
        [SerializeField] float inertia = 0.92f;
        [SerializeField] float padLeft = 4f;
        [SerializeField] float padRight = 4f;

        float _velocity;
        bool _dragging;
        Vector2 _dragStart;
        Vector3 _camStart;

        void Update()
        {
            var kb = Keyboard.current;
            var mouse = Mouse.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame)
            {
                SceneRouter.Instance?.GoHub();
                return;
            }

            if (mouse != null)
            {
                float w = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(w) > 0.01f) _velocity += -w * 0.012f * scrollSpeed;

                if (mouse.leftButton.wasPressedThisFrame)
                {
                    _dragging = true;
                    _dragStart = mouse.position.ReadValue();
                    _camStart = transform.position;
                }
                if (_dragging && mouse.leftButton.isPressed)
                {
                    Vector2 cur = mouse.position.ReadValue();
                    float dx = (cur.x - _dragStart.x) * dragSpeed;
                    var p = _camStart;
                    p.x -= dx;
                    transform.position = ClampX(p);
                    _velocity = -dx * 0.04f;
                }
                if (mouse.leftButton.wasReleasedThisFrame) _dragging = false;
            }

            if (!_dragging && Mathf.Abs(_velocity) > 0.001f)
            {
                var p = transform.position;
                p.x += _velocity;
                transform.position = ClampX(p);
                _velocity *= inertia;
            }

            if (kb != null)
            {
                if (kb.homeKey.wasPressedThisFrame) JumpTo(0f);
                else if (kb.endKey.wasPressedThisFrame) JumpTo(tape != null ? tape.TotalLength : 0f);
            }
        }

        Vector3 ClampX(Vector3 p)
        {
            float min = -padLeft;
            float max = (tape != null ? tape.TotalLength : 0f) + padRight;
            p.x = Mathf.Clamp(p.x, min, max);
            return p;
        }

        void JumpTo(float x)
        {
            var p = transform.position; p.x = x; transform.position = ClampX(p);
            _velocity = 0f;
        }
    }
}
