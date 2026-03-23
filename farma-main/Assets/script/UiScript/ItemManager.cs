using System;
using System.Collections.Generic;
using UnityEngine;

public class ItemManager : MonoBehaviour
{
    public string type;
    public int amount = 1;
    public Dictionary<string, int> max_Amount = new Dictionary<string, int>();
    public Transform myMom;
    public enum maxAmount
    {
        TOOL = 1,
        CROPS = 64
    }

    private void Awake()
    {
        foreach (var i in Enum.GetValues(typeof(maxAmount)))
        {
            max_Amount.Add(i.ToString(), (int)i);
        }
        type = transform.GetChild(0).GetComponent<PrefapInfo>()._type;
        myMom = transform.parent;
    }

    public bool IsMaxAmount(ItemManager itemManager)
    {
        amount = transform.childCount;
        if (type != itemManager.type)
        {
            return true;
        }

        if (amount + itemManager.amount > max_Amount[type])
        {
            return true;
        }
        return false;
    }
    
    public int returnAmount()
    {
        return amount;
    }
}
