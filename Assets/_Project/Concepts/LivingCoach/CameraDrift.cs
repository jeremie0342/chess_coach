using UnityEngine;

namespace CoachChess.Concepts.LivingCoach
{
    public class CameraDrift : MonoBehaviour
    {
        [SerializeField] float positionAmplitude = 0.08f;
        [SerializeField] float rotationAmplitude = 0.6f;
        [SerializeField] float speed = 0.12f;
        [SerializeField] Transform lookTarget;

        Vector3 _basePos;
        Quaternion _baseRot;
        float _t;

        void Awake()
        {
            _basePos = transform.localPosition;
            _baseRot = transform.localRotation;
        }

        void Update()
        {
            _t += Time.deltaTime * speed;
            float sx = Mathf.Sin(_t * Mathf.PI * 2f);
            float sy = Mathf.Sin(_t * Mathf.PI * 2f * 0.73f);
            float sz = Mathf.Sin(_t * Mathf.PI * 2f * 0.51f);

            transform.localPosition = _basePos + new Vector3(
                sx * positionAmplitude,
                sy * positionAmplitude * 0.4f,
                sz * positionAmplitude * 0.3f);

            if (lookTarget != null)
            {
                Vector3 toTarget = lookTarget.position - transform.position;
                Quaternion lookRot = Quaternion.LookRotation(toTarget);
                transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, Time.deltaTime * 1.2f);
            }
            else
            {
                transform.localRotation = _baseRot * Quaternion.Euler(
                    sy * rotationAmplitude,
                    sx * rotationAmplitude,
                    0f);
            }
        }
    }
}
