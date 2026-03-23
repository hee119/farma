using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
public class slotManage : MonoBehaviour
{
    public bool isEmpty {get;set;} = true;
    public GameObject slotOutLine { get; set; }
    public bool isSelected { get; set; }

    public GameObject ItemManagereObject;
    public ItemManager ItemManager;
    private void Awake()
    {
        if(slotOutLine == null)
        slotOutLine = transform.GetChild(0).gameObject;
        isSelected = false;
        SetItemManager();
    }

    public bool EmptySet()
    {
        if (ItemManager.ReturnAmount() > (int)ItemManager.type)
            return false;
        else
            return true;
    }

    public int SetItemManager()
    {
        foreach (Transform child in transform)
        {
            if (child.CompareTag("ItemUi"))
            {
                ItemManagereObject = child.gameObject;
                break;
            }
        }
        ItemManager = ItemManagereObject.GetComponent<ItemManager>();
        return ItemManager.transform.GetSiblingIndex();
    }
}
