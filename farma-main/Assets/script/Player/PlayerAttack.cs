using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System;
public class PlayerAttack : MonoBehaviour
{
    public static PlayerAttack Instance;
    public Action playerClickLeft;
    public Action playerClickRight;
    public bool isHoldingRight;
    public Animator animator;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void OnLeftButton(InputAction.CallbackContext context)
    {
        if (context.performed)
            playerClickLeft?.Invoke();
    }

    public void OnRightButton(InputAction.CallbackContext context)
    {
        if (context.performed)
            playerClickRight.Invoke();

        if (context.started)
            isHoldingRight = true;

        if (context.canceled)
            isHoldingRight = false;
    }
}
