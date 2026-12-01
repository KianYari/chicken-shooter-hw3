using System.Collections;
using UnityEngine;

namespace ChickenShooter
{
    // Paints the sprite white for a moment when it is hurt.
    [RequireComponent(typeof(SpriteRenderer))]
    public class DamageFlash : MonoBehaviour
    {
        [SerializeField] Material flashMaterial;
        [SerializeField] float duration = 0.05f;
        [Tooltip("Pause before the next flash, so steady fire does not turn the sprite solid white.")]
        [SerializeField] float pause = 0.15f;

        SpriteRenderer body;
        Material normal;
        Coroutine running;

        void Awake()
        {
            body = GetComponent<SpriteRenderer>();
            normal = body.sharedMaterial;
        }

        void OnDisable()
        {
            running = null;
            body.sharedMaterial = normal;
        }

        public void Flash()
        {
            if (running == null) running = StartCoroutine(Run());
        }

        IEnumerator Run()
        {
            body.sharedMaterial = flashMaterial;
            yield return new WaitForSeconds(duration);
            body.sharedMaterial = normal;
            yield return new WaitForSeconds(pause);
            running = null;
        }
    }
}
