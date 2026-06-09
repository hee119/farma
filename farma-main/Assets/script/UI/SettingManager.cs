using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingManager : MonoBehaviour
{
    public static SettingManager Instance;

    public GameObject SettingObj;
    public List<GameObject> windows = new();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

            DontDestroyOnLoad(gameObject);
            if(SettingObj != null) DontDestroyOnLoad(SettingObj);

            FindWindows();

            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        FindWindows();
    }

    private void FindWindows()
    {
        windows.Clear();

        var objects = Object.FindObjectsByType<GameObject>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        foreach (var obj in objects)
        {
            if (obj.CompareTag("Window"))
            {
                windows.Add(obj);
            }
        }

        Debug.Log($"Window 개수: {windows.Count}");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            OnPause();
        }
    }

    private void OnPause()
    {
        GameObject lastOpenedWindow = null;
        int highestSiblingIndex = -1;

        foreach (var window in windows)
        {
            if (window == null || !window.activeInHierarchy)
                continue;

            int siblingIndex = window.transform.GetSiblingIndex();

            if (siblingIndex > highestSiblingIndex)
            {
                highestSiblingIndex = siblingIndex;
                lastOpenedWindow = window;
            }
        }

        // 다른 Window가 열려 있으면 가장 최근 창 닫기
        if (lastOpenedWindow != null)
        {
            lastOpenedWindow.SetActive(false);
            return;
        }

        // 열린 Window가 없으면 설정창 토글
        bool isActive = SettingObj.activeSelf;

        SettingObj.SetActive(!isActive);
        Time.timeScale = isActive ? 1 : 0;
    }
}