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
            DontDestroyOnLoad(this);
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
            if (hatbar.slotManages[i].itemManager.type != GameManager.Type.NONE)
            {
                itemList.Add(ObjectPooling.Instance.SetItemDetailPos("ItemDetail", itemDetailMom));
                NewMonoBehaviourScript1 a = itemList[i].gameObject.GetComponent<NewMonoBehaviourScript1>();
                SellUpDown b = itemList[i].gameObject.GetComponentInChildren<SellUpDown>();
                sellUpDownsItemList.Add(b);
                a.itemManager = hatbar.slotManages[i].itemManager;
                newMonoBehaviourScript1List.Add(a);
                a.Set();
            }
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
        for (int i = 0; i < sellUpDownsItemList.Count; i++)
        {
            sellUpDownsItemList[i].Sell();
            sellUpDownsItemList[i].itemManager.amount = sellUpDownsItemList[i].availableStockAmount;
            sellUpDownsItemList[i].itemManager.UpdateAmount();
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
