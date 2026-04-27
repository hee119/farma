using System;
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
using TMPro;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class Hatbar : MonoBehaviour
{
    public List<GameObject> SlotList = new List<GameObject>();
    public List<SlotManage> slotManages = new List<SlotManage>();
    private ItemManager itemManager;
    private Image itemImage;
    private DraggableObject drag;
    public void Awake()
    {
        for (int i = 0; i < SlotList.Count; i++)
        {
            slotManages.Add(SlotList[i].GetComponent<SlotManage>());
        }
    }
    public void CheckEmpty(GameObject item)
    {
        PrefapInfo targetItemInfo = item.GetComponent<PrefapInfo>();
        for (int i = 0; i < SlotList.Count; i++)
        {
            if(slotManages[i].EmptySet(targetItemInfo))
            {
                var itemManagerPrefab = transform;
                for (int j = 0; j < slotManages[i].transform.childCount; j++)
                {
                    if(slotManages[i].transform.GetChild(j).CompareTag("ItemUi"))
                    itemManagerPrefab = slotManages[i].transform.GetChild(j);
                }
                itemManager = slotManages[i].transform.GetChild(slotManages[i].SetItemManager()).GetComponent<ItemManager>();
                if (itemManager.id == targetItemInfo._id)
                {
                    drag = itemManagerPrefab.GetComponent<DraggableObject>();
                    itemManager.amount += 1;
                    drag.SetMyAmount(itemManager, drag);
                    return;
                }
                else
                {
                    itemImage = itemManagerPrefab.GetComponent<Image>();
                    drag = itemManagerPrefab.GetComponent<DraggableObject>();
                    itemImage.sprite = item.GetComponent<SpriteRenderer>().sprite;
                    itemImage.enabled = true;
                    Debug.Log(drag);
                    Debug.Log(itemManager);
                    drag.SetMyAmount(itemManager, drag);   
                    itemManager.SetType(targetItemInfo._id, targetItemInfo._type, targetItemInfo._tileId);
                    itemManager.amount = 1;
                    item.transform.localPosition = Vector3.zero;
                    return;
                }
            }
        }
    }
}
