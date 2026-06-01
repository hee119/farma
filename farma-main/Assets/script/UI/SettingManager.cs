using UnityEngine;
using UnityEngine.InputSystem;
public class SettingManager : MonoBehaviour
{
    public static SettingManager Instance;
    public GameObject SettingObj;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }
        else Destroy(gameObject);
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
        SettingObj.SetActive(true);
    }
}
