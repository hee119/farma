using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Networking;

public class GameManager : MonoBehaviour
{
    private static GameManager instance;

    public string AllStatURL = "https://docs.google.com/spreadsheets/d/e/2PACX-1vQYqgdLNMuU0B_hdaW78pTPvsVKgEDhTkWPcxQcEC5AzcPseX7Sl3EMRWh1LfDWGR4kmbf_A05Y69iA/pub?gid=1300363986&single=true&output=csv";
    public string csvText;

    public Dictionary<Type, int> itemMaxAmout = new();
    public string currentLanguage = "ko";

    public Coroutine autoSaveCoroutine;

    public bool isDataReady = false;
    
    public float totalPlayTime = 0;
    public enum Type
    {
        NONE = 0,
        TOOL = 1,
        WEAPON = 2,
        CROP = 3,
        SEED = 4,
        HELMET = 5,
        ARMOR = 6,
        PANTS = 7,
        BOOTS = 8
    }

    public struct Stat
    {
        public string id { get; }
        public string name { get; }
        public int attack { get; }
        public float speed { get; }
        public float hp { get; }
        public string type { get; }
        public int price { get; }
        public string tileId { get; }
        public float durability { get; }
        public string cropId { get; }

        public Stat(string _id, string _name, int _attack, float _speed ,float _hp, string _type, int _price, string _tileId, float _durability, string _cropId)
        {
            id = _id;
            name = _name;
            attack = _attack;
            speed = _speed;
            hp = _hp;
            type = _type;
            price = _price;
            tileId = _tileId;
            durability = _durability; 
            cropId = _cropId;
        }
    }

    public Dictionary<string, Stat> AllStats = new Dictionary<string, Stat>();

    public static GameManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<GameManager>();

                if (instance == null)
                {
                    Debug.LogError("GameManager가 씬에 없습니다. 시작 씬에 GameManager를 배치하세요.");
                }
            }

            return instance;
        }
    }

    protected void Awake()
    {
        Debug.Log($"GameManager Awake BEFORE, instance={instance}, this={this}");

        if (instance != null && instance != this)
        {
            Debug.Log("중복 GameManager 감지 → Destroy");
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        Debug.Log("GameManager DontDestroyOnLoad 적용됨");

        itemMaxAmout[Type.NONE] = 1000;
        itemMaxAmout[Type.TOOL] = 1;
        itemMaxAmout[Type.WEAPON] = 1;
        itemMaxAmout[Type.CROP] = 64;
        itemMaxAmout[Type.SEED] = 64;
        itemMaxAmout[Type.HELMET] = 1;
        itemMaxAmout[Type.ARMOR] = 1;
        itemMaxAmout[Type.PANTS] = 1;

        LoadLocalCSV();
    }

    public void Start()
    {
    }

    public void Update()
    {   
        if (DataManager.Instance != null && !DataManager.Instance.isLoading && SceneManager.GetActiveScene().name == "GameScene") 
            totalPlayTime += Time.deltaTime;
    }
    

    // ================= 씬 로딩 완료 =================
    public void OnSceneLoaded()
    {
        DataManager.Instance.loadedFromSave = true;
        DataManager.Instance.isFirstLoad = false;
        DataManager.Instance.isChangingScene = true;
        Time.timeScale = 1;
        DataManager.Instance.isChangingScene = false;

        // 씬 로드 완료 이벤트 등록
        SceneManager.sceneLoaded += OnGameSceneLoaded;
    
        LodingSceneController.LoadScene("GameScene");
        // StartCoroutine 여기서 하면 안 됨
    }

    private void OnGameSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "GameScene") return;

        SceneManager.sceneLoaded -= OnGameSceneLoaded;

        if (autoSaveCoroutine != null)
        {
            StopCoroutine(autoSaveCoroutine);
            autoSaveCoroutine = null;
        }

        StartCoroutine(LoadAfterFrame());
    }

    private IEnumerator LoadAfterFrame()
    {
        yield return null;
        
        Hatbar hatbar = FindAnyObjectByType<Hatbar>();
        foreach (SlotManage slotManage in hatbar.slotManages)
        {
            if (slotManage.itemManagerObject == null || slotManage.itemManager == null)
            {
                slotManage.SetItemManager();
            }
        }
        DataManager.Instance.Load();
        autoSaveCoroutine = StartCoroutine(AutoSaveRoutine());
    }

    // ================= 자동 세이브 =================
    // GameManager AutoSaveRoutine 수정
    public IEnumerator AutoSaveRoutine()
    {
        Debug.Log("AutoSave 준비");

        yield return new WaitUntil(() =>
            DataManager.Instance != null &&
            ObjectPooling.Instance != null &&
            SceneManager.GetActiveScene().name == "GameScene"
        );

        // =======================
        // 🔥 핵심 분기
        // =======================

        if (DataManager.Instance.loadedFromSave)
        {
            // 👉 CONTINUE: 로딩 끝난 뒤 시작
            yield return new WaitUntil(() => !DataManager.Instance.isLoading);
            Debug.Log("컨티뉴 → 로딩 후 AutoSave 시작");
        }
        else
        {
            // 👉 NEW GAME: 로딩 전에 초기 아이템 세팅
            ObjectPooling.Instance.SpawnAtPlayer("DefaltHoe", false);
            ObjectPooling.Instance.SpawnAtPlayer("DefaltStick", false);
            Debug.Log("새게임 → 초기 세팅 완료 후 AutoSave 시작");
        }

        // =======================
        // 🔥 실제 AutoSave 루프
        // =======================
        while (true)
        {
            yield return new WaitForSecondsRealtime(1f);

            if (SceneManager.GetActiveScene().name == "GameScene" &&
                !DataManager.Instance.isLoading)
            {
                Debug.Log("자동 세이브 실행");
                DataManager.Instance.Save();
            }
        }
    }

    // ================= CSV =================
    void LoadLocalCSV()
    {
        TextAsset csv = Resources.Load<TextAsset>("data");

        if (csv == null)
        {
            Debug.LogError("CSV 파일 없음");
            return;
        }

        csvText = csv.text;
        SetInfo(csvText);
    }

    void SetInfo(string csvText)
    {
        string[] lines = csvText.Split('\n');

        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;

            string[] line = lines[i].Split(',');

            string idString = line[0].Trim().Replace("\r", "").Replace("\ufeff", "").Replace("\"", "");
            string name = line[1].Trim().Replace("\"", "");
            string type = line[5].Trim().Replace("\"", "");
            string tileId = line[7].Trim().Replace("\"", "");
            string cropId = line[9].Trim().Replace("\"", "");

            int.TryParse(line[2].Trim().Replace("\"", ""), out int attack);
            float.TryParse(line[3].Trim().Replace("\"", ""), out float speed);
            float.TryParse(line[4].Trim().Replace("\"", ""), out float hp);
            int.TryParse(line[6].Trim().Replace("\"", ""), out int price);
            float.TryParse(line[8].Trim().Replace("\"", ""), out float durability);

            Stat stat = new Stat(idString, name, attack, speed, hp, type, price, tileId, durability, cropId);
            AllStats.Add(idString, stat);
        }

        Debug.Log("AllStats Count : " + AllStats.Count);

        foreach (var stat in AllStats)
        {
            Debug.Log(stat.Key);
        }
        isDataReady = true;
    }
}