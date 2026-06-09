using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Serialization;

public class NewMonoBehaviourScript1 : MonoBehaviour
{
    public Image itemImage;
    public int stock = 0;
    public int sellAmount = 0;
    public ItemManager itemManager;
    public SellUpDown sellUpDown;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Set()
    {
        
        itemImage.sprite = itemManager.image.sprite;
        stock = itemManager.amount;
        sellUpDown.StartCoroutine(sellUpDown.AmountSetting());
    }
}
