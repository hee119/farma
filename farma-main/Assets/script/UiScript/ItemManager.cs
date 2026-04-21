using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class ItemManager : MonoBehaviour
{
    public Type type;
    public int amount = 0;
    public Transform myMom;
    public string id;
    [FormerlySerializedAs("seedId")] public string tileId;
    private DraggableObject draggableObject;
    public Image image;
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
        draggableObject = GetComponent<DraggableObject>();
        image = GetComponent<Image>();
    }

    public bool IsMaxAmount(ItemManager itemManager)
    {
        ReturnAmount();
        if (type != itemManager.type || id != itemManager.id)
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

    public void SetType(string _id, string _type, string _seedId)
    {
        id = _id;
        type = (Type)Enum.Parse(typeof(Type), _type);
        tileId = _seedId;
    }

    public void UpdateAmount()
    {
        if (amount <= 0)
        {
            type = Type.NONE;
            id = null;
            image.enabled = false;
            draggableObject.myAmount.text = "";
            return;
        }
        draggableObject.myAmount.text = ReturnAmount().ToString();

    }
}
