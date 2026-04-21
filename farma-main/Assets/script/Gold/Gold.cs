using UnityEngine;
using TMPro;
public class Gold : MonoBehaviour
{
    [SerializeField]
    int goldAmount = 0;
    TextMeshProUGUI text;

    void Awake()
    {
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
