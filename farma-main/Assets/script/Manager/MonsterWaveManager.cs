using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class MonsterWaveManager : MonoBehaviour
{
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
    public List<PrefabInfo> monsterList = new();

    [Header("MainCamera")]
    public Camera mainCamera;

    [Header("Volume")]
    public Volume globalVolume;

    [Header("Monster Wave Probability")]
    public float monsterWaveChance;
    public float monsterWaveWeight;
    public float monsterWaveTriggerThreshold = 0.7f;
    public float monsterWaveWeightIncreaseRate = 0.1f;
    
    [Header("Monster Wave Probability")]
    public int minMonsterSpawnCount;
    
    private int monsterWaveCount;
    public int monsterSpawnIncreaseWaveInterval = 5;
    public int maxMonsterIncreaseWaveInterval = 10;
    
    private ColorAdjustments colorAdjustments;

    public Color dayColor = Color.white;
    public Color nightColor = new Color(0.3f, 0.3f, 0.5f);

    public Reroll reroll;
    
    public PlayerStats playerState;
    
    private bool firstDay = true;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        globalVolume.profile.TryGet(out colorAdjustments);
        colorAdjustments.colorFilter.value = dayColor;

        for (int i = 0; i < MonsterSpawnPointMom.transform.childCount; i++)
        {
            MonsterSpawnPointList.Add(MonsterSpawnPointMom.transform.GetChild(i).gameObject);
        }

        StartCoroutine(Night());
        StartCoroutine(SkyColor());
    }

    IEnumerator MonsterWave()
    {
        int randomMonsterSpawnCount = Random.Range(minMonsterSpawnCount, maxMonsters);
        while (randomMonsterSpawnCount > monsterCount)
        {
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
        monsterWaveCount++;

        if (monsterWaveCount != 0 &&  monsterWaveCount % monsterSpawnIncreaseWaveInterval == 0)
        {
            minMonsterSpawnCount++;
            
        }

        if (monsterWaveCount != 0 && monsterWaveCount % maxMonsterIncreaseWaveInterval == 0)
        {
            maxMonsters++;
        }
    }

    IEnumerator Night()
    {
        while (true)
        {
            // 낮
            isNight = false;
            
            if(ObjectPooling.Instance != null && ObjectPooling.Instance.prefabIsLoaded)
                ShopManager.Instance.BuyUiUpdate();
            
            reroll.rerollCost = reroll.defaltRerollCost;
            reroll.canReroll = true;
            reroll.text.text = reroll.defaltRerollCost.ToString();

            if (!firstDay)
            {
                if (!playerState.playerDead)
                    Gold.Instance.goldAmount += 150;
                else
                    Gold.Instance.goldAmount += 50;
                
                Gold.Instance.UpdateGold();
            }
            else
            {
                firstDay = false;
            }



            currentTime = 0;
            while (currentTime < dayTime)
            {
                currentTime += Time.deltaTime;
                yield return null;
            }

            // 밤
            isNight = true;
            currentTime = 0;
            monsterWaveChance = Random.Range(monsterWaveWeight, 1f);
            if (monsterWaveChance >= monsterWaveTriggerThreshold)
            {
                monsterWaveWeight = 0.05f;
                StartCoroutine(MonsterWave());
            }
            else
            {
                monsterWaveWeight += monsterWaveChance * monsterWaveWeightIncreaseRate;
            }

            while (currentTime < nightTime)
            {
                currentTime += Time.deltaTime;
                yield return null;
            }
        }
    }

    public void MonsterCountUpdate()
    {
        monsterCount--;
        if (monsterCount < 0)
            monsterCount = 0;
    }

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

    public IEnumerator SkyColor()
    {
        while (true)
        {
            float t;
            if (isNight)
            {
                // 낮 → 밤으로 전환 (dayColor에서 nightColor로)
                t = currentTime / nightTime;
                colorAdjustments.colorFilter.value = Color.Lerp(nightColor, dayColor, t);
            }
            else
            {
                // 밤 → 낮으로 전환 (nightColor에서 dayColor로)
                t = currentTime / dayTime;
                colorAdjustments.colorFilter.value = Color.Lerp(dayColor, nightColor, t);
            }
            yield return null;
        }
    }
}