using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
public class ItemClickManager : MonoBehaviour
{
    MaterialInstancer _lastSelectedObject = null;
    public static ItemClickManager Instance = null;
    [SerializeField]
    private TextMeshProUGUI availableStockText;
    private LocalizedText localizedText;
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
            localizedText = GetComponent<LocalizedText>();
    }
    
    public void LastSelectedObjectUpdate(MaterialInstancer newSelectedObject)
    {
        if (_lastSelectedObject != null)
        {
            _lastSelectedObject.ItemUnClicked();
        }
        _lastSelectedObject = newSelectedObject;
        _lastSelectedObject.ItemClicked();
    }

    public void AvailableStockTextUpdate(int availableStockAmount)
    {
        availableStockText.text = $"{localizedText.text} {availableStockAmount}";
    }
}