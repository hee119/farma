using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("이동 설정")]
    public float walkSpeed = 3f;
    public float runSpeed = 6f;

    [Header("점프 및 바닥 감지")]
    public float jumpForce = 5f;
    public float rayLength = 0.2f;
    public LayerMask groundMask;

    private Animator animator;
    private Rigidbody rb;
    private bool isGrounded;
    private bool isAttacking = false;

    private Vector3 moveInput;
    private float currentSpeed;

    [Header("공격 및 이벤트 설정")]
    public GameObject prickEffectObject;
    public GameObject SlashEffectObject1;
    public GameObject SlashEffectObject2;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();

        if (prickEffectObject != null) prickEffectObject.SetActive(false);
        if (SlashEffectObject1 != null) SlashEffectObject1.SetActive(false);
        if (SlashEffectObject2 != null) SlashEffectObject2.SetActive(false);
    }

    void Update()
    {
        if (isAttacking) return;

        if (Input.GetButtonDown("Fire1"))
        {
            StartCoroutine(AttackRoutine());
            return;
        }

        if (Input.GetButtonDown("Fire2"))
        {
            StartCoroutine(AttackRoutine2());
            return;
        }
        Vector3 rayStartPoint = transform.position + Vector3.up * 0.1f;
        isGrounded = Physics.Raycast(rayStartPoint, Vector3.down, rayLength, groundMask);

        float rawX = Input.GetAxisRaw("Horizontal");
        float rawY = Input.GetAxisRaw("Vertical");
        moveInput = new Vector3(rawX, 0, rawY).normalized;

        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        currentSpeed = moveInput.magnitude > 0 ? (isRunning ? runSpeed : walkSpeed) : 0f;

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }

        if (animator != null)
        {
            animator.SetFloat("MoveX", moveInput.x, 0.1f, Time.deltaTime);
            animator.SetFloat("MoveY", moveInput.z, 0.1f, Time.deltaTime);

            float animationSpeedPercent = isRunning ? 1.0f : 0.5f;
            if (moveInput.magnitude == 0) animationSpeedPercent = 0f;

            animator.SetFloat("Speed", animationSpeedPercent, 0.1f, Time.deltaTime);
        }
    }

    void FixedUpdate()
    {
        // 공격 중일 때는 여기서 강제로 멈추지 않고 OnAnimatorMove에 물리 이동을 맡깁니다.
        if (isAttacking) return;

        Vector3 targetVelocity = moveInput * currentSpeed;
        targetVelocity.y = rb.linearVelocity.y;
        rb.linearVelocity = targetVelocity;
    }

    // 루트 모션을 물리 엔진에 안전하게 적용하는 전용 함수
    void OnAnimatorMove()
    {
        // 공격 중일 때만 애니메이션이 요구하는 이동량(deltaPosition)을 리지드바디에 밀어 넣습니다.
        if (isAttacking && isGrounded)
        {
            Vector3 newPosition = rb.position + animator.deltaPosition;
            rb.MovePosition(newPosition);
        }
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;

        animator.SetTrigger("Attack");

        animator.SetFloat("Speed", 0f);
        animator.SetFloat("MoveX", 0f);
        animator.SetFloat("MoveY", 0f);

        yield return null;

        AnimatorStateInfo stateInfo = animator.IsInTransition(0) ? animator.GetNextAnimatorStateInfo(0) : animator.GetCurrentAnimatorStateInfo(0);

        float waitTime = 1.0f;

        if (stateInfo.IsName("Attack"))
        {
            waitTime = stateInfo.length;
        }

        yield return new WaitForSeconds(waitTime);

        isAttacking = false;
    }

    private IEnumerator AttackRoutine2()
    {
        isAttacking = true;

        animator.SetTrigger("Attack2");

        animator.SetFloat("Speed", 0f);
        animator.SetFloat("MoveX", 0f);
        animator.SetFloat("MoveY", 0f);

        yield return null;

        AnimatorStateInfo stateInfo = animator.IsInTransition(0) ? animator.GetNextAnimatorStateInfo(0) : animator.GetCurrentAnimatorStateInfo(0);

        float waitTime = 1.0f;

        if (stateInfo.IsName("Attack2"))
        {
            waitTime = stateInfo.length;
        }

        yield return new WaitForSeconds(waitTime);

        isAttacking = false;
    }

    public void ApplySaveData(SaveData data)
    {
        if (data != null)
        {
            transform.position = data.position;
        }
    }

    public void OnSlash2()
    {
        if (prickEffectObject != null)
        {
            prickEffectObject.SetActive(false);
            prickEffectObject.SetActive(true);
            StartCoroutine(DisableEffectRoutine(prickEffectObject, 1.5f));
        }
    }

    public void OnSlash3()
    {
        if (SlashEffectObject1 != null)
        {
            SlashEffectObject1.SetActive(false);
            SlashEffectObject1.SetActive(true);
            StartCoroutine(DisableEffectRoutine(SlashEffectObject1, 0.5f));
        }
    }

    public void OnSlash4()
    {
        if (SlashEffectObject2 != null)
        {
            SlashEffectObject2.SetActive(false);
            SlashEffectObject2.SetActive(true);
            StartCoroutine(DisableEffectRoutine(SlashEffectObject2, 1.5f));
        }
    }

    public IEnumerator DisableEffectRoutine(GameObject effectObj, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (effectObj != null)
        {
            effectObj.SetActive(false);
        }
    }
}