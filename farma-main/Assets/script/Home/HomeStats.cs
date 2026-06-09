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
    public bool homeDead = false;
    public void Awake()
    {
        _prefabInfo = GetComponent<PrefabInfo>();
        HpUIUpdate(_prefabInfo._hp);
        StartCoroutine(HpRegen());
    }

    public void Hit(int damage)
    {
        Debug.Log("hit");
       
        _prefabInfo._hp -= damage;
        Debug.Log(_prefabInfo._hp);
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
        homeDead = true;
        dieUI.SetActive(true);
        gameObject.SetActive(false);
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            player.GetComponent<PlayerStats>().dieUI.SetActive(false);
        }
        Time.timeScale = 0;
    }
    
    public void HpUIUpdate(float hp)
    {
        float maxHp = GameManager.Instance.AllStats["Home"].hp;
        
        hpText.text = $"{Mathf.Max(0, hp)} / {maxHp}";
        
        hpSlider.value = hp / maxHp;
    }
    
    private void OnCollisionEnter(Collision col)
    {
        Debug.Log("HOME COLLISION");
    }
    
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("HOME TRIGGER " + other.name);
    }
}
