using UnityEngine;

public class Close : MonoBehaviour
{
    public GameObject target;

    public void CloseTarget()
    {
        target.SetActive(false);
    }
}
