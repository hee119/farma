using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class HomeStats : MonoBehaviour
{
    private PrefabInfo _prefabInfo;
    public GameObject dieUI;
    public TextMeshProUGUI hpText;
    public Slider hpSlider;
    public void Awake()
    {
        _prefabInfo = GetComponent<PrefabInfo>();
        HpUIUpdate(GameManager.Instance.AllStats["Home"].hp);
        StartCoroutine(HpRegen());
    }

    public void Hit(int damage)
    {
        _prefabInfo._hp -= damage;
        HpUIUpdate(_prefabInfo._hp);
        if (_prefabInfo._hp <= 0)
        {
            Die();
        }
    }

    public IEnumerator HpRegen()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);
            
            _prefabInfo._hp = Mathf.Min(
                _prefabInfo._hp + 30,
                GameManager.Instance.AllStats["Home"].hp
            );

            HpUIUpdate(_prefabInfo._hp);
        }
    }
    
    public void Die()
    {
        dieUI.SetActive(true);
        gameObject.SetActive(false);
    }
    
    public void HpUIUpdate(float hp)
    {
        float maxHp = GameManager.Instance.AllStats["Home"].hp;
        
        hpText.text = $"{Mathf.Max(0, hp)} / {maxHp}";
        
        hpSlider.value = hp / maxHp;
    }
}
