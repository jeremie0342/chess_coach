using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;
using CoachChess.Api;

namespace CoachChess.Concepts.TheTape
{
    public class TapeController : MonoBehaviour
    {
        [Header("Layout")]
        [SerializeField] float spacingPerGame = 1.4f;
        [SerializeField] float blunderSpread = 0.10f;
        [SerializeField] float blunderRise = 0.18f;
        [SerializeField] float eloOffsetY = -2.5f;
        [SerializeField] float eloScale = 1.4f;

        [Header("Prefabs")]
        [SerializeField] GameObject markerPrefab;
        [SerializeField] GameObject blunderShardPrefab;

        [Header("Elo river")]
        [SerializeField] LineRenderer eloRiver;
        [SerializeField] Color eloRiverColor = new Color(0.49f, 0.72f, 0.79f, 1f);

        public TapeResponse Data { get; private set; }
        public List<GameMarker> Markers { get; } = new();
        public float TotalLength => Markers.Count * spacingPerGame;

        public event System.Action<TapeResponse> OnLoaded;

        IEnumerator Start() { yield return Load(); }

        public IEnumerator Load()
        {
            yield return CoachClient.Instance.Get("/api/v1/coach/me/games?limit=500&order=asc",
                ok =>
                {
                    Data = JsonConvert.DeserializeObject<TapeResponse>(ok);
                    BuildTape();
                    OnLoaded?.Invoke(Data);
                },
                err => Debug.LogWarning($"[Tape] fetch failed: {err}"));
        }

        void BuildTape()
        {
            foreach (var m in Markers) if (m != null) Destroy(m.gameObject);
            Markers.Clear();

            if (Data?.games == null || Data.games.Length == 0) return;

            int minElo = int.MaxValue, maxElo = int.MinValue;
            foreach (var g in Data.games)
            {
                if (!g.rating_mine.HasValue) continue;
                minElo = Mathf.Min(minElo, g.rating_mine.Value);
                maxElo = Mathf.Max(maxElo, g.rating_mine.Value);
            }
            int range = Mathf.Max(1, maxElo - minElo);

            for (int i = 0; i < Data.games.Length; i++)
            {
                var g = Data.games[i];
                float x = i * spacingPerGame;

                var markerGo = Instantiate(markerPrefab, transform);
                markerGo.transform.localPosition = new Vector3(x, 0f, 0f);
                var marker = markerGo.GetComponent<GameMarker>();
                marker.Initialize(g);
                Markers.Add(marker);

                int totalShards = Mathf.Min(g.blunders, 8);
                for (int b = 0; b < totalShards; b++)
                {
                    var shardGo = Instantiate(blunderShardPrefab, transform);
                    float ox = (b - totalShards / 2f + 0.5f) * blunderSpread;
                    float oy = 0.45f + b * blunderRise;
                    shardGo.transform.localPosition = new Vector3(x + ox, oy, 0f);
                }
            }

            if (eloRiver != null)
            {
                eloRiver.positionCount = Data.games.Length;
                eloRiver.startColor = eloRiver.endColor = eloRiverColor;
                for (int i = 0; i < Data.games.Length; i++)
                {
                    var g = Data.games[i];
                    float k = g.rating_mine.HasValue ? (g.rating_mine.Value - minElo) / (float)range : 0.5f;
                    eloRiver.SetPosition(i, new Vector3(i * spacingPerGame, eloOffsetY + k * eloScale, 0.05f));
                }
            }
        }
    }
}
