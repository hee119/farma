using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class PlayerMove : MonoBehaviour
{
    Vector2 moveDirection;

    public float _speed = 0;
    public Rigidbody playerRb;
    public Tilemap tilemap;

    private PrefabInfo playerInfo;

    void Awake()
    {
        playerInfo = GetComponent<PrefabInfo>();
        playerRb = GetComponent<Rigidbody>();

        if (GameManager.Instance != null)
        {
            SetSpeed();
        }
    }

    void FixedUpdate()
    {
        bool isMoving = moveDirection != Vector2.zero && CanMove(moveDirection);

        if (isMoving)
        {
            playerRb.linearVelocity =
                new Vector3(moveDirection.x * _speed, 0f, moveDirection.y * _speed);
        }
        else
        {
            playerRb.linearVelocity = Vector3.zero;
        }

        if (PlayerAttack.Instance != null && PlayerAttack.Instance.animator != null)
        {
            PlayerAttack.Instance.animator.SetBool("1_Move", isMoving);
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        Vector2 input = context.ReadValue<Vector2>();
        moveDirection = input;

        if (input.x != 0)
        {
            float dir = Mathf.Sign(input.x);
            transform.localScale = new Vector3(-dir, 1, 1);
        }
    }

    public void SetSpeed()
    {
        _speed = Mathf.Min(playerInfo._speed, 10);
    }

    bool CanMove(Vector3 dir)
    {
        if (dir == Vector3.zero)
            return false;

        return !CheckTileWall(dir);
    }

    bool CheckTileWall(Vector3 dir)
    {
        Vector3 nextPos = transform.position + dir.normalized;
        Vector3Int cellPos = tilemap.WorldToCell(nextPos);

        var tile = tilemap.GetTile<CustomTile>(cellPos);

        return tile != null && tile.CurrentState == CustomTile.TileState.isWall;
    }

    private void OnCollisionEnter(Collision other)
    {
        MonsterLogic monster = other.gameObject.GetComponent<MonsterLogic>();

        if (monster != null && moveDirection != Vector2.zero)
        {
            Vector3 dir =
                monster.transform.position - transform.position;

            monster.ApplyKnockback(dir, 3f);
        }
    }
}