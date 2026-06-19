using System;
using System.Collections;
using UnityEngine;
using Newtonsoft.Json;
using CoachChess.Api;

namespace CoachChess.Concepts.AnalysisLab
{
    [Serializable]
    public class AnalyzedMove
    {
        public int ply;
        public int move_number;
        public bool is_white;
        public string san;
        public string uci;
        public string fen_before;
        public string fen_after;
        public int? eval_cp;
        public int? eval_mate;
        public string quality;
        public int? cp_loss;
        public string best_uci;
        public string best_san;
        public string[] tags;
        public string coach_comment;
    }

    [Serializable]
    public class AnalyzedGame
    {
        public int id;
        public string starting_fen;
        public string white;
        public string black;
        public string result;
        public string eco;
        public string opening_name;
        public AnalyzedMove[] moves;
    }

    public class GameLoader : MonoBehaviour
    {
        [Tooltip("Which game id to load. -1 = ask the backend for the most recent imported game.")]
        public int gameId = -1;
        public bool loadOnStart = true;
        public bool includeLlm = true;

        public AnalyzedGame Game { get; private set; }
        public event Action<AnalyzedGame> OnLoaded;
        public event Action<string> OnError;

        IEnumerator Start()
        {
            if (!loadOnStart) yield break;
            yield return Load();
        }

        public IEnumerator Load()
        {
            int targetId = gameId;
            int pref = PlayerPrefs.GetInt("loaded_game_id", -1);
            if (pref > 0)
            {
                targetId = pref;
                PlayerPrefs.DeleteKey("loaded_game_id");
            }
            if (targetId <= 0)
            {
                bool gotLatest = false;
                yield return CoachClient.Instance.Get("/api/v1/games/latest",
                    ok =>
                    {
                        try
                        {
                            var obj = JsonConvert.DeserializeAnonymousType(ok, new { id = 0 });
                            targetId = obj.id;
                            gotLatest = true;
                        }
                        catch { }
                    },
                    err => { });
                if (!gotLatest || targetId <= 0)
                {
                    OnError?.Invoke("No game id available (gameId=-1 and /mobile/latest_game failed)");
                    yield break;
                }
            }

            string path = $"/api/v1/games/{targetId}/analysis.json?include_llm={(includeLlm ? "true" : "false")}";
            yield return CoachClient.Instance.Get(path,
                ok =>
                {
                    Game = JsonConvert.DeserializeObject<AnalyzedGame>(ok);
                    Debug.Log($"[GameLoader] Loaded game {Game.id}: {Game.moves.Length} moves, opening={Game.opening_name}");
                    OnLoaded?.Invoke(Game);
                },
                err =>
                {
                    Debug.LogWarning($"[GameLoader] error: {err}");
                    OnError?.Invoke(err);
                });
        }
    }
}
