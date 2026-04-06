using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ItemManager : MonoBehaviour
{
    public Type type;
    public int amount = 0;
    public Transform myMom;
    public string id;
    public enum Type
    {
        NONE = 1000,
        TOOL = 1,
        WEAPON = 2,
        CROPS = 3,
        SEED = 4
    }
    public Dictionary<Type, int> itemMaxAmout = new();
    private void Awake()
    {
        itemMaxAmout[Type.NONE] = 1000;
        itemMaxAmout[Type.TOOL] = 1;
        itemMaxAmout[Type.WEAPON] = 1;
        itemMaxAmout[Type.CROPS] = 64;
        itemMaxAmout[Type.SEED] = 64;

        type = Type.NONE;
        myMom = transform.parent;
    }

    public bool IsMaxAmount(ItemManager itemManager)
    {
        ReturnAmount();
        if (type != itemManager.type)
        {
            return true;
        }

        if (amount + itemManager.amount >= (int)itemManager.itemMaxAmout[itemManager.type])
        {
            return true;
        }
        return false;
    }
    
    public int ReturnAmount()
    {
        return amount;
    }

    public void SetType(string _id, string _type)
    {
        id = _id;
        type = (Type)Enum.Parse(typeof(Type), _type);
    }
}
