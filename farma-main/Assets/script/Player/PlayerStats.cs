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

    public List<GearSlot> gearSlots = new List<GearSlot>();

    public TextMeshProUGUI hpText;
    public Slider hpSlider;

    private Coroutine hpRegenCoroutine;

    public float maxHp;

    public void Awake()
    {
        _prefabInfo = GetComponent<PrefabInfo>();
        playerMove = GetComponent<PlayerMove>();
        playerCollider = GetComponent<BoxCollider>();
        maxHp = GameManager.Instance.AllStats["Player"].hp;

        HpUIUpdate(_prefabInfo._hp);

        hpRegenCoroutine = StartCoroutine(HpRegen());
    }

    public void Hit(int damage)
    {
        if (playerDead) return; // ← 추가

        _prefabInfo._hp -= damage;
        HpUIUpdate(_prefabInfo._hp);

        if (_prefabInfo._hp <= 0)
        {
            StartCoroutine(Die());
        }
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

        if (PlayerHatbar.Instance.curentItmeManager.item != null)
        {
            PlayerHatbar.Instance.curentItmeManager.item.SetActive(false);
        }

        foreach (GearSlot gearSlot in gearSlots)
        {
            if (gearSlot == null) continue;
            gearSlot.DestroyGear();
            gearSlot.UnGear();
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

        if (PlayerHatbar.Instance.curentItmeManager.item != null)
        {
            PlayerHatbar.Instance.curentItmeManager.item.SetActive(true);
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
}