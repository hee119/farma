
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableObject : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private Transform canvas;
    public Transform previousParent { private set; get; }
    private RectTransform rect;
    private CanvasGroup canvasGroup;
    private ItemManager _itemManager;
    private ItemManager _targetSlot = null;
    private void Awake()
    {
        canvas = FindObjectOfType<Canvas>().transform;
        rect = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        _itemManager = GetComponent<ItemManager>();
        previousParent = transform.parent;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        _targetSlot = null;
        previousParent = transform.parent;

        transform.SetParent(canvas);
        transform.SetAsLastSibling();

        canvasGroup.alpha = 0.6f;
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rect.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (transform.parent == canvas)
        {
            transform.SetParent(previousParent);
            rect.position = previousParent.GetComponent<RectTransform>().position;
        }

        foreach (Transform sibling in transform.parent)
        {
            if (sibling == transform) continue; // 자기 자신 제외
            if (sibling.name == transform.name) // 이름이 같은 형제
            {
                _targetSlot = sibling.GetComponent<ItemManager>();
                break;
            }
        }
        
        if (_targetSlot != null && _targetSlot.IsMaxAmount(_itemManager))
        {
            (_targetSlot.myMom, _itemManager.myMom) = (_itemManager.myMom, _targetSlot.myMom);
            var targetDraggableObject = _targetSlot.GetComponent<DraggableObject>();
            transform.SetParent(_itemManager.myMom);
            _targetSlot.transform.SetParent(_targetSlot.myMom);
            (rect.anchoredPosition, targetDraggableObject.rect.anchoredPosition) = (Vector3.zero, Vector3.zero);
        }
        else if(_targetSlot != null && !_targetSlot.IsMaxAmount(_itemManager))
        {
            while (transform.childCount > 0)
            {
                var child = transform.GetChild(0);
                child.SetParent(_targetSlot.transform);
                child.transform.localPosition = Vector3.zero;
            }
            transform.SetParent(_itemManager.myMom.transform);
            rect.anchoredPosition = Vector3.zero;
        }     
        canvasGroup.alpha = 1.0f;
        canvasGroup.blocksRaycasts = true;
    }
}