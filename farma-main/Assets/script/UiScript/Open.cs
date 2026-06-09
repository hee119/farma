using UnityEngine;

public class Open : MonoBehaviour
{
    public GameObject target;

    public void OpenTarget()
    {
        target.SetActive(true);
    }

    public void Setting()
    {
        if (target == null)
        {
            target = null;
            foreach (var obj in Resources.FindObjectsOfTypeAll<GameObject>())
            {
                if (obj.CompareTag("Set"))
                {
                    target = obj;
                    break;
                }
            }
        }
    }
}
