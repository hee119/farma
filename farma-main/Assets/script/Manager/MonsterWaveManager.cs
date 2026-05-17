using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.FullSerializer;

public class MonsterWaveManager : MonoBehaviour
{
    // --- Singleton ---
    public static MonsterWaveManager Instance { get; private set; }

    public int maxMonsters;
    public int monsterCount;

    [Header("Day / Night")]
    public bool isNight = false;

    [Header("Spawn Settings")]
    public float spawnDelay = 0.2f;

    [Header("Night Time / Day Time")]
    public float nightTime = 30f;
    public float dayTime = 10f;
    public float currentTime;
    
    [Header("monsterSpawnPoint")]
    public GameObject MonsterSpawnPointMom;
    List<GameObject> MonsterSpawnPointList = new();
    
    [Header("monsterList")]
    public List<PrefapInfo> monsterList = new();
    
    [Header("MainCamera")]
    public Camera mainCamera;
    private void Awake()
    {
        // �̱��� �ߺ� ����
        if (Instance == null)
        {
            Instance = this;
            // �� �Ѿ�� �����Ϸ��� ���
            // DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        for (int i = 0; i < MonsterSpawnPointMom.transform.childCount; i++)
        {
            MonsterSpawnPointList.Add(MonsterSpawnPointMom.transform.GetChild(i).gameObject);
        }
        StartCoroutine(Night());
    }

    IEnumerator MonsterWave()
    {
        while (isNight)
        {
            // �ִ� �� ���� �� �� ���� ���
            if (monsterCount >= maxMonsters)
            {
                yield return null;
                continue;
            }
            
            int monsterIndex = Random.Range(0, monsterList.Count);
            int monsterSpawnIndex = Random.Range(0, MonsterSpawnPointList.Count);
            
            while (ObjectInCamera(mainCamera, MonsterSpawnPointList[monsterSpawnIndex]))
            {
                monsterSpawnIndex = Random.Range(0, MonsterSpawnPointList.Count);
            }

            
            
            ObjectPooling.Instance.a(monsterList[monsterIndex]._id, MonsterSpawnPointList[monsterSpawnIndex].transform);
            monsterCount++;

            yield return new WaitForSeconds(spawnDelay);
        }
    }

    IEnumerator Night()
    {
        while (true)
        {
            // ��
            while (true)
            {
                currentTime += Time.deltaTime;

                if (currentTime >= dayTime)
                {
                    isNight = true;
                    currentTime = 0;

                    // �� ���� �� ���� ���̺� ����
                    StartCoroutine(MonsterWave());

                    break;
                }

                yield return null;
            }

            // ��
            while (true)
            {
                currentTime += Time.deltaTime;

                if (currentTime >= nightTime)
                {
                    isNight = false;
                    currentTime = 0;

                    break;
                }

                yield return null;
            }
        }
    }

    // ���� ���� �� ȣ��
    public void MonsterCountUpdate()
    {
        monsterCount--;

        if (monsterCount < 0)
            monsterCount = 0;
    }

    // �ʿ� �� �ܺ� ���ٿ�
    public int GetMonsterCount()
    {
        return monsterCount;
    }

    public bool ObjectInCamera(Camera camera, GameObject target)
    {
        Vector3 viewPos = camera.WorldToViewportPoint(target.transform.position);

        bool isVisible = viewPos.z > 0 && viewPos.x > 0 && viewPos.x < 1 && viewPos.y > 0 && viewPos.y < 1;
        return isVisible;
    }
}