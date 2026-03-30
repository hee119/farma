using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
public class slotManage : MonoBehaviour
{
    public GameObject slotOutLine { get; set; }
    public bool isSelected { get; set; }
    
    public GameObject itemManagereObject;
    public ItemManager itemManager;
    private void Awake()
    {
        if(slotOutLine == null)
        slotOutLine = transform.GetChild(0).gameObject;
        isSelected = false;
        SetItemManager();
    }

    public bool EmptySet(PrefapInfo targetItemInfo)
    {
        if(itemManager.ReturnAmount() < itemManager.itemMaxAmout[itemManager.type] && itemManager.type.ToString() == targetItemInfo._type || itemManager.type == ItemManager.Type.NONE)
            return true;
        else
        {
            return false;
        }
    }

    public int SetItemManager()
    {
        foreach (Transform child in transform)
        {
            if (child.CompareTag("ItemUi"))
            {
                itemManagereObject = child.gameObject;
                break;
            }
        }
        itemManager = itemManagereObject.GetComponent<ItemManager>();
        return itemManager.transform.GetSiblingIndex();
    }
}
