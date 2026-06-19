using System.Collections;
using UnityEngine;

namespace CoachChess.Board
{
    public enum PieceType { Pawn, Knight, Bishop, Rook, Queen, King }

    public class PieceView : MonoBehaviour
    {
        public PieceType type;
        public bool isWhite;

        [SerializeField] float spinSpeed = 6f;
        [SerializeField] float hoverAmplitude = 0.04f;
        [SerializeField] float hoverSpeed = 1.2f;
        [SerializeField] ParticleSystem dissolveFX;
        [SerializeField] ParticleSystem trailFX;

        Vector3 _restPos;
        float _t;
        bool _animating;

        void Awake() { _restPos = transform.localPosition; }

        public void SetRestPosition(Vector3 pos)
        {
            _restPos = pos;
            transform.localPosition = pos;
        }

        void Update()
        {
            transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.Self);
            if (!_animating)
            {
                _t += Time.deltaTime;
                float h = Mathf.Sin(_t * hoverSpeed * Mathf.PI * 2f) * hoverAmplitude;
                transform.localPosition = _restPos + Vector3.up * h;
            }
        }

        public IEnumerator MoveTo(Vector3 dest, float duration = 0.9f)
        {
            _animating = true;
            Vector3 start = transform.localPosition;

            if (dissolveFX != null) dissolveFX.Play();
            yield return new WaitForSeconds(0.18f);

            if (trailFX != null) trailFX.Play();
            float t = 0f;
            float travel = Mathf.Max(0.2f, duration - 0.36f);
            float baseArc = Mathf.Max(0.5f, Vector3.Distance(start, dest) * 0.18f);
            float arc = type == PieceType.Knight ? baseArc * 2.5f : baseArc;
            while (t < travel)
            {
                float k = t / travel;
                Vector3 mid = (start + dest) * 0.5f + Vector3.up * arc;
                Vector3 a = Vector3.Lerp(start, mid, k);
                Vector3 b = Vector3.Lerp(mid, dest, k);
                transform.localPosition = Vector3.Lerp(a, b, k);
                t += Time.deltaTime;
                yield return null;
            }
            transform.localPosition = dest;
            if (trailFX != null) trailFX.Stop();

            yield return new WaitForSeconds(0.18f);
            if (dissolveFX != null) dissolveFX.Stop();

            _restPos = dest;
            _animating = false;
        }

        public IEnumerator FadeOutAndDestroy()
        {
            _animating = true;
            if (dissolveFX != null) dissolveFX.Play();
            var renderers = GetComponentsInChildren<Renderer>();
            float t = 0f, dur = 0.35f;
            while (t < dur)
            {
                float k = 1f - (t / dur);
                foreach (var r in renderers)
                    r.transform.localScale = Vector3.one * k;
                t += Time.deltaTime;
                yield return null;
            }
            Destroy(gameObject);
        }
    }
}
