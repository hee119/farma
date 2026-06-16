using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class ItemClickManager : MonoBehaviour
{
    MaterialInstancer _lastSelectedMaterialInstancer = null;
    public ItemClick _lastSelectedItemClick = null;
    public static ItemClickManager Instance = null;
    [SerializeField]
    private TextMeshProUGUI availableStockText;
    [SerializeField]
    private LocalizedText availableStocklocalizedText;
    [SerializeField]
    private LocalizedText perPiecelocalizedText;
   [SerializeField]
    private Image selectedItemImage;
    [SerializeField]
    private TextMeshProUGUI selectedItemPriceText;
    
    private int selectedItemPrice;

    public int availableStockAmount { get; private set; }
    
    [FormerlySerializedAs("upDown")] [SerializeField]
    private BuyUpDown buyUpDown;
    private int _selectedObjectAmount;
    
    public Sprite soldOutKo;
    public Sprite soldOutEn;
    
    public Sprite defaultSprite;
    void Awake()
    {
            if(Instance == null)
            {
                Instance = this as ItemClickManager;
            }   
            else if(Instance != this)
            {
                Destroy(gameObject);
            }
            _selectedObjectAmount = buyUpDown.purchaseQuantity;    
    }
    
    public void LastSelectedObjectUpdate(MaterialInstancer newSelectedObject, ItemClick lastSelectedItemClick)
    {
        if (_lastSelectedMaterialInstancer != null)
        {
            _lastSelectedMaterialInstancer.ItemUnClicked();
        }
        
        BuyUpDown.Instance.purchaseQuantity = 0;
        BuyUpDown.Instance.PurchaseQuantityTextUpdate();
        
        AvailableStockTextUpdate(lastSelectedItemClick.availableStockAmount);

        if (availableStockAmount <= 0)
            ResetShopUi();
        
        _lastSelectedItemClick = lastSelectedItemClick;

        _lastSelectedMaterialInstancer = newSelectedObject;
        
        _lastSelectedMaterialInstancer.ItemClicked();
    }

    public void AvailableStockTextUpdate(int? _availableStockAmount)
    {
        Debug.Log(availableStocklocalizedText);
        Debug.Log(availableStockText);
        
        if (_availableStockAmount == null)
        {
            availableStockAmount = 0;
            availableStockText.text = $"{availableStocklocalizedText.text} :" + " ";
            return;
        }
        
        availableStockAmount = _availableStockAmount.Value;
        availableStockText.text = $"{availableStocklocalizedText.text} : {availableStockAmount}";
    }

    public void SelectedObjectImageUpdate(Sprite sprite)
    {
        if(selectedItemImage == null)
            Debug.LogError("selectedItemImage is null");
        selectedItemImage.sprite = sprite;
    }

    public void SelectedObjectPrice(int? price)
    {
        if (price == null)
        {
            selectedItemPriceText.text = $"{perPiecelocalizedText.text} : ";
            return;
        }

        selectedItemPriceText.text = $"{perPiecelocalizedText.text} : " + price;
    }
    public void BuyButtonClicked()
{
    bool purchaseFail = false;

    if (_lastSelectedItemClick == null)
    {
        Debug.LogWarning("[Buy Fail] _lastSelectedItemClick is NULL");
        purchaseFail = true;
    }

    _selectedObjectAmount = buyUpDown.purchaseQuantity;

    selectedItemPrice = _lastSelectedItemClick.prefabInfo._price * _selectedObjectAmount;
    
    if (_selectedObjectAmount <= 0)
    {
        Debug.LogWarning($"[Buy Fail] Invalid purchase amount: {_selectedObjectAmount}");
        purchaseFail = true;
    }

    if (selectedItemPrice > Gold.Instance.goldAmount)
    {
        Debug.LogWarning($"[Buy Fail] Not enough gold. Need: {selectedItemPrice}, Have: {Gold.Instance.goldAmount}");
        purchaseFail = true;
    }

    // ✅ 재고 부족 체크
    if (_selectedObjectAmount > availableStockAmount)
    {
        Debug.LogWarning($"[Buy Fail] Not enough stock. Try: {_selectedObjectAmount}, Stock: {availableStockAmount}");
        purchaseFail = true;
    }

    if (purchaseFail)
    {
        Debug.LogError("[Buy Result] PURCHASE FAILED");
        SFXManager.Instance.Play("PurchaseFail");
        return;
    }

    Gold.Instance.goldAmount -= selectedItemPrice;
    Gold.Instance.UpdateGold();

    Debug.Log($"[Buy Success] Bought {_selectedObjectAmount}, Cost: {selectedItemPrice}");

    SFXManager.Instance.Play("PurchaseSucsses");

    for (int i = 0; i < _selectedObjectAmount; i++)
    {
        ObjectPooling.Instance.SpawnAtPlayer(_lastSelectedItemClick.prefabInfo._id);
    }

    // 재고 차감
    availableStockAmount -= _selectedObjectAmount;

    _selectedObjectAmount = 0;
    buyUpDown.purchaseQuantity = 0;
    buyUpDown.PurchaseQuantityTextUpdate();

    if (_lastSelectedItemClick != null)
    {
        _lastSelectedItemClick.AvailableStockAmountUpdate(availableStockAmount);
        AvailableStockTextUpdate(availableStockAmount);
    }

    if (availableStockAmount <= 0)
    {
        Debug.Log("[Buy Info] Item SOLD OUT");

        if (GameManager.Instance.currentLanguage == "ko")
            _lastSelectedItemClick.gameObject.GetComponent<Image>().sprite = soldOutKo;
        else
            _lastSelectedItemClick.gameObject.GetComponent<Image>().sprite = soldOutEn;

        ResetShopUi();
    }
}

    public void ResetShopUi()
    {
        buyUpDown.purchaseQuantity = 0;
        buyUpDown.PurchaseQuantityTextUpdate(null);
        AvailableStockTextUpdate(null);
        _lastSelectedMaterialInstancer?.ItemUnClicked();
        SelectedObjectImageUpdate(defaultSprite);
        SelectedObjectPrice(null);
        _lastSelectedItemClick = null;
        _lastSelectedMaterialInstancer = null;
    }
}