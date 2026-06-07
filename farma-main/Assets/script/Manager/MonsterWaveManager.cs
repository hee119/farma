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
    public float daySpawnDelay = 5f;
    public float nightSpawnDelay = 0.1f;

    [Header("Day / Night Time")]
    public float nightTime = 30f;
    public float dayTime = 10f;
    public float currentTime;

    [Header("Spawn Points")]
    public GameObject MonsterSpawnPointMom;
    List<GameObject> MonsterSpawnPointList = new();

    [Header("Monster List")]
    public List<PrefabInfo> monsterList = new();

    [Header("Camera")]
    public Camera mainCamera;

    [Header("Volume")]
    public Volume globalVolume;

    private ColorAdjustments colorAdjustments;

    public Color dayColor = Color.white;
    public Color nightColor = new Color(0.3f, 0.3f, 0.5f);

    public Reroll reroll;
    public PlayerStats playerState;

    private bool firstDay = true;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        globalVolume.profile.TryGet(out colorAdjustments);
        colorAdjustments.colorFilter.value = dayColor;

        for (int i = 0; i < MonsterSpawnPointMom.transform.childCount; i++)
        {
            MonsterSpawnPointList.Add(
                MonsterSpawnPointMom.transform.GetChild(i).gameObject
            );
        }

        StartCoroutine(NightCycle());
        StartCoroutine(SkyColor());
        StartCoroutine(MonsterSpawnLoop()); // ⭐ 항상 스폰
    }

    // =========================
    // 🌍 항상 몬스터 스폰 루프
    // =========================
    IEnumerator MonsterSpawnLoop()
    {
        while (true)
        {
            if (monsterCount < maxMonsters)
            {
                int monsterIndex = Random.Range(0, monsterList.Count);
                int spawnIndex = Random.Range(0, MonsterSpawnPointList.Count);

                // 카메라 안이면 다시 뽑기
                while (ObjectInCamera(mainCamera, MonsterSpawnPointList[spawnIndex]))
                {
                    spawnIndex = Random.Range(0, MonsterSpawnPointList.Count);
                }

                GameObject monster = ObjectPooling.Instance.a(
                    monsterList[monsterIndex]._id,
                    new Vector3(MonsterSpawnPointList[spawnIndex].transform.position.x, MonsterSpawnPointList[spawnIndex].transform.position.y, MonsterSpawnPointList[spawnIndex].transform.position.z)
                );
                monster.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                monsterCount++;
            }

            float delay = isNight ? nightSpawnDelay : daySpawnDelay;
            yield return new WaitForSeconds(delay);
        }
    }

    // =========================
    // 🌞🌙 낮/밤 사이클
    // =========================
    IEnumerator NightCycle()
    {
        while (true)
        {
            // 🌞 낮
            isNight = false;
            
            if(DataManager.Instance.isFirstLoad || !DataManager.Instance.loadedFromSave)
            {
                ShopManager.Instance.BuyUiUpdate();
            }
            else
            {
                DataManager.Instance.isFirstLoad = false;
            }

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

            // 🌙 밤
            isNight = true;
            currentTime = 0;

            while (currentTime < nightTime)
            {
                currentTime += Time.deltaTime;
                yield return null;
            }
        }
    }

    // =========================
    // 🌈 색 변화
    // =========================
    public IEnumerator SkyColor()
    {
        while (true)
        {
            float t;

            if (isNight)
            {
                t = currentTime / nightTime;
                colorAdjustments.colorFilter.value =
                    Color.Lerp(nightColor, dayColor, t);
            }
            else
            {
                t = currentTime / dayTime;
                colorAdjustments.colorFilter.value =
                    Color.Lerp(dayColor, nightColor, t);
            }

            yield return null;
        }
    }

    // =========================
    // 📌 몬스터 감소
    // =========================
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
        return viewPos.z > 0 &&
               viewPos.x > 0 && viewPos.x < 1 &&
               viewPos.y > 0 && viewPos.y < 1;
    }
}