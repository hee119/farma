using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class AvailableStock : MonoBehaviour
{
    private PrefabInfo _prefabInfo;
    public int randomAmount;
    private ItemClick itemClick;

    void Awake()
    {
        itemClick = GetComponent<ItemClick>();
        _prefabInfo = GetComponent<PrefabInfo>();
    }

    public void SetRandomAmount()
    {
        while (true)
        {
            if (GameManager.Instance != null)
            {
                randomAmount = Random.Range(1,
                    GameManager.Instance.itemMaxAmout[
                        (GameManager.Type)Enum.Parse(typeof(GameManager.Type), _prefabInfo._type)]);
                break;
            }
        }

        itemClick.AvailableStockAmountUpdate(randomAmount);
    }


}
