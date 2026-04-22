using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
public class slotManage : MonoBehaviour
{
    public GameObject slotOutLine { get; set; }
    public bool isSelected { get; set; }
    
    public GameObject itemManagerObject;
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
        if(itemManager.ReturnAmount() < GameManager.Instance.itemMaxAmout[itemManager.type] && itemManager.id == targetItemInfo._id || itemManager.type == GameManager.Type.NONE)
            return true;
        
            return false;
        
    }

    public int SetItemManager()
    {
        foreach (Transform child in transform)
        {
            if (child.CompareTag("ItemUi"))
            {
                itemManagerObject = child.gameObject;
                break;
            }
        }
        itemManager = itemManagerObject.GetComponent<ItemManager>();
        return itemManager.transform.GetSiblingIndex();
    }
}
