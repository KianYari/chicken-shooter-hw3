using UnityEngine;
using UnityEngine.Pool;

namespace ChickenShooter
{
    // Added by the PoolManager to every object it creates, so the object can give itself back.
    public class PooledObject : MonoBehaviour
    {
        IObjectPool<PooledObject> pool;

        public bool InUse { get; private set; }

        public void Bind(IObjectPool<PooledObject> owner) => pool = owner;

        public void MarkTaken() => InUse = true;

        // Safe to call twice in the same frame, for example when a bullet touches two targets.
        public void Release()
        {
            if (!InUse) return;

            InUse = false;
            pool.Release(this);
        }
    }
}
