using UnityEngine;

public class Open2 : MonoBehaviour
{

    public GameObject targetObject;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            targetObject.SetActive(true);
        }
    }
}
