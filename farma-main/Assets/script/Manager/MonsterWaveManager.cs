using UnityEngine;
using System.Collections;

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
    public GameObject monsterSpawnPoint;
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

            ObjectPooling.Instance.a("Monster1", monsterSpawnPoint.transform);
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
}