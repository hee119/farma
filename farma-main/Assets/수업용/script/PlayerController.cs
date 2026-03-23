using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{
    private NewActions inputActions;

    private Vector2 moveInput;
    private Rigidbody player_rigidbody;
    void Awake()
    {
        player_rigidbody = GetComponent<Rigidbody>();

        inputActions = new NewActions();

        inputActions.player.Move.performed += OnMove;

        inputActions.player.Move.canceled += OnMoveCanceled;

        inputActions.player.Jump.performed += OnJump;
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    private void OnMoveCanceled(InputAction.CallbackContext context)
    {
        moveInput = Vector2.zero;
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Vector3 jumpDirection = new Vector3(0f, 3f, 0f);
            transform.Translate(jumpDirection);
        }

    }

    private void Update()
    {
        Vector3 moveDirection = new Vector3(moveInput.x, 0f, moveInput.y);
        transform.Translate(moveDirection * 5f * Time.deltaTime);
    }

    public void ApplySaveData(SaveData data)
    {
        player_rigidbody.isKinematic = true;

        transform.position = data.position;

        player_rigidbody.isKinematic = false;
    }
}
