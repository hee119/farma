using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;


public class MonsterData
{
    public MonsterData(string name, int atk, int hp, float speed){ _name = name; _atk = atk; _hp = hp; _speed = speed; }
    public string _name;
    public int _atk;
    public int _hp;
    public float _speed;
}
public class MonsterCSV : MonoBehaviour
{
    public static MonsterCSV Instance {get; private set;}
    public string MonsterInfoURL = "https://docs.google.com/spreadsheets/d/1JJgXv4UDO_qk_ncu7bDzmsF3KvdRFcU7lefrjozZhgA/gviz/tq?tqx=out:csv";
    public Dictionary<int, MonsterData> data = new();
    public event Action OnDataLoaded;
    public bool isLoaded = false;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        StartCoroutine(LoadCSV());
    }

    IEnumerator LoadCSV()
    {
        UnityWebRequest www = UnityWebRequest.Get(MonsterInfoURL);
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

        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;

            string[] line = lines[i].Split(',');

            int id = int.Parse(line[0].Trim().Replace("\r", "").Replace("\ufeff", "").Replace("\"", ""));
            string name = line[1].Trim().Replace("\r", "").Replace("\ufeff", "").Replace("\"", "");
            int atk = int.Parse(line[2].Trim().Replace("\r", "").Replace("\ufeff", "").Replace("\"", ""));
            int hp = int.Parse(line[3].Trim().Replace("\r", "").Replace("\ufeff", "").Replace("\"", ""));
            float speed = float.Parse(line[4].Trim().Replace("\r", "").Replace("\ufeff", "").Replace("\"", ""));
            MonsterData m = new MonsterData(name, atk, hp, speed);
            data.Add(id, m);
        }
        isLoaded = true;
        OnDataLoaded?.Invoke();    
    }
}


