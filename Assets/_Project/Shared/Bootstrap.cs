using System.Collections;
using UnityEngine;
using CoachChess.Api;

namespace CoachChess
{
    /// <summary>
    /// Entry-point de la scene Boot. Verifie /health du backend
    /// puis route vers le Hub_LivingCoach.
    /// </summary>
    public class Bootstrap : MonoBehaviour
    {
        [SerializeField] private float minSplashSeconds = 0.5f;
        [SerializeField] private bool autoGoHub = true;

        IEnumerator Start()
        {
            Debug.Log("[Bootstrap] starting...");

            if (CoachClient.Instance == null)
            {
                Debug.LogError("[Bootstrap] CoachClient.Instance is null. Add a CoachClient to the scene.");
                yield break;
            }
            if (SceneRouter.Instance == null)
            {
                Debug.LogError("[Bootstrap] SceneRouter.Instance is null. Add a SceneRouter to the scene.");
                yield break;
            }

            bool backendOk = false;
            yield return CoachClient.Instance.Health(
                onSuccess: json =>
                {
                    backendOk = true;
                    int maxLen = Mathf.Min(json.Length, 100);
                    Debug.Log($"[Bootstrap] backend OK: {json.Substring(0, maxLen)}");
                },
                onError: err => Debug.LogError($"[Bootstrap] backend KO: {err}")
            );

            yield return new WaitForSeconds(minSplashSeconds);

            if (!autoGoHub)
            {
                Debug.Log("[Bootstrap] autoGoHub disabled, staying here.");
                yield break;
            }

            if (backendOk)
            {
                Debug.Log("[Bootstrap] routing to Hub_LivingCoach");
                SceneRouter.Instance.GoHub();
            }
            else
            {
                Debug.LogWarning("[Bootstrap] backend unreachable, staying on Boot.");
            }
        }
    }
}
