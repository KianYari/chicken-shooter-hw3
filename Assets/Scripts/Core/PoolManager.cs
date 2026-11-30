using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace ChickenShooter
{
    // One pool per prefab. Each gameplay scene has its own manager, so a scene change clears everything.
    [DefaultExecutionOrder(-100)]
    public class PoolManager : MonoBehaviour
    {
        public static PoolManager Instance { get; private set; }

        readonly Dictionary<GameObject, ObjectPool<PooledObject>> pools = new Dictionary<GameObject, ObjectPool<PooledObject>>();

        Transform nursery;

        void Awake()
        {
            Instance = this;
            nursery = new GameObject("Nursery").transform;
            nursery.SetParent(transform);
            nursery.gameObject.SetActive(false);
        }

        public T Spawn<T>(T prefab, Vector3 position, Quaternion rotation) where T : Component
        {
            PooledObject item = PoolFor(prefab.gameObject).Get();
            item.transform.SetPositionAndRotation(position, rotation);
            item.MarkTaken();
            item.gameObject.SetActive(true);
            return item.GetComponent<T>();
        }

        ObjectPool<PooledObject> PoolFor(GameObject prefab)
        {
            if (pools.TryGetValue(prefab, out ObjectPool<PooledObject> pool)) return pool;

            pool = new ObjectPool<PooledObject>(
                createFunc: () => Create(prefab, pool),
                actionOnRelease: item => item.gameObject.SetActive(false),
                defaultCapacity: 32,
                maxSize: 500);
            pools.Add(prefab, pool);
            return pool;
        }

        PooledObject Create(GameObject prefab, IObjectPool<PooledObject> owner)
        {
            // Created under an inactive parent, so nothing runs before the object has been placed.
            GameObject clone = Instantiate(prefab, nursery);
            clone.SetActive(false);
            clone.transform.SetParent(transform, false);

            PooledObject item = clone.AddComponent<PooledObject>();
            item.Bind(owner);
            return item;
        }
    }
}
