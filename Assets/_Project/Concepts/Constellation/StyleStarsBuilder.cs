using UnityEngine;

namespace CoachChess.Concepts.Constellation
{
    public class StyleStarsBuilder : MonoBehaviour
    {
        [SerializeField] GameObject starPrefab;
        [SerializeField] float radius = 4.5f;
        [SerializeField] Color baseColor = new Color(0.49f, 0.72f, 0.79f, 1f);

        public string[] DimNames { get; private set; }
        public float[]  DimValues { get; private set; }
        public Transform[] Stars { get; private set; }

        public void Build(StyleDto s)
        {
            foreach (Transform c in transform) Destroy(c.gameObject);

            DimNames  = new[] { "aggression", "tactical_eye", "positional", "endgame_skill", "time_management" };
            DimValues = new[] { s.aggression, s.tactical_eye, s.positional, s.endgame_skill, s.time_management };
            Stars = new Transform[5];

            for (int i = 0; i < 5; i++)
            {
                float angle = Mathf.PI / 2f + i * 2f * Mathf.PI / 5f;
                Vector3 pos = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radius;
                var star = Instantiate(starPrefab, transform);
                star.name = $"Star_{DimNames[i]}";
                star.transform.localPosition = pos;
                float v = Mathf.Clamp01(DimValues[i]);
                float scale = Mathf.Lerp(0.18f, 0.7f, v);
                star.transform.localScale = Vector3.one * scale;

                var rend = star.GetComponentInChildren<Renderer>();
                if (rend != null)
                {
                    var mat = rend.material;
                    mat.EnableKeyword("_EMISSION");
                    mat.SetColor("_EmissionColor", baseColor * (0.7f + v * 3.5f));
                    mat.color = baseColor;
                }
                var meta = star.AddComponent<StarMeta>();
                meta.label = DimNames[i];
                meta.value = v;
                Stars[i] = star.transform;
            }
        }
    }

    public class StarMeta : MonoBehaviour
    {
        public string label;
        public float value;
    }
}
