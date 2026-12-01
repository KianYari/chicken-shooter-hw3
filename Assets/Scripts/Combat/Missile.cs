using UnityEngine;

namespace ChickenShooter
{
    // Screen clearing bomb: flies to the middle of the screen and hits every hazard.
    // Normal enemies die at once, a boss only loses part of its health.
    public class Missile : MonoBehaviour
    {
        [SerializeField] float speed = 12f;
        [SerializeField] PooledEffect explosionPrefab;
        [SerializeField] Shockwave shockwavePrefab;

        void Update()
        {
            Vector3 target = ScreenBounds.World.center;
            Vector3 toTarget = target - transform.position;

            if (toTarget.magnitude > speed * Time.deltaTime)
            {
                transform.up = toTarget;
                transform.position += toTarget.normalized * (speed * Time.deltaTime);
                return;
            }

            Detonate(target);
        }

        void Detonate(Vector3 at)
        {
            PoolManager.Instance.Spawn(explosionPrefab, at, Quaternion.identity);
            PoolManager.Instance.Spawn(shockwavePrefab, at, Quaternion.identity);

            // A copy, because hazards leave the list while they are destroyed.
            Hazard[] targets = new Hazard[Hazard.Active.Count];
            for (int i = 0; i < targets.Length; i++) targets[i] = Hazard.Active[i];
            foreach (Hazard hazard in targets) hazard.HitByBomb();

            GetComponent<PooledObject>().Release();
        }
    }
}
