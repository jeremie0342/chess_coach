using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using Newtonsoft.Json.Linq;
using CoachChess;
using CoachChess.Api;
using CoachChess.Tts;

namespace CoachChess.Concepts.LivingCoach
{
    [RequireComponent(typeof(UIDocument))]
    public class HubPanelController : MonoBehaviour
    {
        [SerializeField] CoachController coach;
        UIDocument _doc;
        Label _title, _sub, _rating, _games7d, _cards, _puzzles, _status;
        VisualElement _weaknessList;

        IEnumerator Start()
        {
            _doc = GetComponent<UIDocument>();
            var root = _doc.rootVisualElement;

            _title       = root.Q<Label>("greeting-title");
            _sub         = root.Q<Label>("greeting-sub");
            _rating      = root.Q<Label>("stat-rating");
            _games7d     = root.Q<Label>("stat-games7d");
            _cards       = root.Q<Label>("stat-cards");
            _puzzles     = root.Q<Label>("stat-puzzles");
            _weaknessList = root.Q<VisualElement>("weaknesses-list");
            _status      = root.Q<Label>("status");

            root.Q<Button>("btn-lab")?.RegisterCallback<ClickEvent>(_ => SceneRouter.Instance?.GoLabAnalysis());
            root.Q<Button>("btn-tape")?.RegisterCallback<ClickEvent>(_ => SceneRouter.Instance?.GoTape());
            root.Q<Button>("btn-constellation")?.RegisterCallback<ClickEvent>(_ => SceneRouter.Instance?.GoConstellation());
            root.Q<Button>("btn-mission")?.RegisterCallback<ClickEvent>(_ => SceneRouter.Instance?.GoMissionControl());

            _title.text = "Bonjour.";
            _sub.text = "Chargement du tableau de bord...";

            yield return CoachClient.Instance.Get("/api/v1/mobile/home",
                ok =>
                {
                    var j = JObject.Parse(ok);
                    string name = (string)j["username"] ?? "joueur";
                    _title.text = $"Bonjour {name}.";
                    _sub.text = "Voici l'état du jour.";

                    _rating.text  = j["rating_rapid"]?.Type == JTokenType.Null ? "—" : j.Value<int?>("rating_rapid").ToString();
                    _games7d.text = j.Value<int>("games_7d").ToString();
                    _cards.text   = j.Value<int>("cards_due").ToString();
                    _puzzles.text = j.Value<int>("puzzles_due").ToString();

                    _weaknessList.Clear();
                    var arr = j["top_weaknesses"] as JArray;
                    if (arr != null && arr.Count > 0)
                    {
                        foreach (var w in arr)
                        {
                            string cat = (string)w["category"] ?? "?";
                            float sev = w["severity"]?.Value<float>() ?? 0f;
                            var lbl = new Label($"• {cat}   ({sev:F2})");
                            lbl.AddToClassList("weakness-item");
                            _weaknessList.Add(lbl);
                        }
                    }
                    else
                    {
                        var lbl = new Label("• Aucune faiblesse détectée pour l'instant.");
                        lbl.AddToClassList("weakness-item");
                        _weaknessList.Add(lbl);
                    }

                    _status.text = "Connecté au backend coach_chess.";

                    int cardsDue = j.Value<int>("cards_due");
                    int puzzlesDue = j.Value<int>("puzzles_due");
                    var mood = (cardsDue + puzzlesDue) > 30 ? CoachMood.Concerned
                             : (arr != null && arr.Count > 0) ? CoachMood.Curious
                             : CoachMood.Calm;
                    if (coach != null) coach.SetMood(mood);

                    string greeting = $"Bonjour {name}. Tu as {cardsDue} cartes à réviser et {puzzlesDue} puzzles en attente.";
                    if (TtsBridge.Instance != null) TtsBridge.Instance.Speak(greeting);
                },
                err =>
                {
                    _sub.text = "Backend injoignable.";
                    _status.text = $"Erreur : {err}";
                });
        }
    }
}
