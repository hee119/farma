using TMPro;
using UnityEngine;

public class DamageText : MonoBehaviour
{
    public float moveSpeed = 2.0f;

    public float alphaSpeed = 2.0f;

    public float destroyTime = 2.0f;

    private TextMeshPro textMesh;
    private Color textColor;
    private Camera mainCamera;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textMesh = GetComponent<TextMeshPro>();
        textColor = textMesh.color;
        
        mainCamera = Camera.main;
        
        Destroy(gameObject, destroyTime);
    }

    // Update is called once per frame
    void Update()
    {
        if (mainCamera != null)
        {
            transform.rotation = mainCamera.transform.rotation;
        }
        
        transform.position += Vector3.up * Time.deltaTime * moveSpeed;

        textColor.a = Mathf.Lerp(textColor.a, 0, Time.deltaTime * alphaSpeed);
        textMesh.color = textColor;
    }
}
