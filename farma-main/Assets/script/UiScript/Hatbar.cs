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
    private ItemManager itemManager;
    private TextMeshProUGUI textMeshProUGUI;
    public void Awake()
    {
        Debug.LogError("sldjfrnf");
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
                itemManager = itemManagerPerfap.AddComponent<ItemManager>();
                itemManagerPerfap.AddComponent<DraggableObject>();
                textMeshProUGUI = itemManagerPerfap.AddComponent<TextMeshProUGUI>();
                
                SlotManages[i].isEmpty = false;
                item.transform.localPosition = Vector3.zero;
                itemManagerPerfap.transform.position = SlotList[i].transform.position;
                break;
            }
        }
    }

    public void Update()
    {
        if(itemManager != null && itemManager.returnAmount() > 1 && textMeshProUGUI != null)
        {
            textMeshProUGUI.text = itemManager.returnAmount().ToString();
        }
    }
}
