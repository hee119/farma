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
    }

    public void SaveGame()
    {
        SaveData myData = new SaveData("용사", 15, 120.5f, new Vector3(10f, 0f, -5f));

        string jsonData = JsonUtility.ToJson(myData, true);

        File.WriteAllText(savePath, jsonData);

        Debug.Log("게임 저장 완료. 파일 위치: " + savePath);
    }
}
