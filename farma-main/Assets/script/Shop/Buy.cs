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
    }
    
    private void OnDisable()
    {
        foreach (Item item in items)
        {
            item.ItemRotation(false);
        }
    }
}
