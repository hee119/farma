using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using System;

public class PlayerInfo : MonoBehaviour
{
    public static PlayerInfo Instance { get; private set; }

    public string PlayerInfoURL = "https://docs.google.com/spreadsheets/d/1ygUYCYFakE8WBbQhoDyBLOfyumsm89vU4lDlWYnBan4/gviz/tq?tqx=out:csv";
    public int id { get; private set; }
    public string name { get; private set; }
    public int Attack { get; private set; }
    [HideInInspector] public float speed;
    public float hp { get; private set; }
    PlayerMove playerMove;
    public event Action OnPlayerDataLoaded;
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        playerMove = GetComponent<PlayerMove>();
        StartCoroutine(LoadCSV());
    }

    IEnumerator LoadCSV()
    {
        UnityWebRequest www = UnityWebRequest.Get(PlayerInfoURL);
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

        for (int i = 0; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;

            string[] line = lines[i].Split(',');

            string idString = line[0].Trim().Replace("\r", "").Replace("\ufeff", "").Replace("\"", "");
            if (idString == id.ToString())
            {
                name = line[1].Trim().Replace("\"", "");
                Attack = int.Parse(line[2].Trim().Replace("\"", ""));
                speed = float.Parse(line[3].Trim().Replace("\"", ""));
                hp = float.Parse(line[4].Trim().Replace("\"", ""));
                break;
            }
        }
        playerMove.speed = speed;
        Debug.Log($"ID {id} → {name} / ATK:{Attack} / Speed:{speed} / hp: {hp}");
        OnPlayerDataLoaded?.Invoke();
    }
}
