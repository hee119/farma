using System.Collections.Generic;
using UnityEngine;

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
}
