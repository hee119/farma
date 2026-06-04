using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenLoader : MonoBehaviour
{
    public int nextSceneIndex = 1;
    
    public void LoadNextScene()
    {
        Time.timeScale = 1;
        DataManager.Instance.loadedFromSave = false;
        StartCoroutine(GameManager.Instance.AutoSaveRoutine());
        SceneManager.LoadScene(nextSceneIndex);
    }

    
        public void QuitGame()
        {
            Application.Quit();
        }
}
