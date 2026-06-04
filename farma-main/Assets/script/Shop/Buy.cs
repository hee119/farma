using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Buy : MonoBehaviour
{
    public List<Item> items = new List<Item>();
    private void OnEnable()
    {
        SetItemRotation(true);
        PauseGame(true);
    }

    private void OnDisable()
    {
        SetItemRotation(false);
        ResetShopUI();
        PauseGame(false);
    }

    public void SetItemRotation(bool isRotate)
    {
        foreach (Item item in items)
        {
            item.ItemRotation(isRotate);
        }
    }

    private void PauseGame(bool isPause)
    {
        Time.timeScale = isPause ? 0 : 1;
    }

    private void ResetShopUI()
    {
        ItemClickManager.Instance.ResetShopUi();
    }

    public void ItemUiUpdate()
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].GetComponent<ItemClick>().availableStockAmount <= 0)
            {
                if(GameManager.Instance.currentLanguage == "ko")
                    items[i].GetComponent<Image>().sprite = ItemClickManager.Instance.soldOutKo;
                else
                    items[i].GetComponent<Image>().sprite = ItemClickManager.Instance.soldOutKo;
        
                ItemClickManager.Instance.ResetShopUi();
            }
        }
    }
}
