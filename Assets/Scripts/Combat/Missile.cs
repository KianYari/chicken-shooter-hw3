using UnityEngine;

namespace ChickenShooter
{
    // Screen clearing bomb: flies to the middle of the screen and destroys every hazard.
    public class Missile : MonoBehaviour
    {
        [SerializeField] float speed = 12f;
        [SerializeField] PooledEffect explosionPrefab;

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

            // Walk backwards because destroyed hazards leave the list.
            for (int i = Hazard.Active.Count - 1; i >= 0; i--)
                Hazard.Active[i].HitByBomb();

            GetComponent<PooledObject>().Release();
        }
    }
}
