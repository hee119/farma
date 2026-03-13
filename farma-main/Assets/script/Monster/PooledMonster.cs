using UnityEngine;
using UnityEngine.Pool;
public class PooledMonster : MonoBehaviour
{
    private IObjectPool<PooledMonster> _ManagedPool;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetManagedPool(IObjectPool<PooledMonster> pool)
    {
        _ManagedPool = pool;
    }

    public void DestroyMonster()
    {
        _ManagedPool.Release(this);
    }
}
