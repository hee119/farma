using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class AvailableStock : MonoBehaviour
{
    private PrefapInfo prefapInfo;
    public int randomAmount;
    void Awake()
    {
        prefapInfo = GetComponent<PrefapInfo>();
        randomAmount = Random.Range(1, GameManager.Instance.itemMaxAmout[(GameManager.Type)Enum.Parse(typeof(GameManager.Type), prefapInfo._type)]);
    }
    
    
}
