using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenLoader : MonoBehaviour
{
    public int nextSceneIndex = 1;
    
    public void LoadNextScene()
    {
        SceneManager.LoadScene(nextSceneIndex);
    }

    
        public void QuitGame()
        {
            Application.Quit();
        }
}
