using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using System.Collections;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    private UIDocument uiDocument;

    private VisualElement container;
    private ProgressBar monsterHealthBar;
    private Label monsterNameText;

    private VisualElement playerHUD;
    private VisualElement hpBarFill;
    private VisualElement hpBarGhost;
    private Label playerHPLabel;

    private VisualElement gameOverPanel;
    private Button restartButton;

    private int cachedMaxHp;
    private float ghostRatio;
    private Coroutine ghostCoroutine;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        uiDocument = GetComponent<UIDocument>();
    }

    void OnEnable()
    {
        VisualElement root = uiDocument.rootVisualElement;

        container = root.Q<VisualElement>("Container");
        monsterHealthBar = root.Q<ProgressBar>("MonsterHealthBar");
        monsterNameText = root.Q<Label>("MonsterNameText");

        playerHUD = root.Q<VisualElement>("PlayerHUD");
        hpBarFill = root.Q<VisualElement>("HPBarFill");
        hpBarGhost = root.Q<VisualElement>("HPBarGhost");
        playerHPLabel = root.Q<Label>("PlayerHPLabel");

        gameOverPanel = root.Q<VisualElement>("GameOverPanel");
        restartButton = root.Q<Button>("RestartButton");

        if (restartButton != null)
            restartButton.clicked += () =>
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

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

    public void InitPlayerHP(int maxHp)
    {
        if (hpBarFill == null) return;

        cachedMaxHp = maxHp;
        ghostRatio = 1f;

        hpBarFill.style.width = Length.Percent(100f);
        hpBarGhost.style.width = Length.Percent(100f);
        playerHPLabel.text = "HP " + maxHp + " / " + maxHp;

        SetBarColor(1f);
    }

    public void UpdatePlayerHP(int current, int max)
    {
        if (hpBarFill == null) return;

        float ratio = (float)current / max;

        hpBarFill.style.width = Length.Percent(ratio * 100f);
        playerHPLabel.text = "HP " + current + " / " + max;

        SetBarColor(ratio);

        if (ghostCoroutine != null) StopCoroutine(ghostCoroutine);
        ghostCoroutine = StartCoroutine(AnimateGhostBar(ratio));
    }

    private void SetBarColor(float ratio)
    {
        if (hpBarFill == null) return;

        Color green = new Color(0.2f, 0.85f, 0.2f);
        Color orange = new Color(1.0f, 0.55f, 0.0f);
        Color red = new Color(0.85f, 0.1f, 0.1f);

        Color targetColor;
        if (ratio > 0.5f)
            targetColor = Color.Lerp(orange, green, (ratio - 0.5f) * 2f);
        else
            targetColor = Color.Lerp(red, orange, ratio * 2f);

        hpBarFill.style.backgroundColor = targetColor;
    }

    private IEnumerator AnimateGhostBar(float targetRatio)
    {
        yield return new WaitForSeconds(0.4f);

        float startRatio = ghostRatio;
        float duration = 0.8f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            ghostRatio = Mathf.Lerp(startRatio, targetRatio, elapsed / duration);
            hpBarGhost.style.width = Length.Percent(ghostRatio * 100f);
            yield return null;
        }

        ghostRatio = targetRatio;
        hpBarGhost.style.width = Length.Percent(ghostRatio * 100f);
    }

    public void ShowGameOver()
    {
        gameOverPanel.style.display = DisplayStyle.Flex;
    }
}