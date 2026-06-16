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
    private bool first = false;
    PlayerHatbar playerHatbar;
    public void Awake()
    {
        for (int i = 0; i < SlotList.Count; i++)
        {
            slotManages.Add(SlotList[i].GetComponent<SlotManage>());
        }
        playerHatbar = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerHatbar>();
    }


    public void CheckEmpty(GameObject targetItem, bool canSFX = true)
    {
        PrefabInfo targetItemInfo = targetItem.GetComponent<PrefabInfo>();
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
                    if(canSFX) SFXManager.Instance.Play("GetItem");
                    drag.SetMyAmount(itemManager, drag);
                    return;
                }
                else
                {
                    itemImage = itemManagerPrefab.GetComponent<Image>();
                    drag = itemManagerPrefab.GetComponent<DraggableObject>();
                    itemImage.sprite = targetItem.GetComponent<SpriteRenderer>().sprite;
                    itemImage.enabled = true;
                    Debug.Log(drag);
                    Debug.Log(itemManager);
                    drag.SetMyAmount(itemManager, drag);   
                    Item item = targetItem.GetComponent<Item>();
                    itemManager.item = item;
                    itemManager.itemObject = item.item;

                    itemManager.amount = 1;
                    itemManager.SetType(targetItemInfo._id, targetItemInfo._type, targetItemInfo._tileId, targetItemInfo._cropId);
                    if(canSFX) SFXManager.Instance.Play("GetItem");
                    item.ItemInit();

                    ResetItemScale(itemManager.itemObject);

                    PlayerHatbar.Instance.CurrentItemFind(PlayerHatbar.Instance.hatValue);
                    targetItem.transform.localPosition = Vector3.zero;
                    if (!first)
                    {
                        playerHatbar.CurrentItemFind(playerHatbar.hatValue);
                    }
                    return;
                }
            }
        }
        
    }
    
    void ResetItemScale(GameObject itemObj)
    {
        if (itemObj == null)
            return;

        Transform itemTransform = itemObj.transform;

        itemTransform.localScale = new Vector3(
            Mathf.Abs(itemTransform.localScale.x),
            Mathf.Abs(itemTransform.localScale.y),
            Mathf.Abs(itemTransform.localScale.z)
        );
    }
}
