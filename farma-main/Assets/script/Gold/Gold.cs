using UnityEngine;
using TMPro;
public class Gold : MonoBehaviour
{
    public static Gold Instance;
    [SerializeField]
    public int goldAmount = 0;
    TextMeshProUGUI text;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(gameObject);
        }
        text = GetComponentInChildren<TextMeshProUGUI>();
    }

    void Start()
    {
        text.text = goldAmount.ToString();
    }
    public void DeductGold(int deductGold)
    {
        goldAmount -= deductGold;
        text.text = goldAmount.ToString();
    }
    
    public void AddGold(int addGold)
    {
        goldAmount += addGold;
        text.text = goldAmount.ToString();
    }
    
    
}
