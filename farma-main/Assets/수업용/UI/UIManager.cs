using UnityEngine;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }
    
    private UIDocument uiDocument;
    
    private ProgressBar monsterHealthBar;
    private Label monsterNameText;
    private VisualElement container;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(this);

        uiDocument = GetComponent<UIDocument>();
    }
    void OnEnable()
    {
        VisualElement root = uiDocument.rootVisualElement;
        
        container = root.Q<VisualElement>("Container");
        monsterHealthBar = root.Q<ProgressBar>("MonsterHealthBar");
        monsterNameText = root.Q<Label>("MonsterNameText");

        HideTargetHUD();
    }

    public void ShowTargetHUD(string name, int currentHp, int maxHp)
    {
        container.style.display = DisplayStyle.Flex;
        
        monsterNameText.text = name;
        monsterHealthBar.highValue = maxHp;
        monsterHealthBar.value = currentHp;
    }
    public void HideTargetHUD()
    {
        container.style.display = DisplayStyle.None;
    }
    
}
