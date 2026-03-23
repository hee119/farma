using UnityEngine;
using System.IO;

public class SaveManager : MonoBehaviour
{
    private string savePath;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        savePath = Path.Combine(Application.persistentDataPath, "SaveFile.json");
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            SaveGame();
        }
        if (Input.GetKeyDown(KeyCode.Q))
        {
            LoadGame();
        }
    }

    public void SaveGame()
    {
        PlayerController player = FindAnyObjectByType<PlayerController>();

        if (player != null)
        {
            SaveData myData = new SaveData("용사", 15, 120.5f, player.transform.position);

            string jsonData = JsonUtility.ToJson(myData, true);

            File.WriteAllText(savePath, jsonData);

            Debug.Log("게임 저장 완료. 파일 위치: " + savePath);
        }
    }

    public void LoadGame()
    {
        if(File.Exists(savePath) == false)
        {
            Debug.LogWarning("세이브 파일이 없습니다!");
            return;
        }

        string jsonData = File.ReadAllText(savePath);

        SaveData loadedData = JsonUtility.FromJson<SaveData>(jsonData);

        PlayerController player = FindAnyObjectByType<PlayerController>();
        if(player != null)
        {
            player.ApplySaveData(loadedData);
            Debug.Log("게임 불러오기 성공! 플레이어 위치 복구됨.");
        }
    }

}
