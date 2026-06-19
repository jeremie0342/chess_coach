using System.Collections;
using UnityEngine;
using Newtonsoft.Json;
using CoachChess.Api;
using CoachChess.Board;

namespace CoachChess.Concepts.MissionControl
{
    public class PlayController : MonoBehaviour
    {
        [SerializeField] PieceSpawner spawner;
        [SerializeField] string userColor = "white";
        [SerializeField] int skillLevel = 5;
        [SerializeField] int sfElo = 1500;
        [SerializeField] int depth = 12;
        [SerializeField] string startingFen = "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1";
        [SerializeField] float engineMoveDuration = 0.9f;
        [SerializeField] float userMoveDuration = 0.6f;

        public PlaySessionDto Session { get; private set; }
        public int? LastEvalCp { get; private set; }
        public int? LastEvalMate { get; private set; }
        public bool IsBusy => _busy;
        public string LastStatus { get; private set; } = "idle";
        public string UserColor => userColor;

        public event System.Action<string> OnInfo;        // textual events
        public event System.Action<int?, int?> OnEval;    // (cp, mate)
        public event System.Action OnGameOver;

        bool _busy;

        IEnumerator Start()
        {
            yield return new WaitUntil(() => spawner != null && spawner.isActiveAndEnabled);
            yield return StartNewSession();
        }

        public IEnumerator StartNewSession()
        {
            _busy = true;
            string body = JsonConvert.SerializeObject(new {
                fen = startingFen, user_color = userColor,
                skill_level = skillLevel, sf_elo = sfElo, depth = depth,
                title = "Mission Control session", source = "unity"
            });
            yield return CoachClient.Instance.Post("/api/v1/train/play/start", body,
                ok =>
                {
                    Session = JsonConvert.DeserializeObject<PlaySessionDto>(ok);
                    spawner.SetPositionFromFen(Session.current_fen);
                    LastStatus = Session.status;
                    OnInfo?.Invoke($"Partie lancée vs Stockfish skill {skillLevel} ({sfElo}). À toi ({userColor}).");
                },
                err => OnInfo?.Invoke($"Erreur démarrage : {err}"));
            _busy = false;
        }

        public IEnumerator SubmitMove(string uci)
        {
            if (Session == null) yield break;
            if (_busy) yield break;
            if (LastStatus != "idle" && LastStatus != "active" && LastStatus != "in_progress" && !string.IsNullOrEmpty(LastStatus) && LastStatus != "started")
            {
                // session done
                yield break;
            }
            _busy = true;
            string body = JsonConvert.SerializeObject(new { move = uci });
            MoveResponseDto resp = null;
            yield return CoachClient.Instance.Post($"/api/v1/train/play/{Session.id}/move", body,
                ok => resp = JsonConvert.DeserializeObject<MoveResponseDto>(ok),
                err => OnInfo?.Invoke($"Erreur move : {err}"));

            if (resp == null) { _busy = false; yield break; }
            if (!resp.accepted)
            {
                OnInfo?.Invoke($"Coup refusé : {resp.error}");
                _busy = false;
                yield break;
            }

            // Animate user move
            yield return spawner.PlayUci(resp.user_uci, userMoveDuration);
            OnInfo?.Invoke($"Tu joues {resp.user_san}.");

            // Animate engine reply if any
            if (!string.IsNullOrEmpty(resp.engine_uci))
            {
                yield return spawner.PlayUci(resp.engine_uci, engineMoveDuration);
                OnInfo?.Invoke($"Stockfish joue {resp.engine_san}.");
            }

            LastEvalCp = resp.eval_cp;
            LastEvalMate = resp.eval_mate;
            OnEval?.Invoke(LastEvalCp, LastEvalMate);
            LastStatus = resp.status ?? LastStatus;

            // Snap to authoritative FEN to keep state consistent
            if (!string.IsNullOrEmpty(resp.current_fen))
                spawner.SetPositionFromFen(resp.current_fen);

            if (LastStatus == "user_won" || LastStatus == "user_lost" || LastStatus == "draw" || LastStatus == "abandoned")
            {
                OnInfo?.Invoke($"Fin de partie : {LastStatus}.");
                OnGameOver?.Invoke();
            }

            _busy = false;
        }
    }
}
