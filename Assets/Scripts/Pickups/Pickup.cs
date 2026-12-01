using UnityEngine;

namespace ChickenShooter
{
    // Something that falls from a chicken and helps the ship that catches it.
    public abstract class Pickup : MonoBehaviour
    {
        [SerializeField] float fallSpeed = 2.5f;
        [SerializeField] float spin;
        [SerializeField] int scoreValue = 50;
        [SerializeField] AudioClip collectSound;

        void OnEnable() => transform.rotation = Quaternion.identity;

        void Update()
        {
            transform.position += Vector3.down * (fallSpeed * Time.deltaTime);
            transform.Rotate(0f, 0f, spin * Time.deltaTime);
            if (ScreenBounds.IsOutside(transform.position, 1f)) GetComponent<PooledObject>().Release();
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            PooledObject pooled = GetComponent<PooledObject>();
            if (!pooled.InUse || !other.TryGetComponent(out PlayerHealth _)) return;

            PlayerStats stats = GameManager.Instance.Stats;
            stats.AddScore(scoreValue);
            Apply(stats);
            GameManager.Instance.SaveCheckpoint();
            GameManager.Instance.Audio.Play(collectSound);
            pooled.Release();
        }

        protected abstract void Apply(PlayerStats stats);
    }
}
