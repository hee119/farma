using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemClick : MonoBehaviour, IPointerClickHandler
{
    MaterialInstancer materialInstancer = null;
    public AvailableStock availableStock;
    public int availableStockAmount { get; set; }
    public Image image = null;
    Sprite defaultSprite = null;
    public PrefabInfo prefabInfo {get; private set;}
    void Start()
    {
        materialInstancer = GetComponent<MaterialInstancer>();
        availableStock = GetComponent<AvailableStock>();
        image = GetComponent<Image>();
        defaultSprite = image.sprite;
        prefabInfo = GetComponent<PrefabInfo>();
        availableStockAmount = availableStock.randomAmount;
        materialInstancer.ItemUnClicked();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (availableStockAmount <= 0)
            return;
        Debug.Log(gameObject.name + " 클릭됨 " + availableStockAmount);
        ItemClickManager.Instance.LastSelectedObjectUpdate(materialInstancer, this);
        ItemClickManager.Instance.AvailableStockTextUpdate(availableStockAmount);
        ItemClickManager.Instance.SelectedObjectImageUpdate(image.sprite);
        ItemClickManager.Instance.SelectedObjectPrice(prefabInfo._price);
    }

    public void AvailableStockAmountUpdate(int amount)
    {
        availableStockAmount = amount;
    }
}