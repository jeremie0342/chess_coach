using UnityEngine;
using UnityEngine.InputSystem;
using CoachChess;
using CoachChess.Board;

namespace CoachChess.Concepts.MissionControl
{
    public class SquareInteraction : MonoBehaviour
    {
        [SerializeField] Camera cam;
        [SerializeField] PlayController play;
        [SerializeField] BoardController board;
        [SerializeField] float raycastDist = 200f;
        [SerializeField] Color selectHighlight = new Color(0.94f, 0.78f, 0.36f, 1f);

        (int file, int rank)? _selected;
        Material _selectedMat;
        Color _selectedBase;

        void Update()
        {
            var mouse = Mouse.current;
            var kb = Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame)
            {
                SceneRouter.Instance?.GoHub();
                return;
            }
            if (mouse == null || cam == null) return;
            if (!mouse.leftButton.wasReleasedThisFrame) return;
            if (mouse.delta.ReadValue().sqrMagnitude > 9f) return; // ignore drags

            Vector2 mp = mouse.position.ReadValue();
            var ray = cam.ScreenPointToRay(mp);
            if (!Physics.Raycast(ray, out var hit, raycastDist)) return;
            string n = hit.collider.gameObject.name;
            if (!n.StartsWith("sq_")) return;

            int file = n[3] - 'a';
            int rank = n[4] - '1';
            if (file < 0 || file > 7 || rank < 0 || rank > 7) return;

            if (_selected == null)
            {
                Highlight(file, rank, true);
                _selected = (file, rank);
            }
            else
            {
                var (ff, fr) = _selected.Value;
                Highlight(ff, fr, false);
                _selected = null;
                if (ff == file && fr == rank) return; // deselect
                string uci = $"{(char)('a' + ff)}{fr + 1}{(char)('a' + file)}{rank + 1}";
                // Default promotion to queen if pawn reaches last rank
                if ((rank == 7 || rank == 0)) uci += "q";
                StartCoroutine(play.SubmitMove(uci));
            }
        }

        void Highlight(int file, int rank, bool on)
        {
            if (board == null || board.Squares == null) return;
            var t = board.Squares[file, rank];
            if (t == null) return;
            var rend = t.GetComponent<Renderer>();
            if (rend == null) return;
            if (on)
            {
                _selectedMat = rend.material;
                _selectedBase = _selectedMat.HasProperty("_EmissionColor") ? _selectedMat.GetColor("_EmissionColor") : Color.black;
                _selectedMat.EnableKeyword("_EMISSION");
                _selectedMat.SetColor("_EmissionColor", selectHighlight * 1.4f);
            }
            else if (_selectedMat != null)
            {
                _selectedMat.SetColor("_EmissionColor", _selectedBase);
                _selectedMat = null;
            }
        }
    }
}
