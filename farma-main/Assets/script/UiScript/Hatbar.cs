using System;
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
using TMPro;

public class Hatbar : MonoBehaviour
{
    public List<GameObject> SlotList = new List<GameObject>();
    public List<slotManage> SlotManages = new List<slotManage>();
    public InventoryUi inventory;
    public void Awake()
    {
        for (int i = 0; i < SlotList.Count; i++)
        {
            SlotManages.Add(SlotList[i].GetComponent<slotManage>());
        }
    }
    public void CheckEmpty(GameObject item)
    {
        for (int i = 0; i < SlotList.Count; i++)
        {
            if(SlotManages[i].EmptySet())
            {
                var itemManagerPerfap = SlotManages[i].transform.GetChild(2);
                item.transform.SetParent(itemManagerPerfap);
                ItemManager itemManager = SlotManages[i].transform.GetChild(SlotManages[i].SetItemManager()).GetComponent<ItemManager>();
                itemManagerPerfap.GetComponent<DraggableObject>().SetMyAmount(itemManager);
                itemManager.SetType();
                SlotManages[i].isEmpty = false;
                item.transform.localPosition = Vector3.zero;
                break;
            }
        }
    }
}
