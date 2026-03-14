using UnityEngine;
using UnityEngine.InputSystem;
public class InventoryUi : MonoBehaviour
{
    public GameObject inventory;
    void Start()
    {
        inventory.SetActive(false);
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            inventory.SetActive(!inventory.activeSelf);
        }
    }
}
