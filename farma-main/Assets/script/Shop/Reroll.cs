using TMPro;
using UnityEngine;

public class Reroll : MonoBehaviour
{
    public Buy buy;
    public int defaltRerollCost;
    public int rerollCost;
    public bool canReroll = true;
    public int maxRerollCost;
    public TextMeshProUGUI text;

    private void Awake()
    {
        if (!DataManager.Instance.loadedFromSave)
        {
            rerollCost = defaltRerollCost;
            text.text = defaltRerollCost.ToString();
        }
    }
    
    public void ItemReroll()
    {
        if(maxRerollCost >= rerollCost)
            canReroll = true;
        else 
            canReroll = false;
        
        if (canReroll && Gold.Instance.goldAmount >= rerollCost)
        {
            ShopManager.Instance.BuyUiUpdate();
            ItemClickManager.Instance.ResetShopUi();
            buy.SetItemRotation(true);
            Gold.Instance.goldAmount -= rerollCost;
            Gold.Instance.UpdateGold();
            rerollCost = Mathf.RoundToInt(rerollCost * 1.2f);
            text.text = rerollCost.ToString();
            SFXManager.Instance.Play("RerollSound");

            if (maxRerollCost < rerollCost)
            {
                text.GetComponent<LocalizedText>().ForceUpdateText();
            }
        }
        else
        {
            if (maxRerollCost < rerollCost)
            {
                text.GetComponent<LocalizedText>().ForceUpdateText();
            }
            
            SFXManager.Instance.Play("RerollFailed");
        }
    }
}
