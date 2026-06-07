using UnityEngine;

public class CropManager : MonoBehaviour
{
    public static CropManager Instance;
    PrefabInfo playerInfo;
    PlayerMove playerMove;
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
        playerInfo = GameObject.FindGameObjectWithTag("Player").GetComponent<PrefabInfo>();
        playerMove = playerInfo.GetComponent<PlayerMove>();
    }

    private void Start()
    {
        PlayerAttack.Instance.playerClickRight += EatCrop;
    }
    public void EatCrop()
    {
        if (PlayerHatbar.Instance.curentItmeManager.type != GameManager.Type.CROP)
            return;

        playerInfo._attack += GameManager.Instance.AllStats[PlayerHatbar.Instance.curentItmeManager.id].attack;
        playerInfo._hp += GameManager.Instance.AllStats[PlayerHatbar.Instance.curentItmeManager.id].hp;
        playerInfo._speed += GameManager.Instance.AllStats[PlayerHatbar.Instance.curentItmeManager.id].speed;
        playerMove.SetSpeed();
        SFXManager.Instance.Play("Eat");
        PlayerHatbar.Instance.curentItmeManager.amount -= 1;
        PlayerHatbar.Instance.curentItmeManager.UpdateAmount();
        
    }
}