using System.Collections;
using UnityEngine;

public class HpBar : MonoBehaviour
{
    public GameObject hpUi;

    private void Awake()
    {
        if (GameManager.Instance != null)
        {
            HpSet();
        }
    }

    private void HpSet()
    {
        for(int i = 0; i < GameManager.Instance.AllStats["Player"].hp; i++)
        {
            Debug.Log(i);
            Instantiate(hpUi, transform);
        }
        Debug.Log($"{GameManager.Instance.AllStats["Player"].hp}");

    }
}
