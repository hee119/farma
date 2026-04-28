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
    ItemClick _lastSelectedItemClick = null;
    public static ItemClickManager Instance = null;
    [SerializeField]
    private TextMeshProUGUI availableStockText;
    [SerializeField]
    private LocalizedText localizedText;
   [SerializeField]
    private Image selectedItemImage;
    [SerializeField]
    private TextMeshProUGUI selectedItemPriceText;
    
    private int selectedItemPrice;

    public int availableStockAmount { get; private set; }
    Hatbar hatbar;
    
    [FormerlySerializedAs("upDown")] [SerializeField]
    private BuyUpDown buyUpDown;
    private int _selectedObjectAmount;
    void Awake()
    {
            if(Instance == null)
            {
                Instance = this as ItemClickManager;

                DontDestroyOnLoad(gameObject);
            }   
            else if(Instance != this)
            {
                Destroy(gameObject);
            }
            hatbar = GameObject.FindWithTag("hatbar").GetComponent<Hatbar>();
            _selectedObjectAmount = buyUpDown.purchaseQuantity;    
    }
    
    public void LastSelectedObjectUpdate(MaterialInstancer newSelectedObject, ItemClick lastSelectedItemClick)
    {
        _lastSelectedItemClick = lastSelectedItemClick;
        if (_lastSelectedMaterialInstancer != null || _lastSelectedMaterialInstancer == newSelectedObject)
        {
            BuyUpDown.Instance.purchaseQuantity = 0;
            BuyUpDown.Instance.PurchaseQuantityTextUpdate();
            _lastSelectedMaterialInstancer.ItemUnClicked();
        }
        else
        {
            _lastSelectedMaterialInstancer = newSelectedObject;
            _lastSelectedMaterialInstancer.ItemClicked();
        }
    }

    public void AvailableStockTextUpdate(int _availableStockAmount)
    {
        Debug.Log(localizedText);
        Debug.Log(availableStockText);
        availableStockAmount = _availableStockAmount;
        availableStockText.text = $"{localizedText.text} : {availableStockAmount}";
    }

    public void SelectedObjectImageUpdate(Image image)
    {
        if(selectedItemImage == null)
            Debug.LogError("selectedItemImage is null");
        selectedItemImage.sprite = image.sprite;
    }

    public void SelectedObjectPrice(int price)
    {
        selectedItemPriceText.text = "개당 : " + price;
    }
    public void BuyButtonClicked()
    {
        _selectedObjectAmount = buyUpDown.purchaseQuantity;
        availableStockAmount -= _selectedObjectAmount;
        selectedItemPrice = _lastSelectedItemClick.prefapInfo._price * _selectedObjectAmount;
        
        if (selectedItemPrice > Gold.Instance.goldAmount)
            return;
        
        Gold.Instance.goldAmount -= selectedItemPrice;
        Gold.Instance.UpdateGold();
        
        for (int i = 0; i < _selectedObjectAmount; i++)
        {
            ObjectPooling.Instance.b(_lastSelectedItemClick.prefapInfo._id);
        }
        _selectedObjectAmount = 0;
        buyUpDown.purchaseQuantity = _selectedObjectAmount;
        buyUpDown.PurchaseQuantityTextUpdate();
        
        if (_lastSelectedItemClick != null)
        {
            _lastSelectedItemClick.AvailableStockAmountUpdate(availableStockAmount);
            AvailableStockTextUpdate(availableStockAmount);
        }
    }
}