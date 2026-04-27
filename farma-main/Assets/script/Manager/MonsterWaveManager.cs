using UnityEngine;
using System.Collections;

public class MonsterWaveManager : MonoBehaviour
{
    // --- Singleton ---
    public static MonsterWaveManager Instance { get; private set; }

    public int maxMonsters;
    private int monsterCount;

    [Header("Day / Night")]
    public bool isNight = false;

    [Header("Spawn Settings")]
    public float spawnDelay = 0.2f;

    [Header("Night Time / Day Time")]
    public float nightTime = 30f;
    public float dayTime = 10f;
    public float currentTime;

    private void Awake()
    {
        // 싱글톤 중복 방지
        if (Instance == null)
        {
            Instance = this;
            // 씬 넘어가도 유지하려면 사용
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
            // 최대 수 도달 시 밤 동안 대기
            if (monsterCount >= maxMonsters)
            {
                yield return null;
                continue;
            }

            ObjectPooling.Instance.a("Monster1");
            monsterCount++;

            yield return new WaitForSeconds(spawnDelay);
        }
    }

    IEnumerator Night()
    {
        while (true)
        {
            // 낮
            while (true)
            {
                currentTime += Time.deltaTime;

                if (currentTime >= dayTime)
                {
                    isNight = true;
                    currentTime = 0;

                    // 밤 시작 → 몬스터 웨이브 시작
                    StartCoroutine(MonsterWave());

                    break;
                }

                yield return null;
            }

            // 밤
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

    // 몬스터 죽을 때 호출
    public void MonsterCountUpdate()
    {
        monsterCount--;

        if (monsterCount < 0)
            monsterCount = 0;
    }

    // 필요 시 외부 접근용
    public int GetMonsterCount()
    {
        return monsterCount;
    }
}