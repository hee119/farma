using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Weapon : MonoBehaviour
{
    PrefabInfo weaponInfo;
    public LayerMask monsterMask;
    public Collider myCollider;
    public float attackTime;
    public bool isAttack = false;
    private PrefabInfo playerInfo;
    private HashSet<Collider> hitTargets = new HashSet<Collider>();
    public void Awake()
    {
        weaponInfo = GetComponent<PrefabInfo>();
        myCollider = GetComponent<BoxCollider>();
        playerInfo = GameObject.FindGameObjectWithTag("Player").GetComponent<PrefabInfo>();
    }

    public void Start()
    {
        myCollider.enabled = false;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnEnable()
    {
        PlayerAttack.Instance.playerClickLeft += StartAttack;
    }
    
    public void OnDisable()
    {
        PlayerAttack.Instance.playerClickLeft -= StartAttack;
    }
    public void OnTriggerEnter(Collider other)
    {
        if (hitTargets.Contains(other)) return;
        
        MonsterLogic monsterScript = other.GetComponent<MonsterLogic>();
        
            if (monsterScript != null)
            {
                hitTargets.Add(other);
                SFXManager.Instance.Play("Punch");
                monsterScript.TakeDamage(weaponInfo._attack + (playerInfo._attack / 10));
                EquipmentManager.Instance.DurabilityControl();
            }
        Debug.Log("Attack");
    }

    void StartAttack()
    {
        StartCoroutine(AttackTimeCount());
    }

    public IEnumerator AttackTimeCount()
    {
        if (isAttack)
            yield break;
        Debug.Log("isAttack");
        hitTargets.Clear();
        isAttack = true;
        myCollider.enabled = true;
        float t = 0;
        while (t < attackTime)
        {
            t += Time.deltaTime;
            yield return null;
        }
        isAttack = false;
        myCollider.enabled = false;
    }
}
