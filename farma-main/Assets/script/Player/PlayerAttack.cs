using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
public class PlayerAttack : MonoBehaviour
{
    public Weapon weapon;
    
    public void OnLeftButton(InputAction.CallbackContext context)
    {
        if (context.performed && weapon != null)
        {
            StartCoroutine(weapon.AttackTimeCount());
        }
    }

    public void OnRightButton(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (PlayerHatbar.Instance.curentItmeManager.type == GameManager.Type.CROP)
            {
                CropManager.Instance.EatCrop();
                Debug.Log("OnRightButton");
            }
        }
    }
}
