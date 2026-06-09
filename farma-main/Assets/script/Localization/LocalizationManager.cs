using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

public class LocalizationManager : MonoBehaviour
{
    public static LocalizationManager Instance;

    private Dictionary<string, Dictionary<string, string>> localizationData = new Dictionary<string, Dictionary<string, string>>();
    public string currentLanguage = "ko";

    // CSV �Ľ̿� ���Խ� (��ǥ ���� ���� ó��)
    private readonly string CSV_REGEX = @",(?=(?:[^""]*""[^""]*"")*[^""]*$)";

    public event Action OnLanguageChanged;

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); return; }

        LoadCSV();
    
        // 저장된 언어 설정 불러오기
        string savedLanguage = PlayerPrefs.GetString("Language", "ko");
        SetLanguage(savedLanguage);
    }

    public void LoadCSV()
    {
        // ���ϸ��� Localization���� �� Ȯ���ϼ���.
        TextAsset csvFile = Resources.Load<TextAsset>("Localization");
        if (csvFile == null)
        {
            Debug.LogError("CSV ������ ã�� �� �����ϴ�! Resources/Localization.csv ������ Ȯ���ϼ���.");
            return;
        }

        localizationData.Clear();

        // [�ٽ� ����] ���ڵ� ���� ������ ���� byte �迭�� UTF8�� ��ȯ
        byte[] utf8Bytes = csvFile.bytes;
        string content = System.Text.Encoding.UTF8.GetString(utf8Bytes);

        // �ٹٲ� ��ȣ ó�� �� �� �� ����
        content = content.Replace("\r\n", "\n").Replace("\r", "\n");
        string[] lines = content.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);

        if (lines.Length == 0) return;

        // ��� �Ľ� �� �ҹ��� ����ȭ (ko, en, ja)
        string[] headers = Regex.Split(lines[0], CSV_REGEX);
        for (int i = 0; i < headers.Length; i++) headers[i] = headers[i].Trim().ToLower();

        for (int i = 1; i < lines.Length; i++)
        {
            string[] row = Regex.Split(lines[i], CSV_REGEX);
            if (row.Length < headers.Length) continue;

            string key = row[0].Trim();
            var translations = new Dictionary<string, string>();

            for (int j = 1; j < headers.Length; j++)
            {
                string lang = headers[j];
                // �糡 ����ǥ �� ���ʿ��� ���� ����
                string value = row[j].Trim().Trim('"').Replace("\"\"", "\"");
                translations[lang] = value;
            }
            localizationData[key] = translations;
        }

        Debug.Log($"[Localization] {localizationData.Count} ���� ������ �ε� �Ϸ�.");
    }

    public string GetTranslation(string key)
    {
        if (localizationData.TryGetValue(key, out var languages))
        {
            if (languages.TryGetValue(currentLanguage, out string result))
            {
                return result;
            }
        }
        return key;
    }

    public void SetLanguage(string langCode)
    {
        currentLanguage = langCode.ToLower();
        GameManager.Instance.currentLanguage = currentLanguage;
        PlayerPrefs.SetString("Language", currentLanguage);
        PlayerPrefs.Save();
        OnLanguageChanged?.Invoke();
        Debug.Log($"[Localization] 언어 설정: {currentLanguage}");
    }
}