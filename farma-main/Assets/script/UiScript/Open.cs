using UnityEngine;

public class Open : MonoBehaviour
{
    public GameObject target;

    public void OpenTarget()
    {
        target.SetActive(true);
    }
}
