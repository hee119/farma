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

    private int selectedItemPrice;

    public int availableStockAmount { get; private set; }
    Hatbar hatbar;
    
    [SerializeField]
    private UpDown upDown;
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
            _selectedObjectAmount = upDown.purchaseQuantity;    
    }
    
    public void LastSelectedObjectUpdate(MaterialInstancer newSelectedObject, ItemClick lastSelectedItemClick)
    {
        _lastSelectedItemClick = lastSelectedItemClick;
        if (_lastSelectedMaterialInstancer != null || _lastSelectedMaterialInstancer == newSelectedObject)
        {
            UpDown.Instance.purchaseQuantity = 0;
            UpDown.Instance.PurchaseQuantityTextUpdate();
            _lastSelectedMaterialInstancer.ItemUnClicked();
        }
        _lastSelectedMaterialInstancer = newSelectedObject;
        _lastSelectedMaterialInstancer.ItemClicked();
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

    public void BuyButtonClicked()
    {
        _selectedObjectAmount = upDown.purchaseQuantity;
        availableStockAmount -= _selectedObjectAmount;
        selectedItemPrice = _lastSelectedItemClick.prefapInfo._price * _selectedObjectAmount;
        
        if (selectedItemPrice > Gold.Instance.goldAmount)
            return;
        
        Gold.Instance.DeductGold(selectedItemPrice);
        
        for (int i = 0; i < _selectedObjectAmount; i++)
        {
            hatbar.CheckEmpty(ObjectPooling.Instance.a(_lastSelectedItemClick.prefapInfo._id));
        }
        _selectedObjectAmount = 0;
        upDown.purchaseQuantity = _selectedObjectAmount;
        upDown.PurchaseQuantityTextUpdate();
        
        if (_lastSelectedItemClick != null)
        {
            _lastSelectedItemClick.AvailableStockAmountUpdate(availableStockAmount);
            AvailableStockTextUpdate(availableStockAmount);
        }
    }
}