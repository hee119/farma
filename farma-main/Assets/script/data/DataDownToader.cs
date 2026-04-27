using UnityEngine;
using UnityEditor;
using System.IO;
using System.Net.Http;

[CreateAssetMenu(fileName = "Downloader", menuName = "Class/Data Downloader")]
public class DataDownToader : ScriptableObject
{
    [Header("���� ��Ʈ CSV �Խ� URL")]
    [TextArea(3, 5)]
    public string sheetURL;

    [Header("������ ���� �̸� (��: Data.csv")]
    public string outputFileName = "data.csv";

    [ContextMenu("Download Data")]

    public async void DownloadData()
    {
        if (string.IsNullOrEmpty(sheetURL))
        {
            Debug.LogError("���� ��Ʈ URL�� ����ֽ��ϴ�.");
            return;
        }

        Debug.Log("���� ��Ʈ ������ �ٿ�ε� ����...");

        try
        {
            // 1. HttpClient�� CSV ������ �ٿ�ε�
            using (HttpClient client = new HttpClient())
            {
                string csvData = await client.GetStringAsync(sheetURL);

                if (string.IsNullOrEmpty(csvData))
                {
                    Debug.LogError("�����͸� �ٿ�ε����� ���߰ų� ��Ʈ�� ����ֽ��ϴ�.");
                    return;
                }

                // 2. Resources ���� ��� Ȯ��
                string resourcesPath = Path.Combine(Application.dataPath, "Resources");
                if (!Directory.Exists(resourcesPath))
                {
                    Directory.CreateDirectory(resourcesPath);
                }

                // 3. �ٿ�ε��� �����͸� "Localization.csv" ���Ϸ� ����
                string filePath = Path.Combine(resourcesPath, outputFileName);
                File.WriteAllText(filePath, csvData);

                // 4. Unity �����Ͱ� ������ �ν��ϵ��� ���ΰ�ħ
                AssetDatabase.Refresh();

                Debug.Log($"<color=green>�ٿ�ε� �Ϸ�! 'Assets/Resources/Localization.csv' �� ����Ǿ����ϴ�.</color>");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"������ �ٿ�ε� ����: {e.Message}");
        }
    }
}
