using System;
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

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
                GameObject itemManagerPerfap = new GameObject("itemManagerPerfap", typeof(RectTransform));                item.transform.SetParent(itemManagerPerfap.transform);
                itemManagerPerfap.transform.SetParent(SlotManages[i].transform);
                itemManagerPerfap.tag = "ItemUi";
                itemManagerPerfap.AddComponent<CanvasGroup>();
                itemManagerPerfap.AddComponent<ItemManager>();
                itemManagerPerfap.AddComponent<DraggableObject>();
                SlotManages[i].isEmpty = false;
                item.transform.localPosition = Vector3.zero;
                itemManagerPerfap.transform.position = SlotList[i].transform.position;
                break;
            }
        }
    }
}
