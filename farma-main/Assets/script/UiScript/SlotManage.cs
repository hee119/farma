using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
public class SlotManage : MonoBehaviour
{
    public GameObject slotOutLine;
    public bool isSelected { get; set; }
    
    public GameObject itemManagerObject;
    public ItemManager itemManager;
    private void Awake()
    {
        if(slotOutLine == null)
        slotOutLine = transform.GetChild(0).gameObject;
        if(slotOutLine == null)
        {
            Debug.LogError(this);
        }
        isSelected = false;
        SetItemManager();
    }

    public bool EmptySet(PrefabInfo targetItemInfo)
    {
        if(itemManager.ReturnAmount() < GameManager.Instance.itemMaxAmout[itemManager.type] && itemManager.id == targetItemInfo._id || itemManager.type == GameManager.Type.NONE && string.IsNullOrEmpty(itemManager.id))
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
