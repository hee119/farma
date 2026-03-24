using System;
using System.Collections.Generic;
using UnityEngine;

public class ItemManager : MonoBehaviour
{
    public maxAmount type;
    public int amount = 0;
    public Dictionary<string, int> max_Amount = new Dictionary<string, int>();
    public Transform myMom;
    public enum maxAmount
    {
        None = 1000,
        TOOL = 1,
        CROPS = 64
    }

    private void Awake()
    {
        foreach (var i in Enum.GetValues(typeof(maxAmount)))
        {
            max_Amount.Add(i.ToString(), (int)i);
        }
        type = maxAmount.None;
        myMom = transform.parent;
    }

    public bool IsMaxAmount(ItemManager itemManager)
    {
        ReturnAmount();
        if (type != itemManager.type)
        {
            return true;
        }

        if (amount + itemManager.amount >= (int)itemManager.type)
        {
            return true;
        }
        return false;
    }
    
    public int ReturnAmount()
    {
        amount = transform.childCount - 1;// 자식으로 둔 텍스트 때문에 뺀거임
        return amount;
    }

    public void SetType()
    {
        if(transform.GetChild(1) != null)
            type = (maxAmount)Enum.Parse(typeof(maxAmount), transform.GetChild(1).GetComponent<PrefapInfo>()._type);
    }
}
