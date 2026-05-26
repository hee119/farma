using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemClick : MonoBehaviour, IPointerClickHandler
{
    MaterialInstancer materialInstancer = null;
    public AvailableStock availableStock;
    public int availableStockAmount { get; set; }
    Image image = null;
    public PrefapInfo prefapInfo {get; private set;}
    void Start()
    {
        materialInstancer = GetComponent<MaterialInstancer>();
        availableStock = GetComponent<AvailableStock>();
        image = GetComponent<Image>();
        prefapInfo = GetComponent<PrefapInfo>();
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
        ItemClickManager.Instance.SelectedObjectPrice(prefapInfo._price);
    }

    public void AvailableStockAmountUpdate(int amount)
    {
        availableStockAmount = amount;
    }
}