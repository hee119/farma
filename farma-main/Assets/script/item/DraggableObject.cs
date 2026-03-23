
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
public class DraggableObject : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private Transform canvas;
    public Transform previousParent { private set; get; }
    private RectTransform rect;
    private CanvasGroup canvasGroup;
    private ItemManager _itemManager;
    private ItemManager _targetSlot = null;
    private TextMeshProUGUI myAmount;
    private void Awake()
    {
        canvas = FindObjectOfType<Canvas>().transform;
        rect = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        _itemManager = GetComponent<ItemManager>();
        myAmount = GetComponent<TextMeshProUGUI>();
        previousParent = transform.parent;
        if(myAmount == null)
        {
            Debug.LogWarning("텍스트 매쉬 프로가 널입니다.");
        }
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
        transform.SetAsLastSibling();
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
            _itemManager.myMom.GetComponent<slotManage>().SetItemManager();
            
        }
        else if (_targetSlot != null && !_targetSlot.IsMaxAmount(_itemManager))
        {
            while (_targetSlot.ReturnAmount() < (int)_targetSlot.type && _itemManager.ReturnAmount() > 0)
            {
                var child = transform.GetChild(0);
                child.SetParent(_targetSlot.transform);
                child.transform.localPosition = Vector3.zero;
            }
            rect.anchoredPosition = Vector3.zero;
        }
        SetMyAmount(_itemManager);
        SetMyAmount(_targetSlot);
        canvasGroup.alpha = 1.0f;
        canvasGroup.blocksRaycasts = true;
        
    }

    public void SetMyAmount(ItemManager itemManager)
    {
        if (itemManager != null && itemManager.ReturnAmount() > 1)
        {
            myAmount.text = itemManager.ReturnAmount().ToString();
        }
    }
}