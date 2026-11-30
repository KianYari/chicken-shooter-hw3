using UnityEngine;

namespace ChickenShooter
{
    // Falls from some chickens and raises the weapon power by one step.
    public class GiftBox : MonoBehaviour
    {
        [SerializeField] float fallSpeed = 2.5f;
        [SerializeField] int scoreValue = 50;

        void Update()
        {
            transform.position += Vector3.down * (fallSpeed * Time.deltaTime);
            if (ScreenBounds.IsOutside(transform.position, 1f)) GetComponent<PooledObject>().Release();
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            PooledObject pooled = GetComponent<PooledObject>();
            if (!pooled.InUse || !other.TryGetComponent(out PlayerHealth _)) return;

            PlayerStats stats = GameManager.Instance.Stats;
            stats.UpgradePower();
            stats.AddScore(scoreValue);
            pooled.Release();
        }
    }
}
