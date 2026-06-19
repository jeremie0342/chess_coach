using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace CoachChess.Concepts.Constellation
{
    [RequireComponent(typeof(UIDocument))]
    public class ConstellationInteraction : MonoBehaviour
    {
        [SerializeField] Camera orbitCam;
        [SerializeField] ConstellationLoader loader;
        [SerializeField] float raycastDist = 200f;

        UIDocument _doc;
        VisualElement _card;
        Label _title, _value, _meta;
        GameObject _hovered;

        void OnEnable()
        {
            _doc = GetComponent<UIDocument>();
            var root = _doc.rootVisualElement;
            _card = root.Q<VisualElement>("detail-card");
            _title = root.Q<Label>("dc-title");
            _value = root.Q<Label>("dc-value");
            _meta  = root.Q<Label>("dc-meta");
            if (_card != null) _card.style.opacity = 0f;
        }

        void Update()
        {
            var mouse = Mouse.current;
            if (mouse == null || orbitCam == null) return;
            Vector2 mp = mouse.position.ReadValue();
            var ray = orbitCam.ScreenPointToRay(mp);
            GameObject hit = null;
            if (Physics.Raycast(ray, out var info, raycastDist))
                hit = info.collider.gameObject;
            if (hit != _hovered)
            {
                _hovered = hit;
                if (_hovered != null) Show(_hovered);
                else Hide();
            }
            if (_hovered != null && _card != null)
            {
                _card.style.left = mp.x + 18f;
                _card.style.top = (Screen.height - mp.y) - 80f;
            }
        }

        void Show(GameObject go)
        {
            if (_card == null) return;
            var star = go.GetComponentInParent<StarMeta>();
            var planet = go.GetComponentInParent<PlanetMeta>();
            if (star != null)
            {
                _title.text = star.label.Replace("_", " ");
                _value.text = $"{star.value:F2}";
                _meta.text = "Dimension de style";
                _card.style.opacity = 1f;
                return;
            }
            if (planet != null)
            {
                _title.text = planet.category.Replace("_", " ");
                _value.text = $"sévérité {planet.severity:F2}";
                _meta.text = $"{planet.occurrences} occurrences" + (string.IsNullOrEmpty(planet.phase) ? "" : $"  ·  {planet.phase}");
                _card.style.opacity = 1f;
                return;
            }
            Hide();
        }

        void Hide()
        {
            if (_card != null) _card.style.opacity = 0f;
        }
    }
}
