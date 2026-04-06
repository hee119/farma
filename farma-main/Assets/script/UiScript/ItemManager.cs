using System;
using System.Collections.Generic;
using UnityEngine;

public class ItemManager : MonoBehaviour
{
    public Type type;
    public int amount = 0;
    public Transform myMom;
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
