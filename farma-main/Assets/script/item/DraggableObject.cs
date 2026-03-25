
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
    private ItemManager _targetItemManager = null;
    private TextMeshProUGUI myAmount;
    private DraggableObject targetDraggableObject;
    private void Awake()
    {
        canvas = FindObjectOfType<Canvas>().transform;
        rect = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        _itemManager = GetComponent<ItemManager>();
        myAmount = GetComponentInChildren<TextMeshProUGUI>();
        previousParent = transform.parent;
        if(myAmount == null)
        {
            Debug.LogWarning("텍스트 매쉬 프로가 널입니다.");
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        _targetItemManager = null;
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
                _targetItemManager = sibling.GetComponent<ItemManager>();
                break;
            }
        }

        if (_targetItemManager != null && _targetItemManager.IsMaxAmount(_targetItemManager))
        {
            (_targetItemManager.myMom, _itemManager.myMom) = (_itemManager.myMom, _targetItemManager.myMom);
            targetDraggableObject = _targetItemManager.GetComponent<DraggableObject>();
            transform.SetParent(_itemManager.myMom);
            _targetItemManager.transform.SetParent(_targetItemManager.myMom);
            (rect.anchoredPosition, targetDraggableObject.rect.anchoredPosition) = (Vector3.zero, Vector3.zero);
            _itemManager.myMom.GetComponent<slotManage>().SetItemManager();
            
        }
        else if (_targetItemManager != null && !_targetItemManager.IsMaxAmount(_targetItemManager))
        {
            targetDraggableObject = _targetItemManager.GetComponent<DraggableObject>();
            int a = 0;// 혹시 아이템이 아니라면 a++해서 다음 아이로 넘어가
            while (_targetItemManager.ReturnAmount() < (int)_targetItemManager.type && _itemManager.ReturnAmount() > 0 && transform.childCount > 1)
            {
                var child = transform.GetChild(a);
                if (child != null && !child.CompareTag("ItemUi"))
                {
                    a++;
                    continue;
                }
                child.SetParent(_targetItemManager.transform);
                child.transform.localPosition = Vector3.zero;
            }
            _itemManager.transform.SetParent(_itemManager.myMom);
            rect.anchoredPosition = Vector3.zero;
        }
        
        SetMyAmount(_itemManager, this);
        SetMyAmount(_targetItemManager ,targetDraggableObject);
        canvasGroup.alpha = 1.0f;
        canvasGroup.blocksRaycasts = true;
        
    }

    public void SetMyAmount(ItemManager itemManager, DraggableObject draggableObject)
    {
        if (itemManager != null && draggableObject != null && itemManager.ReturnAmount() > 1 )
        {
            draggableObject.myAmount.text = itemManager.ReturnAmount().ToString();
        }
        else if(itemManager != null && draggableObject != null && itemManager.ReturnAmount() <= 1)
        {
            draggableObject.myAmount.text = "";
        }

        if (itemManager == null || draggableObject == null)
        {
            return;
        }
    }
}