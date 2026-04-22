using System;
using UnityEngine;
using TMPro;
public class UpDown : MonoBehaviour
{
    public TextMeshProUGUI purchaseQuantityText;
    public LocalizedText localizedText;
    int purchaseQuantity;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Up()
    {
        purchaseQuantity++;
        purchaseQuantityText.text = $"{localizedText.text} : {purchaseQuantity}";
    }

    // Update is called once per frame
    public void Down()
    {
        if (purchaseQuantity <= 0)
            return;
        purchaseQuantity--;
        purchaseQuantityText.text = $"{localizedText.text} : {purchaseQuantity}";
    }
}
