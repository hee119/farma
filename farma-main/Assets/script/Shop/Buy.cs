using System.Collections.Generic;
using UnityEngine;

public class Buy : MonoBehaviour
{
    public List<Item> items = new List<Item>();
    private void OnEnable()
    {
        foreach (Item item in items)
        {
            item.ItemRotation(true);
        }
        Time.timeScale = 0;
    }
    
    private void OnDisable()
    {
        foreach (Item item in items)
        {
            item.ItemRotation(false);
        }

        ItemClickManager.Instance.ResetShopUi();
        Time.timeScale = 1;
    }
}
