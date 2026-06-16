using UnityEngine;
using UnityEngine.UIElements;

public class UIToolkitLocalization : MonoBehaviour
{
    UIDocument doc;

    void Awake()
    {
        doc = GetComponent<UIDocument>();

        LocalizationManager.Instance.OnLanguageChanged += UpdateTexts;

        UpdateTexts();
    }
    
    void OnEnable()
    {
        UpdateTexts();
    }


    void UpdateTexts()
    {
        var root = doc.rootVisualElement;

        foreach (var label in root.Query<Label>().ToList())
        {
            if (!string.IsNullOrEmpty(label.viewDataKey))
            {
                label.text = LocalizationManager.Instance.GetTranslation(label.viewDataKey);
            }
        }

        foreach (var button in root.Query<Button>().ToList())
        {
            if (!string.IsNullOrEmpty(button.viewDataKey))
            {
                button.text = LocalizationManager.Instance.GetTranslation(button.viewDataKey);
            }
        }
    }

    void OnDestroy()
    {
        if (LocalizationManager.Instance != null)
            LocalizationManager.Instance.OnLanguageChanged -= UpdateTexts;
    }
}