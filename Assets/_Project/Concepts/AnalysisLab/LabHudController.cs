using UnityEngine;
using UnityEngine.UIElements;

namespace CoachChess.Concepts.AnalysisLab
{
    [RequireComponent(typeof(UIDocument))]
    public class LabHudController : MonoBehaviour
    {
        [SerializeField] GameLoader loader;
        [SerializeField] ReplayController replay;

        UIDocument _doc;
        Label _opening, _players, _currentMove, _evalText;
        VisualElement _evalWhite, _evalBlack, _timeline;

        void OnEnable()
        {
            _doc = GetComponent<UIDocument>();
            var root = _doc.rootVisualElement;
            _opening = root.Q<Label>("opening");
            _players = root.Q<Label>("players");
            _currentMove = root.Q<Label>("current-move");
            _evalText = root.Q<Label>("eval-text");
            _evalWhite = root.Q<VisualElement>("eval-white");
            _evalBlack = root.Q<VisualElement>("eval-black");
            _timeline = root.Q<VisualElement>("timeline");

            if (loader != null) loader.OnLoaded += OnLoaded;
            if (replay != null)
            {
                replay.OnMovePlayed += OnMovePlayed;
                replay.OnReady += OnReady;
            }
        }

        void OnDisable()
        {
            if (loader != null) loader.OnLoaded -= OnLoaded;
            if (replay != null)
            {
                replay.OnMovePlayed -= OnMovePlayed;
                replay.OnReady -= OnReady;
            }
        }

        void OnLoaded(AnalyzedGame g)
        {
            _opening.text = g.opening_name ?? "Partie";
            _players.text = $"{g.white ?? "?"} vs {g.black ?? "?"}   ·   {g.result}";

            _timeline.Clear();
            for (int i = 0; i < g.moves.Length; i++)
            {
                var tick = new VisualElement();
                tick.AddToClassList("tl-tick");
                string q = g.moves[i].quality;
                if (!string.IsNullOrEmpty(q)) tick.AddToClassList("tl-tick--" + q);
                _timeline.Add(tick);
            }
            HighlightCurrent(0);
            UpdateEval(null, null);
        }

        void OnReady()
        {
            _currentMove.text = "Position de départ";
        }

        void OnMovePlayed(AnalyzedMove m, int ply)
        {
            HighlightCurrent(ply);
            if (m == null)
            {
                _currentMove.text = "Position de départ";
                UpdateEval(null, null);
                return;
            }
            string mv = m.is_white ? $"{m.move_number}. {m.san}" : $"{m.move_number}... {m.san}";
            if (!string.IsNullOrEmpty(m.quality) && m.quality != "best" && m.quality != "good" && m.quality != "book")
                mv += $"   [{m.quality}]";
            _currentMove.text = mv;
            UpdateEval(m.eval_cp, m.eval_mate);
        }

        void HighlightCurrent(int ply)
        {
            for (int i = 0; i < _timeline.childCount; i++)
            {
                var tick = _timeline[i];
                if (i == ply - 1) tick.AddToClassList("tl-tick--current");
                else tick.RemoveFromClassList("tl-tick--current");
            }
        }

        void UpdateEval(int? cp, int? mate)
        {
            float pawns = 0f;
            if (mate.HasValue) pawns = mate.Value > 0 ? 6f : -6f;
            else if (cp.HasValue) pawns = Mathf.Clamp(cp.Value / 100f, -6f, 6f);

            float k = Mathf.InverseLerp(-6f, 6f, pawns);
            _evalWhite.style.height = new Length(k * 100f, LengthUnit.Percent);
            _evalBlack.style.height = new Length((1f - k) * 100f, LengthUnit.Percent);

            if (mate.HasValue) _evalText.text = $"M{Mathf.Abs(mate.Value)}";
            else if (cp.HasValue) _evalText.text = (cp.Value >= 0 ? "+" : "") + (cp.Value / 100f).ToString("F2");
            else _evalText.text = "—";
        }
    }
}
