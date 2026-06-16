using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System.Collections;
using System;

public class PlayerAttack : MonoBehaviour
{
    public static PlayerAttack Instance;
    public Action playerClickLeft;
    public Action playerClickRight;
    public bool isHoldingRight;
    public bool isHoldingLeft;
    public Animator animator;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void OnLeftButton(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject()) return;

            playerClickLeft?.Invoke();
        }

        if (context.started)
            isHoldingLeft = true;

        if (context.canceled)
            isHoldingLeft = false;
        
        
    }

    public void OnRightButton(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Debug.Log("우클릭 감지");

            if (EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject()) return;

            playerClickRight?.Invoke();
        }

        if (context.started)
            isHoldingRight = true;

        if (context.canceled)
            isHoldingRight = false;
    }
}