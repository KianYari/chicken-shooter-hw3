using UnityEngine;

namespace ChickenShooter
{
    [RequireComponent(typeof(PlayerInputReader))]
    public class PlayerWeapon : MonoBehaviour
    {
        [Tooltip("Index 0 is power level 1.")]
        [SerializeField] WeaponDataSO[] powerLevels;
        [SerializeField] Transform muzzle;

        PlayerInputReader input;
        float nextShotTime;

        public WeaponDataSO Current => powerLevels[GameManager.Instance.Stats.PowerLevel - 1];

        void Awake() => input = GetComponent<PlayerInputReader>();

        void Update()
        {
            if (!input.Firing || Time.time < nextShotTime) return;

            WeaponDataSO weapon = Current;
            nextShotTime = Time.time + 1f / weapon.fireRate;
            GameManager.Instance.Audio.Play(weapon.fireSound);

            foreach (WeaponDataSO.Shot shot in weapon.pattern)
            {
                Vector3 position = muzzle.position + (Vector3)shot.offset;
                Quaternion rotation = Quaternion.Euler(0f, 0f, shot.angle);
                PoolManager.Instance.Spawn(weapon.bulletPrefab, position, rotation).Launch(weapon);
            }
        }
    }
}
