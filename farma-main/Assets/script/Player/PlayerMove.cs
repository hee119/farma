using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityEngine.Tilemaps;

public class PlayerMove : MonoBehaviour
{
    Vector2 moveDirection;
    public float _speed = 0;
    SpriteRenderer sr;
    Rigidbody playerRb;
    public Tilemap tilemap;
    private CustomTile tile;
    void Awake()
    {
        playerRb = GetComponent<Rigidbody>();
        if (GameManager.Instance != null)
        {
            SetSpeed();
        }
    }
    
    void FixedUpdate()
    {
        if (CanIGo())
        {
            playerRb.linearVelocity = new Vector3(moveDirection.x * _speed, 0f, moveDirection.y * _speed);
        }
        else
        {
            playerRb.linearVelocity = Vector3.zero;
        }
    }
    void OnMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();
        moveDirection = new Vector2(input.x, input.y);
    }

    void SetSpeed()
    {
        _speed = GameManager.Instance.AllStats["Player"].speed;
    }

    bool CanIGo()
    {
        Vector3 playerPos = transform.position;
        Vector3 dir = new Vector3(moveDirection.x, 0f, moveDirection.y);
        Vector3 nextPos = (playerPos + dir);
        Vector3Int cellPos = tilemap.WorldToCell(nextPos);
        tile = tilemap.GetTile<CustomTile>(cellPos);
        Debug.Log($"nextPos is {nextPos}");
        Debug.Log($"cellPos is {cellPos}");
        Debug.Log($"tile is {tile}");
        if (tile != null && tile.isWall == true)
        {
            return false;
        }

        return true;
    }
}
