using System;
using System.Collections;
using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.UI;

public class PlayerStats : MonoBehaviour
{
    private PrefapInfo prefapInfo;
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
        prefapInfo = GetComponent<PrefapInfo>();
        playerMove = GetComponent<PlayerMove>();
        playerCollider = GetComponent<CapsuleCollider>();
        HpUIUpdate(GameManager.Instance.AllStats["Player"].hp);
    }

    public void Hit(int damage)
    {
        prefapInfo._hp -= damage;
        HpUIUpdate(prefapInfo._hp);    
        if (prefapInfo._hp <= 0)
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
        prefapInfo._hp = GameManager.Instance.AllStats["Player"].hp;
        prefapInfo._attack = GameManager.Instance.AllStats["Player"].attack;
        playerCollider.enabled = true;
        if (PlayerHatbar.Instance.curentItmeManager.item != null)
        {
            PlayerHatbar.Instance.curentItmeManager.item.SetActive(true); 
        }

        HpUIUpdate(prefapInfo._hp);
        playerDead = false;
    }

    public void HpUIUpdate(float hp)
    {
        float maxHp = GameManager.Instance.AllStats["Player"].hp;
        
        hpText.text = $"{Mathf.Max(0, hp)} / {maxHp}";
        
        hpSlider.value = hp / maxHp;
    }
}