using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class AvailableStock : MonoBehaviour
{
    private PrefapInfo itemManager;
    public int randomAmount;
    void Start()
    {
        itemManager = GetComponent<PrefapInfo>();
        randomAmount = Random.Range(1, GameManager.Instance.itemMaxAmout[(GameManager.Type)Enum.Parse(typeof(GameManager.Type), itemManager._type)]);
    }
    
    
}
