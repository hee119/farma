using System.Collections.Generic;
using UnityEngine;

public class SellItemManager : MonoBehaviour
{
    public static SellItemManager Instance;
    Hatbar hatbar;

    public GameObject itemDetailMom;
    public List<PooledObject> itemList;
    public List<SellUpDown> sellUpDownsItemList;
    public List<NewMonoBehaviourScript1> newMonoBehaviourScript1List;
    public GameObject sellItems;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this);
        }
    
        hatbar = GameObject.FindWithTag("hatbar").GetComponent<Hatbar>();
    }

    // Update is called once per frame
    void OnEnable()
    {
        ItemSearch();
    }

    void OnDisable()
    {
        ItemReset();
    }

    void ItemSearch()
    {
        itemList.Clear();
        sellUpDownsItemList.Clear();
        newMonoBehaviourScript1List.Clear();

        for (int i = 0; i < hatbar.slotManages.Count; i++)
        {
            var slot = hatbar.slotManages[i];

            if (slot == null)
                continue;

            if (slot.itemManager == null)
                continue;

            if (slot.itemManager.type == GameManager.Type.NONE)
                continue;

            if (string.IsNullOrEmpty(slot.itemManager.id))
                continue;
            
            var itemObj = ObjectPooling.Instance.SetItemDetailPos(
                "ItemDetail",
                itemDetailMom
            );

            itemList.Add(itemObj);

            var a = itemObj.GetComponent<NewMonoBehaviourScript1>();
            if (a == null) continue;

            a.itemManager = slot.itemManager;
            a.Set();

            var b = itemObj.GetComponentInChildren<SellUpDown>();
            if (b != null)
            {
                b.itemManager = a.itemManager;
                sellUpDownsItemList.Add(b);
            }

            newMonoBehaviourScript1List.Add(a);

            Debug.Log(a.itemManager?.id);
        }
    }

    void ItemReset()
    {
        for (int i = 0; i < itemList.Count; i++)
        {
            itemList[i].DestroyObj();
        }
    }

    public void SellButtonClicked()
    {
        for (int i = sellUpDownsItemList.Count - 1; i >= 0; i--)
        {
            sellUpDownsItemList[i].Sell();
            sellUpDownsItemList[i].itemManager.amount = sellUpDownsItemList[i].availableStockAmount;
            sellUpDownsItemList[i].itemManager.UpdateAmount();
            if (sellUpDownsItemList[i].availableStockAmount <= 0)
            {
                itemList.RemoveAt(i);
                sellUpDownsItemList.RemoveAt(i);
                newMonoBehaviourScript1List.RemoveAt(i);
            }
        }
        Gold.Instance.UpdateGold();
    }

    public void QuitButtonClicked()
    {
        for (int i = 0; i < sellUpDownsItemList.Count; i++)
        {
            sellUpDownsItemList[i].UndoSell();
        }
    }
}
