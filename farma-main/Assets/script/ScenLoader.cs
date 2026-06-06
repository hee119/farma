using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenLoader : MonoBehaviour
{
    public int nextSceneIndex = 1;
    
    public void LoadNextScene()
    {
        DataManager.Instance.isChangingScene = true;
        DataManager.Instance.loadedFromSave = false;
        DataManager.Instance.isFirstLoad = true;

        Time.timeScale = 1;
        
        DataManager.Instance.isChangingScene = false;
        LodingSceneController.LoadScene("GameScene");    
    }
    
        public void QuitGame()
        {
            Application.Quit();
        }
}
