using System.IO;
using TMPro;
using UnityEngine;

public class GetPlayTime : MonoBehaviour
{
    public TextMeshProUGUI lastSavedText;
    public TextMeshProUGUI playTimeText;
    public GameObject textObject;

    public int slotIndex;

    private string lastSavedTextLocalizationKey;
    private string playTimeTextLocalizationKey;

    private SaveData saveData;

    private void Start()
    {
        lastSavedTextLocalizationKey =
            lastSavedText.GetComponent<LocalizedText>().key;

        playTimeTextLocalizationKey =
            playTimeText.GetComponent<LocalizedText>().key;

        LoadSaveData();

        if (LocalizationManager.Instance != null)
        {
            LocalizationManager.Instance.OnLanguageChanged += RefreshUI;
        }
    }

    private void OnDestroy()
    {
        if (LocalizationManager.Instance != null)
        {
            LocalizationManager.Instance.OnLanguageChanged -= RefreshUI;
        }
    }

    private void LoadSaveData()
    {
        string path = Path.Combine(
            Application.persistentDataPath,
            $"save{slotIndex}.json"
        );

        if (!File.Exists(path))
        {
            lastSavedText.text = "";
            playTimeText.text = "";
            return;
        }

        string json = File.ReadAllText(path);
        saveData = JsonUtility.FromJson<SaveData>(json);

        if (saveData == null)
        {
            lastSavedText.text = "";
            playTimeText.text = "";
            textObject.SetActive(true);
            return;
        }
        else
        {
            textObject.SetActive(false);
        }

        RefreshUI();
    }

    private void RefreshUI()
    {
        if (saveData == null || LocalizationManager.Instance == null)
            return;

        string lastSavedLabel =
            LocalizationManager.Instance.GetTranslation(lastSavedTextLocalizationKey);

        string playTimeLabel =
            LocalizationManager.Instance.GetTranslation(playTimeTextLocalizationKey);

        lastSavedText.text =
            $"{lastSavedLabel} : {saveData.lastPlayTime.lastSavedTime}";

        float time = saveData.lastPlayTime.totalPlayTime;

        int hour = (int)(time / 3600);
        int minute = (int)((time % 3600) / 60);
        int second = (int)(time % 60);

        playTimeText.text =
            $"{playTimeLabel} : {hour:D2}:{minute:D2}:{second:D2}";
    }
}