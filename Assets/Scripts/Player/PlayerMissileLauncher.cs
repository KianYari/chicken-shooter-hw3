using UnityEngine;

namespace ChickenShooter
{
    [RequireComponent(typeof(PlayerInputReader))]
    public class PlayerMissileLauncher : MonoBehaviour
    {
        [SerializeField] Missile missilePrefab;
        [SerializeField] AudioClip launchSound;

        PlayerInputReader input;
        Missile inFlight;

        void Awake() => input = GetComponent<PlayerInputReader>();

        void OnEnable() => input.MissilePressed += Launch;

        void OnDisable() => input.MissilePressed -= Launch;

        void Launch()
        {
            // One missile at a time, so a double press does not waste the second one.
            if (inFlight != null && inFlight.isActiveAndEnabled) return;
            if (!GameManager.Instance.Stats.TryUseMissile()) return;

            GameManager.Instance.SaveCheckpoint();

            inFlight = PoolManager.Instance.Spawn(missilePrefab, transform.position, Quaternion.identity);
            GameManager.Instance.Audio.Play(launchSound);
        }
    }
}
