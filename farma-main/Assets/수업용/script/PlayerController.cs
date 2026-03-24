using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{
    private NewActions inputActions;

    private Vector2 moveInput;
    private Rigidbody player_rigidbody;

    public float jumpForce = 1.1f;

    [Header("바닥 감지 레이케스트")]
    public float rayLength = 1.1f;
    public LayerMask groundLayer;
    private bool isGrounded;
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
        if (isGrounded)
        {
            player_rigidbody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }

    }

    private void Update()
    {
        Vector3 origin = transform.position;
        Vector3 direction = Vector3.down;

        Debug.DrawRay(origin, direction * rayLength, Color.red);

        if(Physics.Raycast(origin, direction, rayLength, groundLayer))
        {
            isGrounded = true;
        }
        else
        {
            isGrounded = false;
        }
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
