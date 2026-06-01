using UnityEngine;

public class EquipmentManager : MonoBehaviour
{
    public static EquipmentManager Instance;

    private void Awake()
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
    }
   
    public void DurabilityControl()
    {
        switch (PlayerHatbar.Instance.curentItmeManager.type)
        {
            case GameManager.Type.ARMOR:
                break;
            case GameManager.Type.BOOTS:
                break;                
            case GameManager.Type.HELMET:
                break;
            case GameManager.Type.PANTS:
                break;
            case GameManager.Type.WEAPON:
                PlayerHatbar.Instance.curentItmePrefabInfo._durability -= 1;
                break;
            case GameManager.Type.TOOL:
                PlayerHatbar.Instance.curentItmePrefabInfo._durability -= 1;
                break;
        }
        PlayerHatbar.Instance.curentItmeManager.UpdateDurabilityBar();

        if (PlayerHatbar.Instance.curentItmePrefabInfo._durability <= 0)
        {
            PlayerHatbar.Instance.curentItmeManager.amount = 0;
            PlayerHatbar.Instance.curentItmeManager.UpdateAmount();
        }
    }

}
