using System;
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
using TMPro;

public class Hatbar : MonoBehaviour
{
    public List<GameObject> SlotList = new List<GameObject>();
    public List<slotManage> SlotManages = new List<slotManage>();
    public void Awake()
    {
        for (int i = 0; i < SlotList.Count; i++)
        {
            SlotManages.Add(SlotList[i].GetComponent<slotManage>());
        }
    }
    public void CheckEmpty(GameObject item)
    {
        PrefapInfo targetItemInfo = item.GetComponent<PrefapInfo>();
        for (int i = 0; i < SlotList.Count; i++)
        {
            if(SlotManages[i].EmptySet(targetItemInfo))
            {
                var itemManagerPrefap = transform;
                for (int j = 0; j < SlotManages[i].transform.childCount; j++)
                {
                    if(SlotManages[i].transform.GetChild(j).CompareTag("ItemUi"))
                    itemManagerPrefap = SlotManages[i].transform.GetChild(j);
                }
                item.transform.SetParent(itemManagerPrefap);
                ItemManager itemManager = SlotManages[i].transform.GetChild(SlotManages[i].SetItemManager()).GetComponent<ItemManager>();
                DraggableObject drag = itemManagerPrefap.GetComponent<DraggableObject>();
                Debug.Log(drag);
                Debug.Log(itemManager);
                drag.SetMyAmount(itemManager, drag);   
                itemManager.SetType();
                item.transform.localPosition = Vector3.zero;
                break;
            }
        }
    }
}
