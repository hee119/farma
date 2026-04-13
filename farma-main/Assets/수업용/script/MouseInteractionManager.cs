using UnityEngine;
using UnityEngine.InputSystem;

public class MouseInteractionManager : MonoBehaviour
{
    private Camera mainCamera;

    [Header("설정")]
    public float maxDistance = 100f;
    public LayerMask interactableLayer;

    void Awake()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            PerformMouseRaycast();
        }
    }

    private void PerformMouseRaycast()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = mainCamera.ScreenPointToRay(mousePosition);

        //레이저에 맞은 정보를 담을 변수 준비
        RaycastHit hitInfo;

        Debug.DrawRay(ray.origin, ray.direction * maxDistance,
            Color.yellow, 0.5f);

        if (Physics.Raycast(ray.origin, ray.direction,
                out hitInfo, maxDistance, interactableLayer))
        {
            GameObject hitObject = hitInfo.collider.gameObject;
            Debug.Log($"클릭함: {hitObject.name}, 맞은 지점: {hitInfo.point}");

            if (hitObject.GetComponent<Monster>() != null)
            {
                hitObject.GetComponent<Monster>().TakeDamage(20);
            }
            else
            {
                ChangeObjectColor(hitObject);
            }
        }
    }

    private void ChangeObjectColor(GameObject obj)
    {
        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer != null)
        {
            Color randomColor = new Color(Random.value, Random.value,
                Random.value);

            renderer.material.SetColor("_BaseColor", randomColor);
        }
    }
}