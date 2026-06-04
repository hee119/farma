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

    private Coroutine autoSaveCoroutine;

    public bool isDataReady = false;
    public enum Type
    {
        NONE = 1000,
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
            if(instance == null)
            {
                instance = FindFirstObjectByType<GameManager>();
                if(instance == null)
                {
                    GameObject obj = new GameObject(typeof(GameManager).Name);
                    instance = obj.AddComponent<GameManager>();
                }
            }
            return instance;
        }
    }

    protected void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }   
        else if(instance != this)
        {
            Destroy(gameObject);
            return;
        }

        itemMaxAmout[Type.NONE] = 1000;
        itemMaxAmout[Type.TOOL] = 1;
        itemMaxAmout[Type.WEAPON] = 1;
        itemMaxAmout[Type.CROP] = 64;
        itemMaxAmout[Type.SEED] = 64;

        LoadLocalCSV();

        // 🔥 자동 세이브 시작
        autoSaveCoroutine = StartCoroutine(AutoSaveRoutine());

        // 🔥 씬 로딩 감지 등록
    }
    

    // ================= 씬 로딩 완료 =================
    public void OnSceneLoaded()
    {
            StartCoroutine(LoadAfterSceneReady());
    }

    private IEnumerator LoadAfterSceneReady()
    {
        SceneManager.LoadScene(1);
        DataManager.Instance.loadedFromSave = true;
        DataManager.Instance.isFirstLoad = false;
        yield return null;
        DataManager.Instance.Load();

    }

    // ================= 자동 세이브 =================
    // GameManager AutoSaveRoutine 수정
    public IEnumerator AutoSaveRoutine()
    {
        yield return new WaitUntil(() =>
            DataManager.Instance != null &&
            ObjectPooling.Instance != null &&
        !DataManager.Instance.isLoading
        );
        
        if (DataManager.Instance.loadedFromSave == false)
        {
            ObjectPooling.Instance.SpawnAtPlayer("DefaltHoe");
            ObjectPooling.Instance.SpawnAtPlayer("DefaltStick");
            Debug.Log("bbb");
        }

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

        isDataReady = true;
    }
}