using System;
using System.Collections.Generic;
using UnityEngine;

public class ItemManager : MonoBehaviour
{
    public Type type;
    public int amount = 0;
    public Dictionary<string, int> max_Amount = new Dictionary<string, int>();
    public Transform myMom;
    public enum Type
    {
        None = 1000,
        TOOL = 1,
        CROPS = 64
    }

    private void Awake()
    {
        foreach (var i in Enum.GetValues(typeof(Type)))
        {
            max_Amount.Add(i.ToString(), (int)i);
        }
        type = Type.None;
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
        amount = transform.childCount - 1;// �ڽ����� �� �ؽ�Ʈ ������ ������
        return amount;
    }

    public void SetType()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            if(transform.GetChild(i).CompareTag("ItemUi"))
            type = (Type)Enum.Parse(typeof(Type), transform.GetChild(i).GetComponent<PrefapInfo>()._type);
        }
            
    }
}
