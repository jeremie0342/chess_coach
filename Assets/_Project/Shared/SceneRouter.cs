using UnityEngine;
using UnityEngine.SceneManagement;
using CoachChess.Polish;

namespace CoachChess
{
    /// <summary>
    /// Navigation singleton entre scènes. Persiste avec DontDestroyOnLoad.
    /// </summary>
    public class SceneRouter : MonoBehaviour
    {
        static SceneRouter _instance;
        public static SceneRouter Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<SceneRouter>();
                    if (_instance == null)
                    {
                        var go = new GameObject("SceneRouter (auto)");
                        _instance = go.AddComponent<SceneRouter>();
                    }
                }
                return _instance;
            }
        }

        void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void Go(string sceneName)
        {
            var fade = FadeOverlay.Instance;
            if (fade != null) fade.LoadSceneWithFade(sceneName);
            else SceneManager.LoadScene(sceneName);
        }
        public void GoHub()              => Go("Hub_LivingCoach");
        public void GoLabAnalysis()      => Go("Lab_Analysis");
        public void GoTape()             => Go("Tape_Timeline");
        public void GoConstellation()    => Go("Constellation");
        public void GoMissionControl()   => Go("MissionControl");
    }
}
