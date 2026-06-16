using System;
using System.Collections;
using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.UI;

public class PlayerStats : MonoBehaviour
{
    private PrefabInfo _prefabInfo;

    public GameObject dieUI;
    public int respawnTime;
    public TextMeshProUGUI respawnTimeText;

    public GameObject playerSprite;
    public PlayerMove playerMove;
    public bool playerDead;
    public BoxCollider playerCollider;
    
    public TextMeshProUGUI hpText;
    public Slider hpSlider;

    private Coroutine hpRegenCoroutine;

    public float maxHp;
    
    public Hatbar hatbar;
    private Renderer[] renderers;
    private Material[][] originalMaterials;
    public Material hitMaterial;
    private Coroutine hitCoroutine;    
    public void Awake()
    {
        _prefabInfo = GetComponent<PrefabInfo>();
        playerMove = GetComponent<PlayerMove>();
        playerCollider = GetComponent<BoxCollider>();
        hatbar = FindAnyObjectByType<Hatbar>();
        maxHp = GameManager.Instance.AllStats["Player"].hp;
        renderers = GetComponentsInChildren<Renderer>(true);

        originalMaterials = new Material[renderers.Length][];

        for (int i = 0; i < renderers.Length; i++)
        {
            originalMaterials[i] = renderers[i].materials;
        }
        
        HpUIUpdate(_prefabInfo._hp);

        hpRegenCoroutine = StartCoroutine(HpRegen());
    }

    public void Start()
    {
      
    }

    public void Hit(int damage)
    {
        if (playerDead) return;
        StartCoroutine(HitRoutine());
        _prefabInfo._hp -= damage;
        HpUIUpdate(_prefabInfo._hp);

        int count = hatbar.slotManages.Count;
        // 마지막 3개 슬롯 (방어구 슬롯)
        List<ItemManager> armorSlots = new List<ItemManager>
        {
            hatbar.slotManages[count - 3].itemManager,
            hatbar.slotManages[count - 2].itemManager,
            hatbar.slotManages[count - 1].itemManager,
        };

        int equippedCount = 0; 
        for (int i = 0; i < armorSlots.Count; i++)
        {
            if (armorSlots[i] == null) continue;
            if (armorSlots[i].id != null && armorSlots[i].type != GameManager.Type.NONE)
                equippedCount++;
        }

        if (equippedCount > 0)
        {
            float durabilityLoss = 1f / equippedCount;

            for (int i = 0; i < armorSlots.Count; i++)
            {
                if (armorSlots[i] == null) continue;
                if (armorSlots[i].id != null && armorSlots[i].type != GameManager.Type.NONE)
                {
                    armorSlots[i].itemObject.GetComponent<PrefabInfo>()._durability -= durabilityLoss;
                    armorSlots[i].UpdateDurabilityBar(); 
                    if (armorSlots[i].itemObject.GetComponent<PrefabInfo>()._durability <= 0)
                    {
                        armorSlots[i].amount = 0;
                        armorSlots[i].UpdateAmount();
                        GearSlot gearSlot = armorSlots[i].GetComponentInParent<GearSlot>();
                        gearSlot.UnGear();
                        gearSlot.DestroyGear();
                    }
                }
            }
        }

        if (_prefabInfo._hp <= 0)
            StartCoroutine(Die());
    }

    public IEnumerator Die()
    {
        if (playerDead)
            yield break;

        playerDead = true;

        // 🔥 HP 재생 정지
        if (hpRegenCoroutine != null)
        {
            StopCoroutine(hpRegenCoroutine);
            hpRegenCoroutine = null;
        }

        dieUI.SetActive(true);
        PlayerAttack.Instance.animator.SetBool("isDeath", true);
        PlayerAttack.Instance.animator.SetTrigger("4_Death");

        playerMove.playerRb.linearVelocity = Vector3.zero;
        playerMove.enabled = false;
        playerCollider.enabled = false;

        if (PlayerHatbar.Instance.curentItmeManager.itemObject != null)
        {
            PlayerHatbar.Instance.curentItmeManager.itemObject.SetActive(false);
        }

        float t = 0;
        while (t < respawnTime)
        {
            t += Time.deltaTime;
            yield return null;

            int remainTime = respawnTime - Mathf.FloorToInt(t);
            respawnTimeText.text = remainTime.ToString();
        }

        // ======================
        // 🔥 리스폰
        // ======================

        dieUI.SetActive(false);
        PlayerAttack.Instance.animator.SetBool("isDeath", false);
        playerMove.enabled = true;

        _prefabInfo._hp = GameManager.Instance.AllStats["Player"].hp;
        _prefabInfo._attack = GameManager.Instance.AllStats["Player"].attack;

        playerCollider.enabled = true;

        if (PlayerHatbar.Instance.curentItmeManager.itemObject != null)
        {
            PlayerHatbar.Instance.curentItmeManager.itemObject.SetActive(true);
        }

        HpUIUpdate(_prefabInfo._hp);

        playerDead = false;

        // 🔥 HP 재생 다시 시작
        hpRegenCoroutine = StartCoroutine(HpRegen());
    }

    public IEnumerator HpRegen()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);

            if (playerDead)
                continue;

            _prefabInfo._hp = Mathf.Min(
                _prefabInfo._hp + 1,
                maxHp
            );

            HpUIUpdate(_prefabInfo._hp);
        }
    }

    public void HpUIUpdate(float hp)
    {

        hpText.text = $"{Mathf.Max(0, hp)} / {maxHp}";
        hpSlider.value = hp / maxHp;
    }
    
    IEnumerator HitRoutine()
    {
        // 이미 실행 중이면 중복 방지
        if (hitCoroutine != null)
            StopCoroutine(hitCoroutine);

        // hit 머티리얼 적용
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null) continue;

            Material[] mats = renderers[i].materials;

            for (int j = 0; j < mats.Length; j++)
            {
                mats[j] = hitMaterial;
            }

            renderers[i].materials = mats;
        }

        yield return new WaitForSeconds(0.1f);

        // 원래 복구
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null) continue;

            renderers[i].materials = originalMaterials[i];
        }

        hitCoroutine = null;
    }
}