using System;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    private PrefapInfo prefapInfo;
    public GameObject dieUI;
    public void Awake()
    {
        prefapInfo = GetComponent<PrefapInfo>();
    }

    public void Hit(int damage)
    {
        prefapInfo._hp -= damage;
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
}
