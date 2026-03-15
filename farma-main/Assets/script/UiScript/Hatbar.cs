using System;
using UnityEngine;
using System.Collections.Generic;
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
        for (int i = 0; i < SlotList.Count; i++)
        {
            if (SlotManages[i].isEmpty)
            {
                SlotManages[i].itemPrefab = item;
                SlotManages[i].isEmpty = false;
                item.transform.position = SlotList[i].transform.position;
                Debug.Log(SlotManages[i].itemPrefab);
                break;
            }
        }
    }
}
