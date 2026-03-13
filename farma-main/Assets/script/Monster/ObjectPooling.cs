using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Pool;
public class ObjectPooling : MonoBehaviour
{
    private Dictionary<int, IObjectPool<PooledMonster>> _pools = new();
    private GameObject _MonsterPrefab;
    [SerializeField] private int maxSize = 50;
    
    public string StageInfoURL = "https://docs.google.com/spreadsheets/d/1U2n-LbFsLrr09Svq937fddejpgyvyW24ZaRDjc5AnZU/gviz/tq?tqx=out:csv";

    private int stage = 1;
    
    GameObject[] prefabs;
    MonsterInfo[] monsterInfos;

    public int id = 0;


    private void Awake()
    {
        prefabs = Resources.LoadAll<GameObject>("Prefabs");
        monsterInfos = new MonsterInfo[prefabs.Length];
        for (int i = 0; i < prefabs.Length; i++)
        {
            monsterInfos[i] = prefabs[i].GetComponent<MonsterInfo>();
        }
        StartCoroutine(LoadCSV());
    }

    private PooledMonster CreatePooledMonster(GameObject prefab, IObjectPool<PooledMonster> pool)
    {
        PooledMonster pooledMonster = Instantiate(prefab).GetComponent<PooledMonster>();
        pooledMonster.SetManagedPool(pool);
        return pooledMonster;
    }

    private void OnGetMonster(PooledMonster pooledMonster)
    {
        pooledMonster.gameObject.SetActive(true);
    }
    
    private void OnReleaseMonster(PooledMonster pooledMonster)
    {
        pooledMonster.gameObject.SetActive(false);
    }
    
    private void OnDestroyMonster(PooledMonster pooledMonster)
    {
        Destroy(pooledMonster.gameObject);
    }
    
    IEnumerator LoadCSV()
    {
        UnityWebRequest www = UnityWebRequest.Get(StageInfoURL);
        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(www.error);
        }
        else
        {
            string csvText = www.downloadHandler.text;
            SetInfo(csvText);
        }
    }
    
    void SetInfo(string csvText)
    {
        string[] lines = csvText.Split('\n');
        
            string[] line = lines[stage].Split(',');

            for (int i = 0; i < line.Length; i++)
            {
                for (int j = 0; j < monsterInfos.Length; j++)
                {
                    if (line[i].Trim().Replace("\"", "") == monsterInfos[j].id.ToString()){
                        int id = monsterInfos[j].id;
                        GameObject prefab = prefabs[j];
                        ObjectPool<PooledMonster> pool = null;
                        
                        pool = new ObjectPool<PooledMonster>(() => CreatePooledMonster(prefab, pool),
                            OnGetMonster, OnReleaseMonster, OnDestroyMonster, maxSize: maxSize);
                        
                            _pools.Add(id , pool);
                            PooledMonster m = _pools[id].Get();
                            _pools[id].Release(m);
                        break;
                    }
                }
            }
    }

    private void Update()
    {
        if (Input.GetMouseButton(0) && _pools.Count > 0)
        {
            _pools[id].Get();
        }
    }
}
