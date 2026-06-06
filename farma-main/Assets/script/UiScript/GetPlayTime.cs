using System.IO;
using TMPro;
using UnityEngine;

public class GetPlayTime : MonoBehaviour
{
    public TextMeshProUGUI lastSavedText;
    public TextMeshProUGUI playTimeText;

    public int slotIndex;

    private void Start()
    {
        string path = Path.Combine(
            Application.persistentDataPath,
            $"save{slotIndex}.json"
        );

        if (!File.Exists(path))
        {
            lastSavedText.text = "Empty";
            playTimeText.text = "00:00:00";
            return;
        }

        string json = File.ReadAllText(path);
        SaveData data = JsonUtility.FromJson<SaveData>(json);

        if (data == null)
        {
            lastSavedText.text = "Corrupted Save";
            playTimeText.text = "00:00:00";
            return;
        }

        lastSavedText.text = data.lastPlayTime.lastSavedTime;

        float time = data.lastPlayTime.totalPlayTime;

        int hour = (int)(time / 3600);
        int minute = (int)((time % 3600) / 60);
        int second = (int)(time % 60);

        playTimeText.text = $"{hour:D2}:{minute:D2}:{second:D2}";
    }
}