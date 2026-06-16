using System;
using UnityEngine;
using TMPro;
public class BuyUpDown : MonoBehaviour
{
    public static BuyUpDown Instance;
    public TextMeshProUGUI purchaseQuantityText;
    public LocalizedText localizedText;
    public int purchaseQuantity;
    
    void Awake()
    {
        if(Instance == null)
        {
            Instance = this as BuyUpDown;

            DontDestroyOnLoad(gameObject);
        }   
        else if(Instance != this)
        {
            Destroy(gameObject);
        }
        PurchaseQuantityTextUpdate();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Up()
    {
        if (purchaseQuantity >= ItemClickManager.Instance.availableStockAmount ||
            ItemClickManager.Instance._lastSelectedItemClick == null ||
            ItemClickManager.Instance._lastSelectedItemClick.prefabInfo._price * (purchaseQuantity + 1) >
            Gold.Instance.goldAmount)
        {
            SFXManager.Instance.Play("PurchaseFail");
            return;
        }

        purchaseQuantity++;
        PurchaseQuantityTextUpdate();
    }

    // Update is called once per frame
    public void Down()
    {
        if (purchaseQuantity <= 0)
        {
            SFXManager.Instance.Play("PurchaseFail");
            return;
        }

        purchaseQuantity--;
        PurchaseQuantityTextUpdate();
    }

    public void PurchaseQuantityTextUpdate(string text = "NotNull")
    {
        if (text == null)
        {
            purchaseQuantityText.text = $"{localizedText.text} : ";
            return;
        }

        purchaseQuantityText.text = $"{localizedText.text} : {purchaseQuantity}";
    }
}
