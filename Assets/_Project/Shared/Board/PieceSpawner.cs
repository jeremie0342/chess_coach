using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CoachChess.Board
{
    public class PieceSpawner : MonoBehaviour
    {
        [SerializeField] BoardController board;

        [Header("White prefabs")]
        public GameObject pawnW, knightW, bishopW, rookW, queenW, kingW;
        [Header("Black prefabs")]
        public GameObject pawnB, knightB, bishopB, rookB, queenB, kingB;

        [Header("Init")]
        [SerializeField] string startingFen = "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1";
        [SerializeField] bool autoSpawnOnStart = false;

        readonly Dictionary<(int file, int rank), PieceView> _pieces = new();
        public int Count => _pieces.Count;

        void Start()
        {
            if (autoSpawnOnStart) SetPositionFromFen(startingFen);
        }

        public void Clear()
        {
            foreach (var p in _pieces.Values) if (p) Destroy(p.gameObject);
            _pieces.Clear();
        }

        public void SetPositionFromFen(string fen)
        {
            Clear();
            string placement = fen.Split(' ')[0];
            string[] rows = placement.Split('/');
            for (int rIdx = 0; rIdx < 8; rIdx++)
            {
                int rank = 7 - rIdx;
                int file = 0;
                foreach (char c in rows[rIdx])
                {
                    if (char.IsDigit(c)) { file += (c - '0'); continue; }
                    bool isWhite = char.IsUpper(c);
                    var prefab = PrefabFor(char.ToLower(c), isWhite);
                    if (prefab != null)
                    {
                        var go = Instantiate(prefab, board.transform);
                        var pv = go.GetComponent<PieceView>();
                        var pos = board.SquareCenter(file, rank, 0f);
                        pv.SetRestPosition(pos);
                        _pieces[(file, rank)] = pv;
                    }
                    file++;
                }
            }
        }

        GameObject PrefabFor(char lower, bool isWhite) => lower switch
        {
            'p' => isWhite ? pawnW : pawnB,
            'n' => isWhite ? knightW : knightB,
            'b' => isWhite ? bishopW : bishopB,
            'r' => isWhite ? rookW : rookB,
            'q' => isWhite ? queenW : queenB,
            'k' => isWhite ? kingW : kingB,
            _ => null
        };

        public IEnumerator PlayMove(int fromFile, int fromRank, int toFile, int toRank, float duration = 0.9f)
        {
            if (!_pieces.TryGetValue((fromFile, fromRank), out var mover)) yield break;

            if (_pieces.TryGetValue((toFile, toRank), out var victim))
            {
                _pieces.Remove((toFile, toRank));
                StartCoroutine(victim.FadeOutAndDestroy());
            }

            Vector3 dest = board.SquareCenter(toFile, toRank, 0.25f);
            yield return mover.MoveTo(dest, duration);

            _pieces.Remove((fromFile, fromRank));
            _pieces[(toFile, toRank)] = mover;
        }

        public IEnumerator PlayUci(string uci, float duration = 0.9f)
        {
            if (string.IsNullOrEmpty(uci) || uci.Length < 4) yield break;
            int ff = uci[0] - 'a';
            int fr = uci[1] - '1';
            int tf = uci[2] - 'a';
            int tr = uci[3] - '1';
            yield return PlayMove(ff, fr, tf, tr, duration);
        }

        public void ApplyUciInstant(string uci)
        {
            if (string.IsNullOrEmpty(uci) || uci.Length < 4) return;
            int ff = uci[0] - 'a';
            int fr = uci[1] - '1';
            int tf = uci[2] - 'a';
            int tr = uci[3] - '1';
            if (!_pieces.TryGetValue((ff, fr), out var mover)) return;
            if (_pieces.TryGetValue((tf, tr), out var victim))
            {
                _pieces.Remove((tf, tr));
                Destroy(victim.gameObject);
            }
            Vector3 dest = board.SquareCenter(tf, tr, 0f);
            mover.SetRestPosition(dest);
            _pieces.Remove((ff, fr));
            _pieces[(tf, tr)] = mover;
        }
    }
}
