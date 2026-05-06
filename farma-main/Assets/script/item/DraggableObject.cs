
using System;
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
    public TextMeshProUGUI myAmount;
    private DraggableObject targetDraggableObject;
    private PlayerHatbar playerHatbar;
    public GearSlot gearSlot;
    private void Awake()
    {
        canvas = GameObject.FindGameObjectWithTag("Inventory").transform;
        rect = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        _itemManager = GetComponent<ItemManager>();
        myAmount = GetComponentInChildren<TextMeshProUGUI>();
        playerHatbar = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerHatbar>();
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
        
        foreach (Transform child in transform.parent)
        {
            ItemManager im = child.GetComponent<ItemManager>();

            if (im != null && im != _itemManager)
            {
                _targetItemManager = im;
                break;
            }
        }
        
        gearSlot = transform.parent.GetComponent<GearSlot>();    
        
        if (gearSlot != null && _targetItemManager != null)
        {
            gearSlot.draggable = this;
            targetDraggableObject = _targetItemManager?.GetComponent<DraggableObject>();
            gearSlot.IsGear(_itemManager, _targetItemManager);
        }
        else
        {
            HandleSlotInteraction();
        }    
        
        SetMyAmount(_itemManager, this);
        SetMyAmount(_targetItemManager ,targetDraggableObject);
        canvasGroup.alpha = 1.0f;
        canvasGroup.blocksRaycasts = true;
        playerHatbar.CurrentItemFind(playerHatbar.hatValue);
    }
    
    private void HandleSlotInteraction()
    {
        if (_targetItemManager == null)
            return;

        targetDraggableObject = _targetItemManager.GetComponent<DraggableObject>();

        // 슬롯 위치 교체
        if (_targetItemManager.IsMaxAmount(_itemManager) || _targetItemManager.type == GameManager.Type.NONE)
        {
            SwapSlot();
        }

        // 아이템 수량 합치기
        else if (!_targetItemManager.IsMaxAmount(_itemManager))
        {
            AddSlot();
        }

        // 최대치라 원래 자리로 복귀
        else if( _targetItemManager.IsMaxAmount(_itemManager))
        {
            ReturnSlot();
        }
    }

    public void SwapSlot()
    {
        (_targetItemManager.myMom, _itemManager.myMom) =
            (_itemManager.myMom, _targetItemManager.myMom);

        transform.SetParent(_itemManager.myMom);
        _targetItemManager.transform.SetParent(_targetItemManager.myMom);

        rect.anchoredPosition = Vector3.zero;
        targetDraggableObject.rect.anchoredPosition = Vector3.zero;

        _itemManager.myMom.GetComponent<SlotManage>().SetItemManager();
        _targetItemManager.myMom.GetComponent<SlotManage>().SetItemManager();

        
        GearSlot oldGearSlot = previousParent.GetComponent<GearSlot>();
        GearSlot newGearSlot = _itemManager.myMom.GetComponent<GearSlot>();

        if (newGearSlot != null)
        {
            gearSlot.GearSet(_itemManager);
        }
        else if (oldGearSlot != null)
        {
            oldGearSlot.UnGear();
        }
        Debug.Log("slot is change");
    }

    public void AddSlot()
    {
        int canReceive =
            GameManager.Instance.itemMaxAmout[_targetItemManager.type]
            - _targetItemManager.amount;

        int moveAmount = Mathf.Min(_itemManager.amount, canReceive);

        _targetItemManager.amount += moveAmount;
        _itemManager.amount -= moveAmount;

        _itemManager.UpdateAmount();

        // 드롭당한 슬롯이 부모를 강제로 자기 자신으로 바꾸는 경우 대비
        _itemManager.transform.SetParent(previousParent);
        rect.anchoredPosition = Vector3.zero;

        Debug.Log("slot is Added");
    }

    public void ReturnSlot()
    {
        _itemManager.transform.SetParent(_itemManager.myMom);
        rect.anchoredPosition = Vector3.zero;

        Debug.Log("slot is max");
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
    }
    
    
}