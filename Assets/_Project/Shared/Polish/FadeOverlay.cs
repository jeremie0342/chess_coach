using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

namespace CoachChess.Polish
{
    public class FadeOverlay : MonoBehaviour
    {
        static FadeOverlay _instance;
        public static FadeOverlay Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<FadeOverlay>();
                    if (_instance == null)
                    {
                        var go = new GameObject("FadeOverlay (auto)");
                        _instance = go.AddComponent<FadeOverlay>();
                    }
                }
                return _instance;
            }
        }

        [SerializeField] PanelSettings panelSettings;
        [SerializeField] float defaultDuration = 0.45f;

        UIDocument _doc;
        VisualElement _veil;
        Coroutine _running;

        void Awake()
        {
            if (_instance != null && _instance != this) { Destroy(gameObject); return; }
            _instance = this;
            DontDestroyOnLoad(gameObject);

            _doc = GetComponent<UIDocument>();
            if (_doc == null) _doc = gameObject.AddComponent<UIDocument>();
            if (_doc.panelSettings == null && panelSettings != null) _doc.panelSettings = panelSettings;
            if (_doc.panelSettings == null)
            {
                var ps = Resources.Load<PanelSettings>("DefaultPanelSettings");
                if (ps == null)
                {
                    ps = UnityEngine.ScriptableObject.CreateInstance<PanelSettings>();
                    ps.scaleMode = PanelScaleMode.ScaleWithScreenSize;
                    ps.referenceResolution = new Vector2Int(1920, 1080);
                }
                _doc.panelSettings = ps;
            }

            _veil = new VisualElement
            {
                style =
                {
                    position = Position.Absolute,
                    left = 0, right = 0, top = 0, bottom = 0,
                    backgroundColor = new StyleColor(new Color(0f, 0f, 0f, 1f)),
                    opacity = 0f,
                }
            };
            _veil.pickingMode = PickingMode.Ignore;
            _doc.rootVisualElement.Add(_veil);
            // High sorting order so it overlays everything
            if (_doc.panelSettings != null) _doc.panelSettings.sortingOrder = 9999;
        }

        public Coroutine FadeIn(float? duration = null)  => Run(0f, 1f, duration ?? defaultDuration);
        public Coroutine FadeOut(float? duration = null) => Run(1f, 0f, duration ?? defaultDuration);

        public Coroutine LoadSceneWithFade(string sceneName, float? duration = null)
        {
            return StartCoroutine(LoadSceneRoutine(sceneName, duration ?? defaultDuration));
        }

        IEnumerator LoadSceneRoutine(string sceneName, float duration)
        {
            yield return Run(_veil.style.opacity.value, 1f, duration);
            yield return null;
            UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
            yield return null;
            yield return Run(1f, 0f, duration);
        }

        Coroutine Run(float from, float to, float duration)
        {
            if (_running != null) StopCoroutine(_running);
            _running = StartCoroutine(FadeRoutine(from, to, duration));
            return _running;
        }

        IEnumerator FadeRoutine(float from, float to, float duration)
        {
            float t = 0f;
            while (t < duration)
            {
                float k = duration > 0f ? t / duration : 1f;
                _veil.style.opacity = Mathf.SmoothStep(from, to, k);
                t += Time.unscaledDeltaTime;
                yield return null;
            }
            _veil.style.opacity = to;
            _running = null;
        }
    }
}
