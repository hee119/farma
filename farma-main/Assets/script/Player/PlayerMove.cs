using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PlayerMove : MonoBehaviour
{
    Vector2 moveDirection;
    public float _speed = 0;
    SpriteRenderer sr;
    PlayerInfo playerInfo;
    void Awake()
    {
        playerInfo = GetComponent<PlayerInfo>();
        GameManager.Instance.GetData += setSpeed;
    }
    
    void FixedUpdate()
    {
        bool hasControl = moveDirection != Vector2.zero;
        if (hasControl)
        {
            transform.Translate(moveDirection * _speed * Time.deltaTime);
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

    void setSpeed()
    {
        _speed = GameManager.Instance.AllStats["Player"].speed;
    }
}
