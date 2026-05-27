using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class ObjectPooling : MonoBehaviour
{
    public static ObjectPooling Instance { get; private set; }

    private Dictionary<string, IObjectPool<PooledObject>> _pools = new();

    [SerializeField] private int maxSize = 50;

    public GameObject[] prefabs;

    public bool prefabIsLoaded = false;

    private GameObject player;

    public void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        prefabs = Resources.LoadAll<GameObject>("Prefabs");

        foreach (var item in prefabs)
        {
            Debug.Log(item.name);
        }

        for (int i = 0; i < prefabs.Length; i++)
        {
            SetPool(i);
        }

        prefabIsLoaded = true;
        player = GameObject.FindGameObjectWithTag("Player");
    }

    // =========================
    // POOL SETUP
    // =========================

    void SetPool(int i)
    {
        GameObject prefab = prefabs[i];

        var prefabInfo = prefab.GetComponent<PrefapInfo>();
        var cropState = prefab.GetComponent<CropState>();

        string key;

        if (prefabInfo != null)
            key = prefabInfo._id;
        else if (cropState != null)
            key = cropState.Id;
        else
            return;

        if (_pools.ContainsKey(key))
            return;

        ObjectPool<PooledObject> pool = null;

        pool = new ObjectPool<PooledObject>(
            () => CreatePool(prefab, pool),
            OnGet,
            OnRelease,
            OnDestroyPool,
            collectionCheck: false,
            defaultCapacity: 10,
            maxSize: maxSize
        );

        _pools.Add(key, pool);
    }

    private PooledObject CreatePool(GameObject prefab, IObjectPool<PooledObject> pool)
    {
        PooledObject pooledObject = Instantiate(prefab).GetComponent<PooledObject>();
        pooledObject.SetManagedPool(pool);
        pooledObject.gameObject.SetActive(false);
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

    // =========================
    // 기존 함수 유지
    // =========================

    public void SetTilePos(string _id, Vector3Int targetPos)
    {
        if (!_pools.ContainsKey(_id)) return;

        PooledObject obj = _pools[_id].Get();

        obj.transform.position = new Vector3(
            targetPos.x + 0.5f,
            targetPos.z + 0.1f,
            targetPos.y - 0.5f
        );
    }

    public PooledObject SetItemPos(string _id, Transform targetPos)
    {
        if (!_pools.ContainsKey(_id)) return null;

        PooledObject obj = _pools[_id].Get();

        obj.transform.SetParent(targetPos);
        obj.transform.position = targetPos.position;
        obj.transform.localScale = Vector3.one;

        return obj;
    }

    public PooledObject SetItemDetailPos(string _id, GameObject targetDetail)
    {
        if (!_pools.ContainsKey(_id)) return null;

        PooledObject obj = _pools[_id].Get();
        obj.transform.SetParent(targetDetail.transform);

        return obj;
    }

    public GameObject a(string id, Transform targetPos)
    {
        if (!_pools.ContainsKey(id)) return null;

        PooledObject obj = _pools[id].Get();

        obj.transform.position = targetPos.position;

        return obj.gameObject;
    }

    public GameObject SpawnAtPlayer(string id)
    {
        if (!_pools.ContainsKey(id)) return null;

        PooledObject obj = _pools[id].Get();

        obj.transform.position = player.transform.position;

        Item item = obj.GetComponent<Item>();
        if (item != null)
            item.PickUp();

        return obj.gameObject;
    }
    
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            _pools["DefaltHoe"].Get();
            _pools["DefaltCarrot"].Get();
            _pools["DefaltCarrotSeed"].Get();
            _pools["DefaltPotato"].Get();
            _pools["DefaltPotatoSeed"].Get();
            _pools["DefaltWatermelon"].Get();
            _pools["DefaltWatermelonSeed"].Get();
            _pools["DefaltCabbage"].Get();
            _pools["DefaltCabbageSeed"].Get();
            _pools["DefaltWheat"].Get();
            _pools["DefaltWheatSeed"].Get();
            _pools["DefaltStick"].Get();
        }
    }
}