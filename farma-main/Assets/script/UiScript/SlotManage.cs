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
        itemManagerObject = null;
        itemManager = null;

        foreach (Transform child in transform)
        {
            if (child.CompareTag("ItemUi"))
            {
                itemManagerObject = child.gameObject;
                break;
            }
        }

        if (itemManagerObject == null)
        {
            return -1; // 🔥 중요
        }

        itemManager = itemManagerObject.GetComponent<ItemManager>();

        if (itemManager == null)
        {
            return -1;
        }

        return itemManager.transform.GetSiblingIndex();
    }
}
