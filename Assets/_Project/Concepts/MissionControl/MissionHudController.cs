using UnityEngine;
using UnityEngine.UIElements;
using CoachChess.Tts;

namespace CoachChess.Concepts.MissionControl
{
    [RequireComponent(typeof(UIDocument))]
    public class MissionHudController : MonoBehaviour
    {
        [SerializeField] PlayController play;
        [SerializeField] bool speakStockfishMoves = false;

        UIDocument _doc;
        VisualElement _evalWhite, _evalBlack, _feed;
        Label _evalText, _status;

        void OnEnable()
        {
            _doc = GetComponent<UIDocument>();
            var root = _doc.rootVisualElement;
            _evalWhite = root.Q<VisualElement>("eval-white");
            _evalBlack = root.Q<VisualElement>("eval-black");
            _evalText  = root.Q<Label>("eval-text");
            _status    = root.Q<Label>("status");
            _feed      = root.Q<VisualElement>("feed");

            if (play != null)
            {
                play.OnInfo += HandleInfo;
                play.OnEval += HandleEval;
                play.OnGameOver += HandleGameOver;
            }
        }

        void OnDisable()
        {
            if (play != null)
            {
                play.OnInfo -= HandleInfo;
                play.OnEval -= HandleEval;
                play.OnGameOver -= HandleGameOver;
            }
        }

        void HandleInfo(string text)
        {
            if (_status != null) _status.text = text;
            if (_feed != null)
            {
                var lbl = new Label(text);
                lbl.AddToClassList("cf-item");
                _feed.Insert(0, lbl);
                if (_feed.childCount > 40) _feed.RemoveAt(_feed.childCount - 1);
            }
            if (speakStockfishMoves && TtsBridge.Instance != null)
            {
                if (text.StartsWith("Stockfish joue") || text.StartsWith("Fin de partie"))
                    TtsBridge.Instance.Speak(text);
            }
        }

        void HandleEval(int? cp, int? mate)
        {
            float pawns = 0f;
            if (mate.HasValue) pawns = mate.Value > 0 ? 6f : -6f;
            else if (cp.HasValue) pawns = Mathf.Clamp(cp.Value / 100f, -6f, 6f);

            float k = Mathf.InverseLerp(-6f, 6f, pawns);
            if (_evalWhite != null) _evalWhite.style.height = new Length(k * 100f, LengthUnit.Percent);
            if (_evalBlack != null) _evalBlack.style.height = new Length((1f - k) * 100f, LengthUnit.Percent);
            if (_evalText != null)
            {
                if (mate.HasValue)        _evalText.text = $"M{Mathf.Abs(mate.Value)}";
                else if (cp.HasValue)     _evalText.text = (cp.Value >= 0 ? "+" : "") + (cp.Value / 100f).ToString("F2");
                else                      _evalText.text = "—";
            }
        }

        void HandleGameOver()
        {
            if (TtsBridge.Instance != null)
                TtsBridge.Instance.Speak("Partie terminée. Bien joué.");
        }
    }
}
