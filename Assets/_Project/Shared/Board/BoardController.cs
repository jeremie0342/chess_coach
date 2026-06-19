using UnityEngine;
using CoachChess.Settings;

namespace CoachChess.Board
{
    /// <summary>
    /// Genere proceduralement un board 8x8 a partir d'une StyleConfig.
    /// Origine (0,0,0) coin a1. Une case = 1x1 unite Unity.
    /// </summary>
    public class BoardController : MonoBehaviour
    {
        [SerializeField] private StyleConfig style;
        [SerializeField] private float squareSize = 1f;
        [SerializeField] private float squareHeight = 0.05f;

        public Transform[,] Squares { get; private set; }

        void Awake() => Generate();

        public void Generate()
        {
            // Nettoyer si on regenere
            if (Squares != null)
            {
                foreach (Transform child in transform)
                    Destroy(child.gameObject);
            }
            Squares = new Transform[8, 8];

            var parent = new GameObject("Squares").transform;
            parent.SetParent(transform, false);

            var shader = Shader.Find("Universal Render Pipeline/Lit");
            var darkColor  = style != null ? style.surface : new Color(0.08f, 0.09f, 0.13f);
            var lightShift = new Color(0.06f, 0.06f, 0.06f, 0f);
            var lightColor = darkColor + lightShift;

            for (int file = 0; file < 8; file++)
            for (int rank = 0; rank < 8; rank++)
            {
                var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.name = $"sq_{(char)('a' + file)}{rank + 1}";
                cube.transform.SetParent(parent, false);
                cube.transform.localPosition = new Vector3(
                    file * squareSize,
                    -squareHeight / 2f,
                    rank * squareSize
                );
                cube.transform.localScale = new Vector3(squareSize, squareHeight, squareSize);

                bool isLight = (file + rank) % 2 == 1;
                var mat = new Material(shader);
                mat.color = isLight ? lightColor : darkColor;
                cube.GetComponent<Renderer>().sharedMaterial = mat;

                Squares[file, rank] = cube.transform;
            }
        }

        /// <summary>Position monde du centre d'une case (file 0..7, rank 0..7).</summary>
        public Vector3 SquareCenter(int file, int rank, float yOffset = 0.15f)
        {
            return Squares[file, rank].localPosition
                 + new Vector3(0, squareHeight / 2f + yOffset, 0);
        }

        public void PulseSquare(int file, int rank, Color color, float duration = 1.6f)
        {
            if (Squares == null || file < 0 || file > 7 || rank < 0 || rank > 7) return;
            var t = Squares[file, rank];
            if (t == null) return;
            var rend = t.GetComponent<Renderer>();
            if (rend == null) return;
            StartCoroutine(PulseRoutine(rend, color, duration));
        }

        System.Collections.IEnumerator PulseRoutine(Renderer rend, Color color, float duration)
        {
            var mat = rend.material;
            mat.EnableKeyword("_EMISSION");
            Color baseEmission = mat.HasProperty("_EmissionColor") ? mat.GetColor("_EmissionColor") : Color.black;
            float t = 0f;
            while (t < duration)
            {
                float k = Mathf.Sin(t * 7f) * 0.5f + 0.5f;
                k *= Mathf.Clamp01(1f - t / duration);
                mat.SetColor("_EmissionColor", color * (k * 3f));
                t += Time.deltaTime;
                yield return null;
            }
            mat.SetColor("_EmissionColor", baseEmission);
        }
    }
}
