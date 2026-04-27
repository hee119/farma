using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Serialization;

public class NewMonoBehaviourScript1 : MonoBehaviour
{
    public Image itemImage;
    public int 재고 = 0;
    public int 판매할갯수 = 0;
    public ItemManager itemManager;
    public SellUpDown sellUpDown;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Set()
    {
        
        itemImage.sprite = itemManager.image.sprite;
        재고 = itemManager.amount;
        sellUpDown.StartCoroutine(sellUpDown.AmountSetting());
    }
}
