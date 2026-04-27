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
        if (purchaseQuantity >= ItemClickManager.Instance.availableStockAmount)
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
        purchaseQuantityText.text = $"{localizedText.text} : {purchaseQuantity}";
    }
}
