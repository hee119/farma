using System;
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
using TMPro;
using UnityEngine.UI;

public class Hatbar : MonoBehaviour
{
    public List<GameObject> SlotList = new List<GameObject>();
    public List<slotManage> SlotManages = new List<slotManage>();
    private ItemManager itemManager;
    private Image itemImage;
    private DraggableObject drag;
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
                var itemManagerPrefab = transform;
                for (int j = 0; j < SlotManages[i].transform.childCount; j++)
                {
                    if(SlotManages[i].transform.GetChild(j).CompareTag("ItemUi"))
                    itemManagerPrefab = SlotManages[i].transform.GetChild(j);
                }
                itemManager = SlotManages[i].transform.GetChild(SlotManages[i].SetItemManager()).GetComponent<ItemManager>();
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
                    itemManager.amount = 1;
                    drag.SetMyAmount(itemManager, drag);   
                    itemManager.SetType(targetItemInfo._id, targetItemInfo._type, targetItemInfo._tileId);
                    item.transform.localPosition = Vector3.zero;
                    return;
                }
            }
        }
    }
}
