using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Pool;
public class ObjectPooling : MonoBehaviour
{
    private Dictionary<string, IObjectPool<PooledObject>> _pools = new();
    [SerializeField] private int maxSize = 50;
    
    private int stage = 1;
    
    GameObject[] prefabs;

    public string id = null;


    private void Awake()
    {
        prefabs = Resources.LoadAll<GameObject>("Prefabs");
        for (int i = 0; i < prefabs.Length; i++)
        {
            if (prefabs[i].CompareTag("Monster"))
            {
                var a = prefabs[i].GetComponent<MonsterInfo>();
                id = a._id;
            }
            else if (prefabs[i].CompareTag("Item"))
            {
                var a = prefabs[i].GetComponent<ItemInfo>();
                id = a._id;
            }
            SetPool(i);
        }
    }

    private PooledObject CreatePool(GameObject prefab, IObjectPool<PooledObject> pool)
    {
        PooledObject pooledObject = Instantiate(prefab).GetComponent<PooledObject>();
        pooledObject.SetManagedPool(pool);
        return pooledObject;
    }

    private void OnGet(PooledObject pooledObject)
    {
        pooledObject.gameObject.SetActive(true);
    }
    
    private void OnRelease(PooledObject pooledObject)
    {
        pooledObject.gameObject.SetActive(false);
    }
    
    private void OnDestroyPool(PooledObject pooledObject)
    {
        Destroy(pooledObject.gameObject);
    }

    void SetPool(int i)
    {
        ObjectPool<PooledObject> pool = null;
            pool = new ObjectPool<PooledObject>(
            () => CreatePool(prefabs[i], pool), // 풀에서 새 객체 만들 때
            OnGet,    // 가져올 때
            OnRelease,// 반납할 때
            OnDestroyPool, // 풀 삭제 시
            maxSize: maxSize
        );
        _pools.Add(id, pool);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            _pools["DefaltHoe"].Get();
        }
    }
}
