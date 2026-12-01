using System;
using UnityEngine;

namespace ChickenShooter
{
    [CreateAssetMenu(menuName = "Chicken Shooter/Weapon", fileName = "Weapon")]
    public class WeaponDataSO : ScriptableObject
    {
        // One bullet of the firing pattern.
        [Serializable]
        public struct Shot
        {
            public Vector2 offset;
            [Tooltip("Degrees from straight up. Positive turns left.")]
            public float angle;
        }

        public string weaponName;
        public Sprite sprite;
        public Bullet bulletPrefab;
        public float damage = 1f;
        public float bulletSpeed = 14f;
        [Tooltip("Volleys per second.")]
        public float fireRate = 5f;
        public Shot[] pattern;
        public AudioClip fireSound;
    }
}
