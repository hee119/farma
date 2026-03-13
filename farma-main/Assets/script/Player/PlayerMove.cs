using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    Vector2 moveDirection;
    public float speed = 0;
    SpriteRenderer sr;
    void Awake()
    {
        
    }

    void Start()
    {
        
    }
    void FixedUpdate()
    {
        bool hasControl = moveDirection != Vector2.zero;
        if (hasControl)
        {
            transform.Translate(moveDirection * speed * Time.deltaTime);
        }
    }
    void OnMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();
        if (input != null)
        {
            moveDirection = new Vector2(input.x, input.y);
        }
    }
}
