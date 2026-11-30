using UnityEngine;

namespace ChickenShooter
{
    // A particle burst that returns to the pool when it is over.
    [RequireComponent(typeof(ParticleSystem))]
    public class PooledEffect : MonoBehaviour
    {
        void OnEnable()
        {
            ParticleSystem particles = GetComponent<ParticleSystem>();
            particles.Clear(true);
            particles.Play(true);
        }

        // Sent by Unity because the particle system uses Stop Action = Callback.
        void OnParticleSystemStopped() => GetComponent<PooledObject>().Release();
    }
}
