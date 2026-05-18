using UnityEngine;
using System.Collections;
using TMPro;
public class Monster : MonoBehaviour
{
    [Header("데이터 및 컴포넌트")]
    public MonsterData data; // 5차시에서 만든 Scriptable Object
    private Renderer meshRenderer;
    private Transform playerTransform;

    // AI 상태 정의
    public enum MonsterState { Idle, Trace, Attack, Dead }

    [Header("상태 및 AI")]
    public MonsterState currentState = MonsterState.Idle;
    public float traceDistance = 10f; // 추적 시작 거리
    public float attackDistance = 2f; // 공격 사정거리

    [Header("전투 및 피격 (Hit)")]
    public float hitDuration = 0.1f;  // 진동 지속 시간
    public float hitMagnitude = 0.2f; // 진동 세기

    [Header("UI 연출")]
    public GameObject damageTextPrefab;
    public Transform textSpawnPoint;

    private int currentHp;
    private bool isHitPlaying = false;
    private Vector3 originalLocalPos;

    bool isAttackCooldown;

    void Awake()
    {
        meshRenderer = GetComponent<Renderer>();

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    void OnEnable()
    {
        if (data != null)
        {
            currentHp = data.maxHp;
            gameObject.name = data.monsterName;

            if (meshRenderer != null)
            {
                meshRenderer.material.SetColor("_BaseColor", data.monsterColor);
            }
        }

        currentState = MonsterState.Idle;
        isHitPlaying = false;
        StartCoroutine(AIBrainRoutine());
    }

    private IEnumerator AIBrainRoutine()
    {
        while (currentState != MonsterState.Dead)
        {
            if (playerTransform == null)
            {
                currentState = MonsterState.Idle;
                yield return new WaitForSeconds(0.2f);
                continue;
            }

            float distance = Vector3.Distance(transform.position, playerTransform.position);

            if (distance <= attackDistance)
            {
                currentState = MonsterState.Attack;
            }
            else if (distance <= traceDistance)
            {
                currentState = MonsterState.Trace;
            }
            else
            {
                currentState = MonsterState.Idle;
            }

            yield return new WaitForSeconds(0.2f); // 0.2초마다 판단 (최적화)
        }
    }

    void Update()
    {
        if (currentState == MonsterState.Dead || isHitPlaying)
            return;

        switch (currentState)
        {
            case MonsterState.Idle:
                break;

            case MonsterState.Trace:
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    playerTransform.position,
                    data.moveSpeed * Time.deltaTime
                );
                transform.LookAt(playerTransform);
                break;

            case MonsterState.Attack:
                transform.LookAt(playerTransform);
                if (!isAttackCooldown)
                    StartCoroutine(AttackRoutine());
                break;
        }
    }

    public void TakeDamage(int damage)
    {
        if (currentState == MonsterState.Dead) return;
        currentHp -= damage;

        Debug.Log(data.monsterName + " 피격! 남은 체력: " + currentHp);
        ShowDamageText(damage);

        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowTargetHUD(data.monsterName, currentHp, data.maxHp);
        }

        if (!isHitPlaying)
        {
            originalLocalPos = transform.localPosition;
            StartCoroutine(HitRoutine());
        }

        if (currentHp <= 0)
        {
            Die();

            if (UIManager.Instance != null)
            {
                UIManager.Instance.HideTargetHUD();
            }
        }
    }

    private void ShowDamageText(int damage)
    {
        if (damageTextPrefab == null || textSpawnPoint == null) return;

        GameObject textObj = Instantiate(damageTextPrefab, textSpawnPoint.position, Quaternion.identity);
        TextMeshPro tmp = textObj.GetComponent<TextMeshPro>();

        if(tmp != null)
        {
            tmp.text = damage.ToString();
        }
    }

    private IEnumerator AttackRoutine()
    {
        isAttackCooldown = true;

        PlayerHealth playerHealth = playerTransform.GetComponent<PlayerHealth>();
        if(playerHealth != null)
        {
            playerHealth.TakeDamage(data.attackDamage);
            Debug.Log(data.monsterName + " 공격! " + data.attackDamage + " 데미지");
        }

        yield return new WaitForSeconds(data.attackCooldown);
        isAttackCooldown = false;
    }

    private IEnumerator HitRoutine()
    {
        isHitPlaying = true;
        float elapsed = 0f;

        while (elapsed < hitDuration)
        {
            float randomZ = Random.Range(-hitMagnitude, hitMagnitude);

            transform.localPosition = new Vector3(
                originalLocalPos.x,
                originalLocalPos.y,
                originalLocalPos.z + randomZ
            );

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalLocalPos;
        isHitPlaying = false;
    }

    private void Die()
    {
        Debug.Log(data.monsterName + " 처치 완료!");

        if(data.dropItemPrefab != null && data.dropItemData != null)
        {
            GameObject dropped = Instantiate(data.dropItemPrefab, transform.position, Quaternion.identity);

            DroppedItem itemscript = dropped.GetComponent<DroppedItem>();
            if(itemscript != null)
            {
                itemscript.itemInfo = data.dropItemData;
            }
        }
        currentState = MonsterState.Dead;
        gameObject.SetActive(false);

    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, traceDistance);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackDistance);
    }
}