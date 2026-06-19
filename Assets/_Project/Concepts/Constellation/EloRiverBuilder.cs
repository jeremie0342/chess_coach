using UnityEngine;

namespace CoachChess.Concepts.Constellation
{
    public class EloRiverBuilder : MonoBehaviour
    {
        [SerializeField] LineRenderer river;
        [SerializeField] float length = 14f;
        [SerializeField] float baseY = -3.5f;
        [SerializeField] float verticalScale = 1.2f;
        [SerializeField] Color riverColor = new Color(0.49f, 0.72f, 0.79f, 1f);

        public void Build(ProgressPointDto[] series)
        {
            if (river == null || series == null || series.Length == 0) return;
            river.useWorldSpace = false;
            river.startColor = riverColor;
            river.endColor = riverColor;

            int? min = null, max = null;
            foreach (var p in series)
            {
                if (p.rating_rapid.HasValue)
                {
                    if (!min.HasValue || p.rating_rapid.Value < min.Value) min = p.rating_rapid;
                    if (!max.HasValue || p.rating_rapid.Value > max.Value) max = p.rating_rapid;
                }
            }
            int range = Mathf.Max(1, (max ?? 800) - (min ?? 600));
            int n = series.Length;
            river.positionCount = n;
            for (int i = 0; i < n; i++)
            {
                float x = (i / (float)Mathf.Max(1, n - 1)) * length - length / 2f;
                float k = series[i].rating_rapid.HasValue
                    ? (series[i].rating_rapid.Value - (min ?? 0)) / (float)range
                    : 0.5f;
                river.SetPosition(i, new Vector3(x, baseY + k * verticalScale, 0f));
            }
        }
    }
}
