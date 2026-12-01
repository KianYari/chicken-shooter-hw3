using UnityEngine;

namespace ChickenShooter
{
    // A particle burst with its sound and screen shake. Returns to the pool when it is over.
    [RequireComponent(typeof(ParticleSystem))]
    public class PooledEffect : MonoBehaviour
    {
        [SerializeField] AudioClip sound;
        [SerializeField] float shake;

        void OnEnable()
        {
            ParticleSystem particles = GetComponent<ParticleSystem>();
            particles.Clear(true);
            particles.Play(true);

            GameManager.Instance.Audio.Play(sound);
            if (shake > 0f && CameraShake.Instance != null) CameraShake.Instance.Shake(shake);
        }

        // Sent by Unity because the particle system uses Stop Action = Callback.
        void OnParticleSystemStopped() => GetComponent<PooledObject>().Release();
    }
}
