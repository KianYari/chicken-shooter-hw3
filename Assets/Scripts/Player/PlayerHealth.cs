using System.Collections;
using UnityEngine;

namespace ChickenShooter
{
    // Takes hits from hazards and blinks while it cannot be hurt.
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] float invincibleTime = 2f;
        [SerializeField] float blinkInterval = 0.1f;
        [SerializeField] SpriteRenderer body;
        [SerializeField] PooledEffect explosionPrefab;
        [SerializeField] PooledEffect hitPrefab;

        public bool Invincible { get; private set; }

        void OnTriggerEnter2D(Collider2D other) => Touch(other);

        // Also checked while overlapping, so standing inside a hazard hurts once the protection ends.
        void OnTriggerStay2D(Collider2D other) => Touch(other);

        void Touch(Collider2D other)
        {
            if (Invincible || !other.TryGetComponent(out Hazard hazard) || !hazard.IsAlive) return;

            hazard.RamPlayer();
            PlayerStats stats = GameManager.Instance.Stats;
            stats.TakeHit();

            if (stats.Lives > 0)
            {
                PoolManager.Instance.Spawn(hitPrefab, transform.position, Quaternion.identity);
                StartCoroutine(Blink());
                return;
            }

            PoolManager.Instance.Spawn(explosionPrefab, transform.position, Quaternion.identity);
            gameObject.SetActive(false);
        }

        IEnumerator Blink()
        {
            Invincible = true;
            for (float t = 0f; t < invincibleTime; t += blinkInterval)
            {
                body.enabled = !body.enabled;
                yield return new WaitForSeconds(blinkInterval);
            }

            body.enabled = true;
            Invincible = false;
        }
    }
}
