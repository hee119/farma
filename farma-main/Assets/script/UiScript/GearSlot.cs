using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;
using UnityEngine;

public class GearSlot : MonoBehaviour
{
   private PrefabInfo playerInfo;
   private PlayerMove playerMove;
   private PlayerStats playerStats;
   public DraggableObject draggable;
   [SerializeField]
   private GameManager.Type GearType;
   private ItemManager lastGear;
   private string lastGearId;
   public List<SpriteRenderer> gearSprite = new();

   public void Awake()
   {
      playerInfo = GameObject.FindGameObjectWithTag("Player").GetComponent<PrefabInfo>();
      playerMove = playerInfo.GetComponent<PlayerMove>();
      playerStats = playerInfo.GetComponent<PlayerStats>();
   }

   public GameManager.Type GetGearType() => GearType;
   public string GetLastGearId() => lastGearId;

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

   public void GearSet(ItemManager itemManager)
   {
      UnGear();
      Item item = itemManager.item;
      if (itemManager.type == GearType)
      {
         playerStats.maxHp += GameManager.Instance.AllStats[itemManager.id].hp;
         playerInfo._attack += GameManager.Instance.AllStats[itemManager.id].attack;
         playerInfo._speed += GameManager.Instance.AllStats[itemManager.id].speed;

         playerMove.SetSpeed();

         if (item != null && item.gearImage.Count > 0)
         {
            for (int i = 0; i < gearSprite.Count; i++)
            {
               gearSprite[i].sprite = item.gearImage[i].sprite;
            }
         }
         else if (gearSprite.Count > 0)
         {
            gearSprite[0].sprite = itemManager.GetComponent<Image>().sprite;
         }

         lastGear = itemManager;
         lastGearId = itemManager.id;
      }
   }

   /// <summary>
   /// 세이브 데이터로부터 기어를 복원할 때 호출.
   /// ItemManager 없이 id와 Item(스프라이트 정보)만으로 능력치/스프라이트를 적용한다.
   /// </summary>
   public void LoadGear(string id, Item item, Sprite fallbackSprite)
   {
      UnGear();

      if (string.IsNullOrEmpty(id) || !GameManager.Instance.AllStats.ContainsKey(id))
         return;
      if (playerInfo == null)
      {
         GameObject player = GameObject.FindGameObjectWithTag("Player");

         if (player != null)
         {
            playerInfo = player.GetComponent<PrefabInfo>();
            playerMove = player.GetComponent<PlayerMove>();
            playerStats = player.GetComponent<PlayerStats>();
         }
      }

      if (playerInfo == null || playerMove == null || playerStats == null)
      {
         Debug.LogError("Player 참조 없음");
         return;
      }
      
      Debug.Log($"playerInfo = {playerInfo}");
      Debug.Log($"playerMove = {playerMove}");
      Debug.Log($"playerStats = {playerStats}");
      Debug.Log($"GameManager = {GameManager.Instance}");
      Debug.Log($"AllStats contains = {GameManager.Instance.AllStats.ContainsKey(id)}");
      Debug.Log($"id = {id}");
      playerStats.maxHp += GameManager.Instance.AllStats[id].hp;
      playerInfo._attack += GameManager.Instance.AllStats[id].attack;
      playerInfo._speed += GameManager.Instance.AllStats[id].speed;

      playerMove.SetSpeed();

      if (item != null && item.gearImage != null && item.gearImage.Count > 0)
      {
         int count = Mathf.Min(gearSprite.Count, item.gearImage.Count);
         for (int i = 0; i < count; i++)
         {
            if (gearSprite[i] == null)
            {
               Debug.LogWarning($"gearSprite[{i}] is null");
               continue;
            }
            if (item.gearImage[i] == null)
            {
               Debug.LogWarning($"item.gearImage[{i}] is null");
               continue;
            }

            gearSprite[i].sprite = item.gearImage[i].sprite;
         }
      }
      else if (gearSprite.Count > 0 && fallbackSprite != null)
      {
         if (gearSprite[0] != null)
            gearSprite[0].sprite = fallbackSprite;
      }

      lastGearId = id;
   }

   public void UnGear()
   {
      if (string.IsNullOrEmpty(lastGearId)) return;

      if (GameManager.Instance.AllStats.ContainsKey(lastGearId))
      {
         playerInfo._hp -= GameManager.Instance.AllStats[lastGearId].hp;
         playerStats.maxHp -= GameManager.Instance.AllStats[lastGearId].hp;
         playerInfo._attack -= GameManager.Instance.AllStats[lastGearId].attack;
         playerInfo._speed -= GameManager.Instance.AllStats[lastGearId].speed;
      }

      for (int i = 0; i < gearSprite.Count; i++)
      {
         gearSprite[i].sprite = null;
      }

      playerMove.SetSpeed();
      lastGearId = null;
      lastGear = null;
   }

   public void DestroyGear()
   {
      if (lastGear == null) return;

      lastGear.gameObject.SetActive(false);
   }
}