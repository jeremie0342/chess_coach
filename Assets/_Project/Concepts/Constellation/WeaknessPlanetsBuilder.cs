using System.Collections.Generic;
using UnityEngine;

namespace CoachChess.Concepts.Constellation
{
    public class WeaknessPlanetsBuilder : MonoBehaviour
    {
        [SerializeField] GameObject planetPrefab;
        [SerializeField] int maxPlanets = 12;
        [SerializeField] Color lowColor = new Color(0.49f, 0.72f, 0.79f, 1f);
        [SerializeField] Color highColor = new Color(0.92f, 0.24f, 0.24f, 1f);

        readonly List<Orbit> _orbits = new();

        struct Orbit
        {
            public Transform tr;
            public float angularSpeed;
            public float radius;
            public float angle0;
            public float yAmplitude;
            public float yFreq;
        }

        public List<Transform> Planets { get; } = new();

        public void Build(WeaknessDto[] weaknesses)
        {
            foreach (Transform c in transform) Destroy(c.gameObject);
            _orbits.Clear();
            Planets.Clear();
            if (weaknesses == null) return;

            int n = Mathf.Min(weaknesses.Length, maxPlanets);
            for (int i = 0; i < n; i++)
            {
                var w = weaknesses[i];
                var go = Instantiate(planetPrefab, transform);
                go.name = $"Planet_{w.category}";
                float sev = Mathf.Clamp01(w.severity);
                float scale = Mathf.Lerp(0.18f, 0.55f, sev);
                go.transform.localScale = Vector3.one * scale;

                var rend = go.GetComponentInChildren<Renderer>();
                if (rend != null)
                {
                    var mat = rend.material;
                    Color c = Color.Lerp(lowColor, highColor, sev);
                    mat.color = c;
                    mat.EnableKeyword("_EMISSION");
                    mat.SetColor("_EmissionColor", c * (0.6f + sev * 1.8f));
                }

                var meta = go.AddComponent<PlanetMeta>();
                meta.category   = w.category;
                meta.phase      = w.phase;
                meta.occurrences= w.occurrences;
                meta.severity   = sev;
                Planets.Add(go.transform);

                _orbits.Add(new Orbit {
                    tr            = go.transform,
                    angularSpeed  = Random.Range(8f, 22f) * (Random.value > 0.5f ? 1f : -1f),
                    radius        = 6.5f + i * 0.55f + Random.Range(-0.4f, 0.4f),
                    angle0        = Random.Range(0f, 360f),
                    yAmplitude    = Random.Range(0.4f, 1.4f),
                    yFreq         = Random.Range(0.18f, 0.45f),
                });
            }
        }

        void Update()
        {
            float t = Time.time;
            foreach (var o in _orbits)
            {
                if (o.tr == null) continue;
                float a = (o.angle0 + o.angularSpeed * t) * Mathf.Deg2Rad;
                o.tr.localPosition = new Vector3(
                    Mathf.Cos(a) * o.radius,
                    Mathf.Sin(t * o.yFreq + o.angle0 * Mathf.Deg2Rad) * o.yAmplitude,
                    Mathf.Sin(a) * o.radius
                );
                o.tr.Rotate(Vector3.up, 25f * Time.deltaTime, Space.Self);
            }
        }
    }

    public class PlanetMeta : MonoBehaviour
    {
        public string category;
        public string phase;
        public int occurrences;
        public float severity;
    }
}
