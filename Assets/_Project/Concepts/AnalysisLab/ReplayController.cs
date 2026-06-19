using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using CoachChess;
using CoachChess.Board;
using CoachChess.Tts;

namespace CoachChess.Concepts.AnalysisLab
{
    public class ReplayController : MonoBehaviour
    {
        [SerializeField] GameLoader loader;
        [SerializeField] PieceSpawner spawner;
        [SerializeField] BoardController board;

        [SerializeField] float autoplayInterval = 1.6f;
        [SerializeField] float moveDuration = 0.7f;
        [SerializeField] bool speakCoachComments = true;
        [SerializeField] Color blunderColor = new Color(0.86f, 0.24f, 0.24f, 1f);
        [SerializeField] Color mistakeColor = new Color(0.92f, 0.55f, 0.20f, 1f);
        [SerializeField] Color brilliantColor = new Color(0.96f, 0.82f, 0.45f, 1f);

        public int CurrentPly { get; private set; } = 0;
        public AnalyzedMove CurrentMove =>
            (loader?.Game != null && CurrentPly > 0 && CurrentPly <= loader.Game.moves.Length)
                ? loader.Game.moves[CurrentPly - 1] : null;

        public event System.Action<AnalyzedMove, int> OnMovePlayed;
        public event System.Action OnReady;

        bool _busy;
        bool _autoplay;
        float _nextAutoplayAt;

        void OnEnable()
        {
            if (loader != null) loader.OnLoaded += HandleLoaded;
        }
        void OnDisable()
        {
            if (loader != null) loader.OnLoaded -= HandleLoaded;
        }

        void HandleLoaded(AnalyzedGame g)
        {
            spawner.SetPositionFromFen(g.starting_fen);
            CurrentPly = 0;
            OnReady?.Invoke();
            Debug.Log($"[Replay] Ready. Use ←/→ to navigate, Space to autoplay, B for best move preview, Esc back to Hub.");
        }

        void Update()
        {
            if (loader?.Game == null) return;

            var kb = Keyboard.current;
            if (kb == null) return;

            if (kb.rightArrowKey.wasPressedThisFrame) StartCoroutine(GoNext());
            else if (kb.leftArrowKey.wasPressedThisFrame) { if (!_busy) GoPrevInstant(); }
            else if (kb.spaceKey.wasPressedThisFrame) ToggleAutoplay();
            else if (kb.escapeKey.wasPressedThisFrame)
            {
                _autoplay = false;
                SceneRouter.Instance?.GoHub();
            }

            if (_autoplay && !_busy && Time.time >= _nextAutoplayAt)
            {
                if (CurrentPly < loader.Game.moves.Length)
                {
                    StartCoroutine(GoNext());
                    _nextAutoplayAt = Time.time + autoplayInterval;
                }
                else _autoplay = false;
            }
        }

        void ToggleAutoplay()
        {
            _autoplay = !_autoplay;
            _nextAutoplayAt = Time.time;
        }

        IEnumerator GoNext()
        {
            if (_busy) yield break;
            if (CurrentPly >= loader.Game.moves.Length) yield break;
            _busy = true;
            var m = loader.Game.moves[CurrentPly];
            yield return spawner.PlayUci(m.uci, moveDuration);
            CurrentPly++;
            ReactToMove(m);
            OnMovePlayed?.Invoke(m, CurrentPly);
            _busy = false;
        }

        void ReactToMove(AnalyzedMove m)
        {
            if (string.IsNullOrEmpty(m.uci) || m.uci.Length < 4 || board == null) return;
            int tf = m.uci[2] - 'a';
            int tr = m.uci[3] - '1';

            string q = m.quality;
            Color? pulse = q switch
            {
                "blunder"   => blunderColor,
                "miss"      => blunderColor,
                "mistake"   => mistakeColor,
                "inaccuracy"=> mistakeColor,
                "brilliant" => brilliantColor,
                "great"     => brilliantColor,
                _ => (Color?)null
            };
            if (pulse.HasValue) board.PulseSquare(tf, tr, pulse.Value, q == "blunder" || q == "miss" ? 2.2f : 1.4f);

            if (!speakCoachComments) return;
            if ((q == "blunder" || q == "mistake" || q == "miss") && TtsBridge.Instance != null)
            {
                string speech = !string.IsNullOrEmpty(m.coach_comment)
                    ? m.coach_comment
                    : (q == "blunder"
                        ? $"Attention, {m.san} est une gaffe. Mieux valait {m.best_san ?? "un autre coup"}."
                        : q == "miss"
                          ? $"Tu as raté quelque chose ici. {m.best_san} était plus fort."
                          : $"{m.san}, ce coup est imprécis. {m.best_san} était meilleur.");
                TtsBridge.Instance.Speak(speech);
            }
        }

        void GoPrevInstant()
        {
            if (CurrentPly <= 0) return;
            int target = CurrentPly - 1;
            spawner.SetPositionFromFen(loader.Game.starting_fen);
            for (int i = 0; i < target; i++)
                spawner.ApplyUciInstant(loader.Game.moves[i].uci);
            CurrentPly = target;
            OnMovePlayed?.Invoke(CurrentMove, CurrentPly);
        }
    }
}
