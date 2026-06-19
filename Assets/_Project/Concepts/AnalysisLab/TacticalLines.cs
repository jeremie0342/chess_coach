using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;
using CoachChess.Api;
using CoachChess.Board;

namespace CoachChess.Concepts.AnalysisLab
{
    [System.Serializable]
    public class TacticalMotif
    {
        public string kind;
        public string attacker;
        public string[] targets;
        public string pinned;
        public string behind;
    }

    [System.Serializable]
    public class TacticalMotifsPayload
    {
        public int ply;
        public TacticalMotif[] motifs;
    }

    public class TacticalLines : MonoBehaviour
    {
        [SerializeField] BoardController board;
        [SerializeField] GameLoader loader;
        [SerializeField] ReplayController replay;
        [SerializeField] float lineWidth = 0.06f;
        [SerializeField] float lineHeight = 0.9f;
        [SerializeField] float lineDuration = 3.5f;
        [SerializeField] Color missedColor = new Color(0.45f, 0.92f, 0.55f, 1f);
        [SerializeField] Color allowedColor = new Color(0.95f, 0.32f, 0.32f, 1f);
        [SerializeField] Color pinColor = new Color(0.86f, 0.62f, 0.95f, 1f);

        Material _lineMat;

        void Awake()
        {
            var sh = Shader.Find("Sprites/Default");
            _lineMat = new Material(sh);
        }

        void OnEnable()
        {
            if (replay != null) replay.OnMovePlayed += OnMovePlayed;
        }
        void OnDisable()
        {
            if (replay != null) replay.OnMovePlayed -= OnMovePlayed;
        }

        void OnMovePlayed(AnalyzedMove m, int ply)
        {
            if (m?.tags == null || m.tags.Length == 0) return;
            bool relevant = false;
            foreach (var t in m.tags)
                if (t == "missed_fork" || t == "missed_pin" || t == "allowed_fork") { relevant = true; break; }
            if (!relevant) return;
            StartCoroutine(FetchAndDraw(ply));
        }

        IEnumerator FetchAndDraw(int ply)
        {
            int gameId = loader.Game.id;
            string path = $"/api/v1/games/{gameId}/tactical_motifs?ply={ply}";
            yield return CoachClient.Instance.Get(path,
                ok =>
                {
                    var payload = JsonConvert.DeserializeObject<TacticalMotifsPayload>(ok);
                    if (payload?.motifs == null) return;
                    foreach (var motif in payload.motifs) DrawMotif(motif);
                },
                err => Debug.LogWarning($"[TacticalLines] fetch fail: {err}"));
        }

        void DrawMotif(TacticalMotif motif)
        {
            switch (motif.kind)
            {
                case "missed_fork":
                    if (motif.targets == null) break;
                    foreach (var tgt in motif.targets)
                        SpawnLine(motif.attacker, tgt, missedColor);
                    break;
                case "missed_pin":
                    SpawnLine(motif.attacker, motif.pinned, pinColor);
                    SpawnLine(motif.pinned, motif.behind, pinColor);
                    break;
                case "allowed_fork":
                    if (motif.targets == null) break;
                    foreach (var tgt in motif.targets)
                        SpawnLine(motif.attacker, tgt, allowedColor);
                    break;
            }
        }

        void SpawnLine(string fromSq, string toSq, Color color)
        {
            if (string.IsNullOrEmpty(fromSq) || string.IsNullOrEmpty(toSq) || fromSq.Length < 2 || toSq.Length < 2) return;
            var a = SquareWorldPos(fromSq);
            var b = SquareWorldPos(toSq);
            var go = new GameObject($"TacLine_{fromSq}_{toSq}");
            go.transform.SetParent(transform, false);
            var lr = go.AddComponent<LineRenderer>();
            lr.sharedMaterial = _lineMat;
            lr.startWidth = lineWidth;
            lr.endWidth = lineWidth;
            lr.positionCount = 2;
            lr.useWorldSpace = true;
            lr.startColor = color;
            lr.endColor = color;

            Vector3 mid = (a + b) * 0.5f + Vector3.up * lineHeight;
            int segs = 24;
            lr.positionCount = segs + 1;
            for (int i = 0; i <= segs; i++)
            {
                float k = i / (float)segs;
                Vector3 p1 = Vector3.Lerp(a, mid, k);
                Vector3 p2 = Vector3.Lerp(mid, b, k);
                lr.SetPosition(i, Vector3.Lerp(p1, p2, k));
            }
            StartCoroutine(FadeAndDestroy(lr, color, lineDuration));
        }

        Vector3 SquareWorldPos(string sq)
        {
            int file = sq[0] - 'a';
            int rank = sq[1] - '1';
            if (file < 0 || file > 7 || rank < 0 || rank > 7) return Vector3.zero;
            return board.transform.TransformPoint(board.SquareCenter(file, rank, 0.45f));
        }

        IEnumerator FadeAndDestroy(LineRenderer lr, Color baseColor, float duration)
        {
            float t = 0f;
            while (t < duration && lr != null)
            {
                float k = 1f - (t / duration);
                float pulse = Mathf.Sin(t * 9f) * 0.25f + 0.75f;
                var c = baseColor; c.a = k * pulse;
                lr.startColor = c; lr.endColor = c;
                t += Time.deltaTime;
                yield return null;
            }
            if (lr != null) Destroy(lr.gameObject);
        }
    }
}
