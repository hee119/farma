using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Pool;
public class ObjectPooling : MonoBehaviour
{
    public static ObjectPooling Instance { get; private set; }

    private Dictionary<string, IObjectPool<PooledObject>> _pools = new();
    [SerializeField] private int maxSize = 50;

    public GameObject[] prefabs;

    public string id = null;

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
            var prefapInfo = prefabs[i].GetComponent<PrefapInfo>();
            var cropState = prefabs[i].GetComponent<CropState>();
            
            if(!prefapInfo && !cropState)
                continue;
                
            if (prefapInfo == null)
                id = cropState.Id;
            else
                id = prefapInfo._id;
            SetPool(i);
        }
        prefabIsLoaded = true;
        player = GameObject.FindGameObjectWithTag("Player");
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
        if (_pools.ContainsKey(id))
            return;
        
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

    public void SetTilePos(string _id, Vector3Int targetPos)
    {
        PooledObject obj = _pools[_id].Get();
        obj.transform.position = new Vector3(targetPos.x + 0.5f, targetPos.z + 0.1f, targetPos.y - 0.5f);
    }
    
    public PooledObject SetItemPos(string _id, Transform targetPos)
    {
        PooledObject obj = _pools[_id].Get();
        obj.transform.SetParent(targetPos);
        obj.transform.position = new Vector3(targetPos.position.x, targetPos.position.y, targetPos.position.z);
        obj.transform.localScale = Vector3.one;
        return obj;
    }

    public PooledObject SetItemDetailPos(string _id, GameObject targetDetail)
    {
        PooledObject obj = _pools[_id].Get();
        obj.transform.SetParent(targetDetail.transform);
        return obj;
    }

    public GameObject a(string id, Transform targetPos)
    {
        PooledObject obj =_pools[id].Get();
        obj.transform.position = new Vector3(targetPos.position.x, targetPos.position.y, targetPos.position.z);
        return obj.gameObject;
    }

    public GameObject b(string id)
    {
        PooledObject obj = _pools[id].Get();
        obj.transform.position = player.transform.position;
        
        Item item = obj.GetComponent<Item>();

        if (item != null)
            item.PickUp();
        
        return obj.gameObject;
    }
}
