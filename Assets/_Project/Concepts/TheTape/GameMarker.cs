using UnityEngine;

namespace CoachChess.Concepts.TheTape
{
    public class GameMarker : MonoBehaviour
    {
        public GameSummary Summary { get; private set; }
        Renderer _rend;
        Material _mat;
        Vector3 _baseScale;
        float _t;
        Color _baseColor;
        Color _baseEmission;

        public Color winColor      = new Color(0.46f, 0.78f, 0.46f, 1f);
        public Color lossColor     = new Color(0.92f, 0.34f, 0.34f, 1f);
        public Color drawColor     = new Color(0.49f, 0.72f, 0.79f, 1f);

        public void Initialize(GameSummary s)
        {
            Summary = s;
            _rend = GetComponentInChildren<Renderer>();
            if (_rend != null) _mat = _rend.material;

            float scale = Mathf.Lerp(0.20f, 0.55f, Mathf.Clamp01(s.ply_count / 120f));
            _baseScale = Vector3.one * scale;
            transform.localScale = _baseScale;

            _baseColor = s.result switch
            {
                "win"  => winColor,
                "loss" => lossColor,
                _      => drawColor,
            };
            _baseEmission = _baseColor * 1.4f;
            if (_mat != null)
            {
                _mat.color = _baseColor;
                _mat.EnableKeyword("_EMISSION");
                _mat.SetColor("_EmissionColor", _baseEmission);
            }
        }

        void Update()
        {
            _t += Time.deltaTime;
            float pulse = Mathf.Sin(_t * 1.6f + transform.position.x * 0.4f) * 0.08f + 1f;
            transform.localScale = _baseScale * pulse;
        }

        public void Highlight(bool on)
        {
            if (_mat == null) return;
            _mat.SetColor("_EmissionColor", _baseEmission * (on ? 2.6f : 1f));
        }
    }
}
