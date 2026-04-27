using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerAttack : MonoBehaviour
{
    public GameObject slash;
    
    void OnLeftButton(InputValue value)
    {
        if (value.isPressed)
        {
            slash.SetActive(true);
        }
    }

    void OnRightButton(InputValue value)
    {
        if (value.isPressed)
        {
            
        }
    }
}
