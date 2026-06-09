using System;
using System.Collections;
using UnityEngine;
using TMPro;
public class SellUpDown : MonoBehaviour
{
    public TextMeshProUGUI purchaseQuantityText;
    public TextMeshProUGUI availableStockText;
    public LocalizedText purchaseQuantityTextlocalizedText;
    public LocalizedText availableStockLocalizedText;
    public LocalizedText priceLocalizedText;
    public NewMonoBehaviourScript1 a;
    public ItemManager itemManager;
    public TextMeshProUGUI priceText;
    private bb bb;
    public int purchaseQuantity;
    public int availableStockAmount;
    public int lastSelectedAvailableStockAmount;
    
    
    public IEnumerator AmountSetting()
    {
        availableStockAmount = a.stock;
        yield return purchaseQuantityTextlocalizedText.text != null && availableStockLocalizedText.text != null;
        priceText.text = $"{priceLocalizedText.text} : " + GameManager.Instance.AllStats[itemManager.id].price;
        AvailableStockTextUpdate();
        PurchaseQuantityTextUpdate();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Up()
    {
        if (purchaseQuantity >= availableStockAmount)
            return;
        purchaseQuantity++;
        PurchaseQuantityTextUpdate();
    }

    // Update is called once per frame
    public void Down()
    {
        if (purchaseQuantity <= 0)
            return;
        purchaseQuantity--;
        PurchaseQuantityTextUpdate();
    }

    public void PurchaseQuantityTextUpdate()
    {
        purchaseQuantityText.text = $"{purchaseQuantityTextlocalizedText.text} : {purchaseQuantity}";
    }
    
    public void AvailableStockTextUpdate()
    {
        availableStockText.text = $"{availableStockLocalizedText.text} : {availableStockAmount}";
    }

    public void Add()
    {
        availableStockAmount -= purchaseQuantity;
        lastSelectedAvailableStockAmount += purchaseQuantity;
        purchaseQuantity = 0;
        AvailableStockTextUpdate();
        PurchaseQuantityTextUpdate();

        if (lastSelectedAvailableStockAmount > 0)
        {
            if (bb == null || bb.gameObject.activeSelf == false)
            {
                bb = ObjectPooling.Instance.SetItemDetailPos("sellItem", SellItemManager.Instance.sellItems).GetComponent<bb>();
                bb.image.sprite = a.itemImage.sprite;
            }

            bb.text.text = a.sellUpDown.lastSelectedAvailableStockAmount.ToString();
        }
    }

    public void Sell()
    {
        Gold.Instance.goldAmount += lastSelectedAvailableStockAmount * GameManager.Instance.AllStats[itemManager.id].price;
        lastSelectedAvailableStockAmount = 0;
        if(bb != null)
            bb.gameObject.SetActive(false);
        
        if (availableStockAmount <= 0)
        {
           a.gameObject.SetActive(false);
        }
    }

    public void UndoSell()
    {
        availableStockAmount += lastSelectedAvailableStockAmount;
        lastSelectedAvailableStockAmount = 0;
        if (bb != null)
            bb.gameObject.SetActive(false);
    }
}
