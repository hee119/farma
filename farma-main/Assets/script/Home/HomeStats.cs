using System;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class HomeStats : MonoBehaviour
{
    private PrefapInfo prefapInfo;
    public GameObject dieUI;
    public TextMeshProUGUI hpText;
    public Slider hpSlider;
    public void Awake()
    {
        prefapInfo = GetComponent<PrefapInfo>();
        HpUIUpdate(GameManager.Instance.AllStats["Home"].hp);
    }

    public void Hit(int damage)
    {
        prefapInfo._hp -= damage;
        HpUIUpdate(prefapInfo._hp);
        if (prefapInfo._hp <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        dieUI.SetActive(true);
        gameObject.SetActive(false);
    }
    
    public void HpUIUpdate(float hp)
    {
        float maxHp = GameManager.Instance.AllStats["Player"].hp;
        
        hpText.text = $"{Mathf.Min(0, hp)} / {maxHp}";
        
        hpSlider.value = hp / maxHp;
    }
}
