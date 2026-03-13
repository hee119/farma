using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class PlayerInfo : MonoBehaviour
{
    public string PlayerInfoURL = "https://docs.google.com/spreadsheets/d/1ygUYCYFakE8WBbQhoDyBLOfyumsm89vU4lDlWYnBan4/gviz/tq?tqx=out:csv";
    public int id;
    private string name;
    private int Attack;
    [HideInInspector] public float speed;
    PlayerMove playerMove;

    void Awake()
    {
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
                break;
            }
        }
        playerMove.speed = speed;
        Debug.Log($"ID {id} → {name} / ATK:{Attack} / Speed:{speed}");
    }
}
