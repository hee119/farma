using UnityEngine;
using UnityEngine.Pool;
public class PooledObject : MonoBehaviour
{
    private IObjectPool<PooledObject> _ManagedPool;
    
    public void SetManagedPool(IObjectPool<PooledObject> pool)
    {
        _ManagedPool = pool;
    }

    public void DestroyMonster()
    {
        _ManagedPool.Release(this);
    }
}
