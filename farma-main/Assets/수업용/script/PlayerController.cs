using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("이동 설정")]
    public float walkSpeed = 3f;
    public float runSpeed = 6f;

    [Range(0f, 0.5f)]
    public float turnSmoothTime = 0.1f;
    private float turnSmoothVelocity;

    [Header("점프 및 바닥 감지")]
    public float jumpForce = 5f;
    public float rayLength = 0.2f;
    public LayerMask groundMask;

    [Header("전투 및 이펙트 설정")]
    public Transform attackPoint;
    public float attackRadius = 1.0f;
    public LayerMask monsterMask;
    public int attackDamage = 20;

    public GameObject prickEffectObject;
    public GameObject slashEffectObject;
    public GameObject slashEffectObject2;
    [Range(0f, 1f)]
    public float attackUnlockRatio = 0.8f;

    private Animator animator;
    private Rigidbody rb;
    public bool isGrounded;
    private bool isAttacking = false;

    private float currentSpeed;
    private float targetRotationAngle; // 목표 회전 각도 저장용
    private Vector3 moveDirection;      // 최종 이동 방향 저장용
    private Transform mainCameraTransform;

    public bool hasInput = false;
    public bool isRunning = false;
    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();

        if (Camera.main != null)
        {
            mainCameraTransform = Camera.main.transform;
        }

        if (prickEffectObject != null) prickEffectObject.SetActive(false);
        if (slashEffectObject != null) slashEffectObject.SetActive(false);
    }

    void Update()
    {
        if (GetComponent<PlayerHealth>().IsDead) return;
        if (isAttacking) return;

        // 공격 입력 체크
        if (Input.GetButtonDown("Fire1")) { StartCoroutine(AttackRoutine("Attack1")); return; }
        if (Input.GetButtonDown("Fire2")) { StartCoroutine(AttackRoutine("Attack2")); return; }

        // 바닥 감지
        Vector3 rayStartPoint = transform.position + Vector3.up * 0.1f;
        isGrounded = Physics.Raycast(rayStartPoint, Vector3.down, rayLength, groundMask);

        // 점프 입력
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }

        // 이동 입력 계산
        float rawX = Input.GetAxisRaw("Horizontal");
        float rawY = Input.GetAxisRaw("Vertical");

        hasInput = (rawX != 0f || rawY != 0f);

        Vector3 inputDirection = new Vector3(rawX, 0f, rawY).normalized;

        isRunning = Input.GetKey(KeyCode.LeftShift);
        currentSpeed = inputDirection.magnitude > 0 ? (isRunning ? runSpeed : walkSpeed) : 0f;

        if (inputDirection.magnitude >= 0.1f)
        {
            // 목표 각도만 계산해서 저장해둡니다.
            targetRotationAngle = Mathf.Atan2(inputDirection.x, inputDirection.z) * Mathf.Rad2Deg + mainCameraTransform.eulerAngles.y;
            moveDirection = Quaternion.Euler(0f, targetRotationAngle, 0f) * Vector3.forward;
        }
        else
        {
            moveDirection = Vector3.zero;
        }

        // 애니메이션 파라미터 업데이트
        if (animator != null)
        {
            float animationSpeedPercent = isRunning ? 1.0f : 0.5f;
            if (inputDirection.magnitude == 0) animationSpeedPercent = 0f;

            animator.SetFloat("MoveX", 0f, 0.1f, Time.deltaTime);
            animator.SetFloat("MoveY", animationSpeedPercent, 0.1f, Time.deltaTime);
            animator.SetFloat("Speed", animationSpeedPercent, 0.1f, Time.deltaTime);
        }
    }

    void FixedUpdate()
    {
        if (isAttacking) return;

        // 1. 회전 처리: transform.rotation 대신 rb.MoveRotation 사용 (떨림 방지의 핵심)
        if (moveDirection.magnitude >= 0.1f)
        {
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetRotationAngle, ref turnSmoothVelocity, turnSmoothTime);
            rb.MoveRotation(Quaternion.Euler(0f, angle, 0f));
        }

        // 2. 이동 처리
        Vector3 targetVelocity = moveDirection * currentSpeed;
        targetVelocity.y = rb.linearVelocity.y;
        rb.linearVelocity = targetVelocity;
    }

    void OnAnimatorMove()
    {
        if (isAttacking && isGrounded)
        {
            Vector3 newPosition = rb.position + animator.deltaPosition;
            rb.MovePosition(newPosition);
        }
    }

    private IEnumerator AttackRoutine(string triggerName)
    {
        isAttacking = true;
        animator.SetTrigger(triggerName);
        animator.SetFloat("Speed", 0f);
        animator.SetFloat("MoveX", 0f);
        animator.SetFloat("MoveY", 0f);

        yield return null;

        AnimatorStateInfo stateInfo = animator.IsInTransition(0) ? animator.GetNextAnimatorStateInfo(0) : animator.GetCurrentAnimatorStateInfo(0);
        float waitTime = 1.0f;

        if (stateInfo.IsTag("Attack") || stateInfo.IsName("Attack1") || stateInfo.IsName("Attack2"))
        {
            waitTime = stateInfo.length;
        }

        yield return new WaitForSeconds(waitTime * attackUnlockRatio);
        isAttacking = false;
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
        if (slashEffectObject != null)
        {
            slashEffectObject.SetActive(false);
            slashEffectObject.SetActive(true);
            StartCoroutine(DisableEffectRoutine(slashEffectObject, 1.5f));
        }
    }

    public void OnSlash4()
    {
        if (slashEffectObject != null)
        {
            slashEffectObject2.SetActive(false);
            slashEffectObject2.SetActive(true);
            StartCoroutine(DisableEffectRoutine(slashEffectObject2, 1.5f));
        }
    }

    public void OnAttackHit()
    {
        if (attackPoint == null) return;
        Collider[] hitMonsters = Physics.OverlapSphere(attackPoint.position, attackRadius, monsterMask);
        foreach (Collider monster in hitMonsters)
        {
            Monster monsterScript = monster.GetComponent<Monster>();
            if (monsterScript != null)
            {
                monsterScript.TakeDamage(attackDamage);
            }
        }
    }

    private IEnumerator DisableEffectRoutine(GameObject effectObj, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (effectObj != null)
        {
            effectObj.SetActive(false);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }

    public void ApplySaveData(SaveData data)
    {
        if (data != null)
        {
            transform.position = data.position;
        }
    }
}