using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class ItemManager : MonoBehaviour
{
    public GameManager.Type type;
    public int amount = 0;
    public Transform myMom;
    public string id;
    [FormerlySerializedAs("seedId")] public string tileId;
    private DraggableObject draggableObject;
    public Image image;
    public GameObject item;
    
    private void Awake()
    {
        

        type = GameManager.Type.NONE;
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

        if (amount + itemManager.amount >= (int)GameManager.Instance.itemMaxAmout[itemManager.type])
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
        Debug.Log($"TYPE RAW: [{_type}]");
        id = _id;
        type = (GameManager.Type)Enum.Parse(typeof(GameManager.Type), _type);
        tileId = _seedId;
    }

    public void UpdateAmount()
    {
        if (amount <= 0)
        {
            type = GameManager.Type.NONE;
            id = null;
            image.enabled = false;
            draggableObject.myAmount.text = "";
            item.SetActive(false);
            item = null;
            return;
        }
        if (amount > 1)
            draggableObject.myAmount.text = ReturnAmount().ToString();
        else
            draggableObject.myAmount.text = "";
    }
}
