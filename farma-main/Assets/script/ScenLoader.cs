using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenLoader : MonoBehaviour
{
    public void Awake()
    {
        DontDestroyOnLoad(this);
    }
    
    public void LoadNextScene()
    {
        DataManager.Instance.isChangingScene = true;
        DataManager.Instance.loadedFromSave = false;
        DataManager.Instance.isFirstLoad = true;

        Time.timeScale = 1;
    
        DataManager.Instance.isChangingScene = false;
        GameManager.Instance.totalPlayTime = 0;

        LodingSceneController.LoadScene("GameScene");    
    
        StartCoroutine(RestartAutoSaveAfterLoad());
    }

    private IEnumerator RestartAutoSaveAfterLoad()
    {
        yield return new WaitUntil(() => SceneManager.GetActiveScene().name == "LodingScene");
        Debug.Log(SceneManager.GetActiveScene().name);
        if (GameManager.Instance.autoSaveCoroutine != null)
            GameManager.Instance.StopCoroutine(GameManager.Instance.autoSaveCoroutine);

        GameManager.Instance.autoSaveCoroutine = GameManager.Instance.StartCoroutine(GameManager.Instance.AutoSaveRoutine());
    }
    
        public void QuitGame()
        {
            Application.Quit();
        }
}
