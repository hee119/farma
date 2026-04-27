using UnityEngine;

public class Open2 : MonoBehaviour
{

    public GameObject targetObject;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            targetObject.SetActive(true);
        }
    }
}
