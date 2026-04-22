using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
public class ItemClick : MonoBehaviour, IPointerClickHandler
{
    MaterialInstancer materialInstancer = null;
    AvailableStock availableStock = null;
    int availableStockAmount = 0;
    void Start()
    {
        materialInstancer = GetComponent<MaterialInstancer>();
        availableStock = GetComponent<AvailableStock>();
        availableStockAmount = availableStock.randomAmount;
        materialInstancer.ItemUnClicked();
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log(gameObject.name + " 클릭됨");
        
        ItemClickManager.Instance.LastSelectedObjectUpdate(materialInstancer);
        ItemClickManager.Instance.AvailableStockTextUpdate(availableStockAmount);
        
    }
}