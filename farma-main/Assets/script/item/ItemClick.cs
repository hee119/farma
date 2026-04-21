using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class ItemClick : MonoBehaviour, IPointerClickHandler
{
    MaterialInstancer materialInstancer = null;

    void Awake()
    {
        materialInstancer = GetComponent<MaterialInstancer>();
        materialInstancer.ItemUnClicked();
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log(gameObject.name + " 클릭됨");
        ItemClickManager.Instance.LastSelectedObjectUpdate(materialInstancer);
    }
}