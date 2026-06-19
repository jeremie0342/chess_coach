using UnityEngine;

namespace CoachChess.Concepts.LivingCoach
{
    public enum CoachMood { Calm, Curious, Concerned, Proud }

    public class CoachController : MonoBehaviour
    {
        [Header("Core")]
        [SerializeField] Transform core;
        [SerializeField] Transform[] satellites;

        [Header("Breathing")]
        [SerializeField] float breatheAmplitude = 0.06f;
        [SerializeField] float breatheSpeed = 0.8f;

        [Header("Rotation")]
        [SerializeField] float coreRotationSpeed = 8f;
        [SerializeField] float satelliteOrbitSpeed = 22f;
        [SerializeField] float satelliteRadius = 0.85f;
        [SerializeField] float satelliteYAmplitude = 0.18f;

        [Header("Mood lighting")]
        [SerializeField] Light moodLight;
        [SerializeField] Color calmColor = new Color(0.831f, 0.694f, 0.478f, 1f);
        [SerializeField] Color curiousColor = new Color(0.486f, 0.717f, 0.788f, 1f);
        [SerializeField] Color concernedColor = new Color(0.604f, 0.545f, 0.769f, 1f);
        [SerializeField] Color proudColor = new Color(0.96f, 0.82f, 0.55f, 1f);

        Vector3 _coreBasePos;
        float _t;
        CoachMood _mood = CoachMood.Calm;

        void Awake()
        {
            if (core != null) _coreBasePos = core.localPosition;
        }

        void Update()
        {
            _t += Time.deltaTime;

            if (core != null)
            {
                float k = Mathf.Sin(_t * breatheSpeed * Mathf.PI * 2f);
                core.localPosition = _coreBasePos + Vector3.up * (k * breatheAmplitude);
                core.Rotate(Vector3.up * (coreRotationSpeed * Time.deltaTime), Space.Self);
            }

            if (satellites != null)
            {
                for (int i = 0; i < satellites.Length; i++)
                {
                    if (satellites[i] == null) continue;
                    float phase = (i / (float)satellites.Length) * Mathf.PI * 2f;
                    float angle = (_t * satelliteOrbitSpeed * Mathf.Deg2Rad) + phase;
                    float x = Mathf.Cos(angle) * satelliteRadius;
                    float z = Mathf.Sin(angle) * satelliteRadius;
                    float y = Mathf.Sin(_t * 1.2f + phase) * satelliteYAmplitude;
                    satellites[i].localPosition = new Vector3(x, y, z);
                    satellites[i].Rotate(Vector3.one * (35f * Time.deltaTime), Space.Self);
                }
            }
        }

        public void SetMood(CoachMood mood)
        {
            _mood = mood;
            if (moodLight == null) return;
            moodLight.color = mood switch
            {
                CoachMood.Curious => curiousColor,
                CoachMood.Concerned => concernedColor,
                CoachMood.Proud => proudColor,
                _ => calmColor
            };
        }

        public CoachMood CurrentMood => _mood;
    }
}
