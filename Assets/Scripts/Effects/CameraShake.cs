using UnityEngine;

namespace ChickenShooter
{
    // Shakes the camera around its resting place. Stronger requests win over weaker ones.
    public class CameraShake : MonoBehaviour
    {
        public static CameraShake Instance { get; private set; }

        [SerializeField] float fadePerSecond = 1.2f;

        Vector3 rest;

        public float Strength { get; private set; }

        void Awake()
        {
            Instance = this;
            rest = transform.position;
        }

        public void Shake(float strength) => Strength = Mathf.Max(Strength, strength);

        void LateUpdate()
        {
            if (Time.deltaTime <= 0f) return;

            Strength = Mathf.Max(0f, Strength - fadePerSecond * Time.deltaTime);
            transform.position = rest + (Vector3)(Random.insideUnitCircle * Strength);
        }
    }
}
