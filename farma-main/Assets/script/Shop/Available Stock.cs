using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class AvailableStock : MonoBehaviour
{
    private PrefapInfo prefapInfo;
    public int randomAmount;
    private ItemClick itemClick;

    void Awake()
    {
        itemClick = GetComponent<ItemClick>();
    }
    void Start()
    {
        prefapInfo = GetComponent<PrefapInfo>();
        while (true)
        {
            if(GameManager.Instance != null)
            {
                randomAmount = Random.Range(1, GameManager.Instance.itemMaxAmout[(GameManager.Type)Enum.Parse(typeof(GameManager.Type), prefapInfo._type)]);
                break;
            }
        }
        itemClick.AvailableStockAmountUpdate(randomAmount);
    }
    
    
}
