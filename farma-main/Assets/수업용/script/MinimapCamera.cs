using UnityEngine;

public class MinimapCamera : MonoBehaviour
{
    private Transform playerTransform;

    private void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
            playerTransform = player.transform;
    }

    private void LateUpdate()
    {
        if (playerTransform == null) return;

        transform.position = new Vector3(playerTransform.position.x, transform.position.y, playerTransform.position.z);
    }
}
