using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

namespace CoachChess.Concepts.TheTape
{
    [RequireComponent(typeof(UIDocument))]
    public class MarkerInteraction : MonoBehaviour
    {
        [SerializeField] Camera scrollCam;
        [SerializeField] float raycastDist = 200f;

        UIDocument _doc;
        VisualElement _card;
        Label _date, _opening, _opponent, _result, _stats;

        GameMarker _hovered;

        void OnEnable()
        {
            _doc = GetComponent<UIDocument>();
            var root = _doc.rootVisualElement;
            _card     = root.Q<VisualElement>("hover-card");
            _date     = root.Q<Label>("hc-date");
            _opening  = root.Q<Label>("hc-opening");
            _opponent = root.Q<Label>("hc-opponent");
            _result   = root.Q<Label>("hc-result");
            _stats    = root.Q<Label>("hc-stats");
            if (_card != null) _card.style.opacity = 0f;
        }

        void Update()
        {
            var mouse = Mouse.current;
            if (mouse == null || scrollCam == null) return;

            Vector2 mp = mouse.position.ReadValue();
            Ray ray = scrollCam.ScreenPointToRay(mp);
            GameMarker hit = null;
            if (Physics.Raycast(ray, out var info, raycastDist))
                hit = info.collider.GetComponentInParent<GameMarker>();

            if (hit != _hovered)
            {
                _hovered?.Highlight(false);
                _hovered = hit;
                _hovered?.Highlight(true);
                if (_hovered != null) ShowCard(_hovered.Summary);
                else HideCard();
            }

            if (_hovered != null && _card != null)
            {
                _card.style.left = mp.x + 18f;
                _card.style.top = (Screen.height - mp.y) - 90f;
            }

            if (_hovered != null && mouse.leftButton.wasReleasedThisFrame)
            {
                if (mouse.delta.ReadValue().sqrMagnitude < 4f)
                    OnMarkerClicked(_hovered.Summary);
            }
        }

        void ShowCard(GameSummary s)
        {
            if (_card == null || s == null) return;
            _card.style.opacity = 1f;
            if (_date != null)     _date.text = s.played_at != null ? s.played_at.Substring(0, 10) : "—";
            if (_opening != null)  _opening.text = s.opening_name ?? (s.eco ?? "");
            if (_opponent != null) _opponent.text = $"vs {s.opponent ?? "?"}  ({s.opponent_rating?.ToString() ?? "—"})";
            if (_result != null)   _result.text = $"{s.color} · {s.result}  ·  {s.rating_mine?.ToString() ?? "—"}";
            if (_stats != null)    _stats.text = $"{s.ply_count} coups  ·  {s.blunders} blunders  ·  {s.mistakes} mistakes";
        }

        void HideCard()
        {
            if (_card != null) _card.style.opacity = 0f;
        }

        void OnMarkerClicked(GameSummary s)
        {
            PlayerPrefs.SetInt("loaded_game_id", s.id);
            PlayerPrefs.Save();
            SceneManager.LoadScene("Lab_Analysis");
        }
    }
}
