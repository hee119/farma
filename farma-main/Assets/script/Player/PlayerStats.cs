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
    public CapsuleCollider playerCollider;
    public List<GearSlot> gearSlots = new List<GearSlot>();
    public TextMeshProUGUI hpText;
    public Slider hpSlider;
    public void Awake()
    {
        _prefabInfo = GetComponent<PrefabInfo>();
        playerMove = GetComponent<PlayerMove>();
        playerCollider = GetComponent<CapsuleCollider>();
        HpUIUpdate(GameManager.Instance.AllStats["Player"].hp);
    }

    public void Hit(int damage)
    {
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
        dieUI.SetActive(true);
        playerSprite.SetActive(false);
        playerMove.playerRb.linearVelocity = Vector3.zero;
        playerMove.enabled = false;
        playerCollider.enabled = false;
        if (PlayerHatbar.Instance.curentItmeManager.item != null)
        {
            PlayerHatbar.Instance.curentItmeManager.item.SetActive(false); 
        }
        foreach (GearSlot gearSlot in gearSlots)
        {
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
        
        dieUI.SetActive(false);
        playerSprite.SetActive(true);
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
    }

    public void HpUIUpdate(float hp)
    {
        float maxHp = GameManager.Instance.AllStats["Player"].hp;
        
        hpText.text = $"{Mathf.Max(0, hp)} / {maxHp}";
        
        hpSlider.value = hp / maxHp;
    }
}