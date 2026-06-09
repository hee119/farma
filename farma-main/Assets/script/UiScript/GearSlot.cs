using UnityEngine.UI;
using UnityEngine;

public class GearSlot : MonoBehaviour
{
   private PrefabInfo playerInfo;
   private PlayerMove playerMove;
   public DraggableObject draggable;
   [SerializeField]
   private GameManager.Type GearType;
   private ItemManager lastGear;
   public SpriteRenderer gearSprite;
   public void Awake()
   {
      playerInfo = GameObject.FindGameObjectWithTag("Player").GetComponent<PrefabInfo>();
      playerMove = playerInfo.GetComponent<PlayerMove>();
   }

   public void IsGear(ItemManager item, ItemManager target)
   {
      bool canEquip = item != null && item.type == GearType && (target.type == GearType || target.type == GameManager.Type.NONE);

      if (canEquip)
      {
         draggable.SwapSlot();
      }
      else
         draggable.ReturnSlot();
   }

   public void GearSet(ItemManager item)
   {
      UnGear();

      if (item.type == GearType)
      {
         playerInfo._hp += GameManager.Instance.AllStats[item.id].hp;
         playerInfo._attack += GameManager.Instance.AllStats[item.id].attack;
         playerInfo._speed += GameManager.Instance.AllStats[item.id].speed;
         playerMove.SetSpeed();
         gearSprite.sprite = item.GetComponent<Image>().sprite;
         lastGear = item;
      }
   }
   
   public void UnGear()
   {
      if (lastGear == null) return;

      Debug.Log("UnGear id: " + lastGear.id);
      Debug.Log("AllStats has key: " + GameManager.Instance.AllStats.ContainsKey(lastGear.id));
    
      playerInfo._hp -= GameManager.Instance.AllStats[lastGear.id].hp;
      playerInfo._hp -= GameManager.Instance.AllStats[lastGear.id].hp;
      playerInfo._attack -= GameManager.Instance.AllStats[lastGear.id].attack;
      playerInfo._speed -= GameManager.Instance.AllStats[lastGear.id].speed;
      gearSprite.sprite = null;
      playerMove.SetSpeed();
      lastGear = null;
   }

   public void DestroyGear()
   {
      if (lastGear == null) return;
      
      lastGear.gameObject.SetActive(false);
   }
}
