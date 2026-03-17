using UnityEngine;

public class HpBar : MonoBehaviour
{
    public GameObject hpUi;

    private void Awake()
    {
        PlayerInfo.Instance.OnPlayerDataLoaded += HpSet;
    }

    private void HpSet()
    {
        for(int i = 0; i < PlayerInfo.Instance.hp; i++)
        {
            Instantiate(hpUi, transform);
        }
    }
}
