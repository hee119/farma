using UnityEngine;

public class Close : MonoBehaviour
{
    public GameObject target;

    public void CloseTarget()
    {
        Time.timeScale = 1;
        target.SetActive(false);
    }
}
