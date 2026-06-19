using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace CoachChess.Api
{
    /// <summary>
    /// REST client singleton pour le backend coach_chess (FastAPI).
    /// Auth via X-API-Key. Coroutines-based pour rester simple.
    /// </summary>
    public class CoachClient : MonoBehaviour
    {
        static CoachClient _instance;
        public static CoachClient Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<CoachClient>();
                    if (_instance == null)
                    {
                        var go = new GameObject("CoachClient (auto)");
                        _instance = go.AddComponent<CoachClient>();
                    }
                }
                return _instance;
            }
        }

        [SerializeField] private string baseUrl = "http://127.0.0.1:8765";
        [SerializeField] private string apiKey  = "coach-local-dev";
        [SerializeField] private float timeoutSec = 30f;

        public string BaseUrl => baseUrl;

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

        public IEnumerator Get(string path, Action<string> onSuccess, Action<string> onError = null)
        {
            using var req = UnityWebRequest.Get($"{baseUrl}{path}");
            req.SetRequestHeader("X-API-Key", apiKey);
            req.timeout = (int)timeoutSec;
            yield return req.SendWebRequest();
            if (req.result != UnityWebRequest.Result.Success)
                onError?.Invoke(req.error);
            else
                onSuccess?.Invoke(req.downloadHandler.text);
        }

        public IEnumerator Post(string path, string jsonBody, Action<string> onSuccess, Action<string> onError = null)
        {
            using var req = new UnityWebRequest($"{baseUrl}{path}", "POST");
            byte[] body = Encoding.UTF8.GetBytes(jsonBody ?? "{}");
            req.uploadHandler = new UploadHandlerRaw(body);
            req.downloadHandler = new DownloadHandlerBuffer();
            req.SetRequestHeader("Content-Type", "application/json");
            req.SetRequestHeader("X-API-Key", apiKey);
            req.timeout = (int)timeoutSec;
            yield return req.SendWebRequest();
            if (req.result != UnityWebRequest.Result.Success)
                onError?.Invoke(req.error);
            else
                onSuccess?.Invoke(req.downloadHandler.text);
        }

        /// <summary>Public /health endpoint, no auth.</summary>
        public IEnumerator Health(Action<string> onSuccess, Action<string> onError = null)
        {
            using var req = UnityWebRequest.Get($"{baseUrl}/health");
            req.timeout = (int)timeoutSec;
            yield return req.SendWebRequest();
            if (req.result != UnityWebRequest.Result.Success)
                onError?.Invoke(req.error);
            else
                onSuccess?.Invoke(req.downloadHandler.text);
        }
    }
}
