using System.Collections;
using UnityEngine;
using Newtonsoft.Json;
using CoachChess.Api;

namespace CoachChess.Concepts.Constellation
{
    public class ConstellationLoader : MonoBehaviour
    {
        [SerializeField] StyleStarsBuilder     starsBuilder;
        [SerializeField] WeaknessPlanetsBuilder planetsBuilder;
        [SerializeField] EloRiverBuilder       riverBuilder;

        public PersonalityDto Personality { get; private set; }
        public WeaknessListDto Weaknesses { get; private set; }
        public ProgressDto Progress { get; private set; }

        public event System.Action OnReady;

        IEnumerator Start() { yield return Load(); }

        public IEnumerator Load()
        {
            yield return CoachClient.Instance.Get("/api/v1/coach/me/personality",
                ok =>
                {
                    Personality = JsonConvert.DeserializeObject<PersonalityDto>(ok);
                    if (starsBuilder != null && Personality?.style != null)
                        starsBuilder.Build(Personality.style);
                },
                err => Debug.LogWarning($"[Constellation] personality: {err}"));

            yield return CoachClient.Instance.Get("/api/v1/player/me/weaknesses?min_severity=0.0",
                ok =>
                {
                    Weaknesses = JsonConvert.DeserializeObject<WeaknessListDto>(ok);
                    if (planetsBuilder != null && Weaknesses != null)
                        planetsBuilder.Build(Weaknesses.weaknesses);
                },
                err => Debug.LogWarning($"[Constellation] weaknesses: {err}"));

            yield return CoachClient.Instance.Get("/api/v1/coach/me/progress?days=90",
                ok =>
                {
                    Progress = JsonConvert.DeserializeObject<ProgressDto>(ok);
                    if (riverBuilder != null && Progress?.series != null)
                        riverBuilder.Build(Progress.series);
                },
                err => Debug.LogWarning($"[Constellation] progress: {err}"));

            OnReady?.Invoke();
        }
    }
}
