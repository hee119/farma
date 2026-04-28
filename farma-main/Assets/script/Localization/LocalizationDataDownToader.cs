using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif
using System.IO;
using System.Net.Http;

[CreateAssetMenu(fileName = "LocalizationDownloader", menuName = "Class/Localization Downloader")]
public class LocalizationDataDownToader : ScriptableObject
{
    [Header("구글 시트 CSV 공유 URL")]
    [TextArea(3, 5)]
    public string sheetURL;

    [Header("저장될 파일 이름 (예: Localization.csv)")]
    public string outputFileName = "Localization.csv";

    [ContextMenu("Download Localization Data")]
    public async void DownloadData()
    {
        if (string.IsNullOrEmpty(sheetURL))
        {
            Debug.LogError("구글 시트 URL이 비어 있습니다.");
            return;
        }

        Debug.Log("로컬라이징 데이터 다운로드 시작...");

        try
        {
            // 1. HttpClient로 CSV 데이터 다운로드
            using (HttpClient client = new HttpClient())
            {
                string csvData = await client.GetStringAsync(sheetURL);

                if (string.IsNullOrEmpty(csvData))
                {
                    Debug.LogError("데이터를 다운로드하지 못했거나 내용이 비어 있습니다.");
                    return;
                }

                // 2. Resources 폴더 경로 확인
                string resourcesPath = Path.Combine(Application.dataPath, "Resources");
                if (!Directory.Exists(resourcesPath))
                {
                    Directory.CreateDirectory(resourcesPath);
                }

                // 3. 다운로드한 데이터를 파일로 저장
                string filePath = Path.Combine(resourcesPath, outputFileName);
                File.WriteAllText(filePath, csvData);

                // 4. 에디터에서만 AssetDatabase 새로고침
#if UNITY_EDITOR
                AssetDatabase.Refresh();
#endif

                Debug.Log($"<color=green>다운로드 완료! 'Assets/Resources/{outputFileName}' 에 저장되었습니다.</color>");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"로컬라이징 데이터 다운로드 실패: {e.Message}");
        }
    }
}