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
    public Rigidbody playerRb;
    public Tilemap tilemap;
    private CustomTile tile;
    private PrefapInfo playerInfo;
    void Awake()
    {
        playerInfo = GetComponent<PrefapInfo>();
        playerRb = GetComponent<Rigidbody>();
        if (GameManager.Instance != null)
        {
            SetSpeed();
        }
    }
    
    void FixedUpdate()
    {
        if (CanMove(moveDirection))
        {
            playerRb.linearVelocity = new Vector3(moveDirection.x * _speed, 0f, moveDirection.y * _speed);
        }
        else
        {
            playerRb.linearVelocity = Vector3.zero;
        }
    }
    public void OnMove(InputAction.CallbackContext context)
    {
        
        Vector2 input = context.ReadValue<Vector2>();

        moveDirection = new Vector2(input.x, input.y);
        if (input.x != 0)
        {
            float dir = Mathf.Sign(input.x); 
            transform.localScale = new Vector3(-dir, 1, 1);
        }
    }

    public void SetSpeed()
    {
            _speed = playerInfo._speed;
    }
    
    bool CanMove(Vector3 dir)
    {
        if (dir == Vector3.zero)
            return false;

        if (CheckWallObject(dir))
            return false;

        if (CheckTileWall(dir))
            return false;

        return true;
    }

    bool CheckTileWall(Vector3 dir)
    {
        Vector3 playerPos = transform.position;
        Vector3 nextPos = (playerPos + dir.normalized);
        Vector3Int cellPos = tilemap.WorldToCell(nextPos);
        tile = tilemap.GetTile<CustomTile>(cellPos);
        if (tile != null && tile.CurrentState == CustomTile.TileState.isWall)
        {
            return true;
        }

        return false;
    }
    
    bool CheckWallObject(Vector3 dir)
    {
        float distance = 0.6f;
        int wallMask = LayerMask.GetMask("Building");

        return Physics.Raycast(transform.position, dir.normalized, distance, wallMask);
    }

    
}
