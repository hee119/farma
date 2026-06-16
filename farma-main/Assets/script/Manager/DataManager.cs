using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using System.Linq;
using System.Runtime.Serialization;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance;
    private string path;
    public bool isLoading = true;
    public bool loadedFromSave = false;
    public bool isFirstLoad = true;
    public int currentSlot;
    public bool isChangingScene = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private string GetSavePath()
    {
        return Application.persistentDataPath + $"/save{currentSlot}.json";
    }
    
    public void Save()
    {
        
        path = GetSavePath();
        SaveData data = new SaveData();
        
        //===========Gold===========
        data.gold = Gold.Instance.goldAmount;
        
        //===========Player===========
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        PrefabInfo playerInfo = player.GetComponent<PrefabInfo>();
        data.player = new PlayerData
        {
            hp = playerInfo._hp,
            speed = playerInfo._speed,
            attack = playerInfo._attack,
            spawnVec = player.transform.position,
        };
        
        //===========Monster===========
        GameObject[] monsters = GameObject.FindGameObjectsWithTag("Monster");
        data.monsters = new List<MonsterData>();
        foreach (GameObject monster in monsters)
        {
            PrefabInfo monsterInfo =  monster.GetComponent<PrefabInfo>();
            data.monsters.Add(new MonsterData
            {
                id = monsterInfo._id,
                hp = monsterInfo._hp,
                spawnVec = new Vector3(monster.transform.position.x,monster.transform.position.y,monster.transform.position.z)
            }); 
        }
        //===========Home===========
        GameObject[] homes = GameObject.FindGameObjectsWithTag("Home");

        PrefabInfo homeInfo = null;

        foreach (GameObject home in homes)
        {
            homeInfo = home.GetComponent<PrefabInfo>();

            if (homeInfo != null)
                break;
        }

        if (homeInfo != null)
        {
            data.home = new HomeData
            {
                hp = homeInfo._hp,
            };
        }
        
        //===========Tiles===========
        GameObject[] tiles = GameObject.FindGameObjectsWithTag("farmland")
            .Concat(GameObject.FindGameObjectsWithTag("crop"))
            .ToArray();        
        
        data.tiles = new List<TileData>();
        
        foreach (GameObject tile in tiles)
        {
            CropState tileInfo =  tile.GetComponent<CropState>();
            data.tiles.Add(new TileData
                {
                    id = tileInfo.Id,
                    currentTime = tileInfo.currentTime,
                    currentStep = tileInfo.currentStep,
                    spawnVec = tile.transform.position,
                }
                );
        }

        //===========Shop===========
        data.shopData = new List<ShopData>();

        for (int i = 0; i < ShopManager.Instance.buyShop.items.Count; i++)
        {
            ItemClick targetItem = ShopManager.Instance.buyShop.items[i].GetComponent<ItemClick>();

            ShopData shopData = new ShopData
            {
                id = ShopManager.Instance.buyShop.items[i]._prefabInfo._id,
                availableStock = targetItem.availableStockAmount,
                rand = ShopManager.Instance.rand
            };
            Debug.Log(shopData.id);
            Debug.Log(shopData.availableStock);
            Debug.Log(shopData.rand);
            data.shopData.Add(shopData);
        }
        
        //Inventory
        
            data.inventoryData = new List<InventoryData>();

            Hatbar hatbar = FindAnyObjectByType<Hatbar>();
            for (int i = 0; i < hatbar.SlotList.Count; i++)
            {
                hatbar.slotManages[i].SetItemManager();
                Debug.Log($"slot : {hatbar.SlotList[i].name}, itemManager : {hatbar.slotManages[i].itemManager}");
                if (hatbar.slotManages[i].itemManager == null)
                {
                    continue;
                }
                if (hatbar.slotManages[i].itemManager.itemPrefab != null)
                {
                    if (PlayerHatbar.Instance == null || hatbar.slotManages[i].itemManager.id ==null|| hatbar.slotManages[i].itemManager == null|| hatbar.slotManages[i].itemManager.itemPrefab == null)
                    {
                        
                    }
                    Debug.Log($"{PlayerHatbar.Instance.hatValue} {hatbar.slotManages[i].itemManager.id} {hatbar.slotManages[i].itemManager} {hatbar.slotManages[i].itemManager.itemPrefab}");
                    InventoryData inventoryData = new InventoryData
                    {
                        currentSlot = PlayerHatbar.Instance.hatValue,
                        id = hatbar.slotManages[i].itemManager.id,
                        amount = hatbar.slotManages[i].itemManager.amount,
                        durability = hatbar.slotManages[i].itemManager.itemPrefab._durability
                    };
                    data.inventoryData.Add(inventoryData);
                }
                else
                {
                    InventoryData inventoryData = new InventoryData
                    {
                        currentSlot = PlayerHatbar.Instance.hatValue,
                        id = hatbar.slotManages[i].itemManager.id,
                        amount = hatbar.slotManages[i].itemManager.amount,
                        durability = 0
                    };
                    data.inventoryData.Add(inventoryData);
                    Debug.Log(inventoryData.currentSlot);
                }
            }

        //Item
        
        GameObject[] items = GameObject.FindGameObjectsWithTag("Item")
            .Concat(GameObject.FindGameObjectsWithTag("ItemUi"))
            .Where(obj => obj.transform.parent == null)
            .ToArray();

        if (items.Length > 0)
        {
            data.itemData = new List<ItemData>();

            for (int i = 0; i < items.Length; i++)
            {
                ItemData itemData = new ItemData
                {
                    id = items[i].GetComponent<PrefabInfo>()._id,
                    spawnVec = items[i].transform.position,
                };
                data.itemData.Add(itemData);
            }
        }
        
        //Reroll
        
        Reroll reroll = FindObjectsByType<Reroll>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        ).FirstOrDefault();
        
        data.rerollData = new RerollData();
        
        data.rerollData.rerollCost = reroll.rerollCost;
        
        Debug.Log(data.rerollData.rerollCost);
        
        //Gear
        GearSlot[] gearSlots = FindObjectsByType<GearSlot>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        data.gearData = new List<GearData>();

        foreach (var slot in gearSlots)
        {
            string gearId = slot.GetLastGearId();
            if (!string.IsNullOrEmpty(gearId))
            {
                data.gearData.Add(new GearData
                {
                    id = gearId,
                    type = slot.GetGearType().ToString()
                });
            }
        }
        
        //LastPlayTime
        data.lastPlayTime = new LastPlayTime();
        data.lastPlayTime.lastSavedTime = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        data.lastPlayTime.totalPlayTime = GameManager.Instance.totalPlayTime;

        data.isFirstLoad = isFirstLoad;
        string json = JsonUtility.ToJson(data);
        File.WriteAllText(path, json);
        Debug.Log("저장완료");
    }

    public void Load()
    {
        isLoading = true;
        Debug.Log("isLoading");
        path = GetSavePath();
        
        if (!File.Exists(path))
        {
            Debug.Log("세이브 파일 없음");
            return;
        }

        string json = File.ReadAllText(path);
        SaveData data = JsonUtility.FromJson<SaveData>(json);
        Debug.Log("shopData count: " + (data.shopData == null ? "null" : data.shopData.Count.ToString()));

        // ================= GOLD =================
        Gold.Instance.goldAmount = data.gold;
        Gold.Instance.UpdateGold();

        // ================= PLAYER =================
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        PrefabInfo playerInfo = player.GetComponent<PrefabInfo>();

        playerInfo._hp = data.player.hp;
        playerInfo._speed = data.player.speed;
        playerInfo._attack = data.player.attack;

        player.transform.position = data.player.spawnVec;

        Rigidbody playerRb = player.GetComponent<Rigidbody>();
        if (playerRb != null)
        {
            playerRb.position = data.player.spawnVec;  // ← 추가
            playerRb.linearVelocity = Vector3.zero;    // ← 추가
            playerRb.angularVelocity = Vector3.zero;   // ← 추가
        }

        // ================= MONSTERS =================
        for (int i = 0; i < data.monsters.Count; i++)
        {
            PrefabInfo monsterInfo = ObjectPooling.Instance.a(data.monsters[i].id, data.monsters[i].spawnVec).gameObject.GetComponent<PrefabInfo>();
            monsterInfo._hp = data.monsters[i].hp;
            monsterInfo._id = data.monsters[i].id;
        }

        // ================= Home =================
        GameObject[] homes = GameObject.FindGameObjectsWithTag("Home");

        PrefabInfo homeInfo = null;

        foreach (GameObject home in homes)
        {
            homeInfo = home.GetComponent<PrefabInfo>();

            if (homeInfo != null)
                break;
        }        
        
        homeInfo._hp = data.home.hp;
        
        // ================= Tile =================
        for (int i = 0; i < data.tiles.Count; i++)
        {
            CropState tile = ObjectPooling.Instance.a(data.tiles[i].id, data.tiles[i].spawnVec).gameObject.GetComponent<CropState>();
            tile.Init(data.tiles[i].id, data.tiles[i].currentTime, data.tiles[i].currentStep);
        }
        
        //===========Shop===========
        ShopManager.Instance.rand = data.shopData[0].rand;

        int count = 0;
        for (int i = 0; i < data.shopData[0].rand; i++)
        {
            for (int j = 0; j < ShopManager.Instance._items.Length; j++)
            {
                if (ShopManager.Instance._items[j] == data.shopData[i].id)
                {
                    (ShopManager.Instance._items[j] , ShopManager.Instance._items[count]) = (ShopManager.Instance._items[count], ShopManager.Instance._items[j]);
                    count++;
                    break;
                }
            
            }
        }

        List<int> array = new();
        for (int i = 0; i < data.shopData[0].rand; i++)
        {
            array.Add(data.shopData[i].availableStock);
        }
        ShopManager.Instance.ItemUpdateLoad(array);
        ShopManager.Instance.buyShop.ItemUiUpdate();
        
        //Inventory
        Hatbar hatbar = FindAnyObjectByType<Hatbar>();
        Debug.Log(hatbar);
        Debug.Log(data.inventoryData.Count);
        if (data.inventoryData.Count >= 1)
        {
            for (int i = 0; i < hatbar.SlotList.Count; i++)
            {
                if (string.IsNullOrEmpty(data.inventoryData[i].id))
                    continue;

                Item item = ObjectPooling.Instance.a(data.inventoryData[i].id, new Vector3(10000, 10000, 10000)).gameObject.GetComponent<Item>();
                hatbar.slotManages[i].itemManager.itemObject = item.item;
                item.ItemInit();
                item.GetComponent<PooledObject>().DestroyObj();
                hatbar.slotManages[i].itemManager.id = data.inventoryData[i].id;
                hatbar.slotManages[i].itemManager.amount = data.inventoryData[i].amount;
                hatbar.slotManages[i].itemManager.SetImage();
                hatbar.slotManages[i].itemManager.image.sprite = item.GetComponent<Image>().sprite;
                hatbar.slotManages[i].itemManager.image.enabled = true;
                Debug.Log(GameManager.Instance.AllStats[data.inventoryData[i].id].type);
                hatbar.slotManages[i].itemManager.SetType(
                    data.inventoryData[i].id,
                    GameManager.Instance.AllStats[data.inventoryData[i].id].type,
                    GameManager.Instance.AllStats[data.inventoryData[i].id].tileId,
                    GameManager.Instance.AllStats[data.inventoryData[i].id].cropId
                );

                Debug.Log($"[즉시확인] slot {i} type: {hatbar.slotManages[i].itemManager.type}, instanceID: {hatbar.slotManages[i].itemManager.GetInstanceID()}");                if (hatbar.slotManages[i].itemManager.itemPrefab != null)
                {
                    hatbar.slotManages[i].itemManager.itemPrefab._durability = data.inventoryData[i].durability;
                    hatbar.slotManages[i].itemManager.UpdateDurabilityBar();
                }

            }
        }

        PlayerHatbar.Instance.CurrentItemFind(data.inventoryData[0].currentSlot);

        
        //ItemData
        for (int i = 0; i < data.itemData.Count; i++)
        {
            ObjectPooling.Instance.a(data.itemData[i].id, data.itemData[i].spawnVec);
        }
        
        //Reroll
        
        Reroll reroll = FindObjectsByType<Reroll>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        ).FirstOrDefault();

        Debug.Log(data.rerollData.rerollCost);
        reroll.rerollCost = data.rerollData.rerollCost;
        reroll.text.text = reroll.rerollCost.ToString();
        
        //Gear
        GearSlot[] gearSlotsLoad = FindObjectsByType<GearSlot>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        if (data.gearData != null)
        {
            foreach (var gd in data.gearData)
            {
                if (string.IsNullOrEmpty(gd.id))
                    continue;

                GearSlot targetSlot = gearSlotsLoad.FirstOrDefault(
                    g => g.GetGearType().ToString() == gd.type
                );

                if (targetSlot == null)
                {
                    Debug.LogWarning($"GearSlot 못찾음: type={gd.type}");
                    continue;
                }

                GameObject tempObj = ObjectPooling.Instance.a(gd.id, new Vector3(10000, 10000, 10000));
                Item tempItem = tempObj.GetComponent<Item>();
                tempItem.ItemInit();
                Sprite fallbackSprite = null;
                Image tempImage = tempObj.GetComponent<Image>();
                if (tempImage != null)
                    fallbackSprite = tempImage.sprite;
                else
                {
                    SpriteRenderer tempSr = tempObj.GetComponent<SpriteRenderer>();
                    if (tempSr != null)
                        fallbackSprite = tempSr.sprite;
                }

                targetSlot.LoadGear(gd.id, tempItem, fallbackSprite);

                tempObj.GetComponent<PooledObject>().DestroyObj();
            }
        }
        
        //LastPlayTime
        GameManager.Instance.totalPlayTime = data.lastPlayTime.totalPlayTime;
        
        Debug.Log("로딩완료");
        
        isFirstLoad = data.isFirstLoad;
        isLoading = false;
    }
    
}


[System.Serializable]
public class SaveData
{
    public int gold;
    public bool isFirstLoad = true;
    public PlayerData player;
    public List<MonsterData> monsters = new List<MonsterData>();
    public HomeData home;
    public List<TileData> tiles = new List<TileData>();
    public List<ShopData> shopData;
    public List<InventoryData> inventoryData = new List<InventoryData>();
    public List<ItemData> itemData = new List<ItemData>();
    public RerollData rerollData;
    public LastPlayTime lastPlayTime;
    public List<GearData> gearData = new List<GearData>();
}

[System.Serializable]
public class PlayerData
{
    public Vector3 spawnVec;

    public float hp;
    public float speed;
    public int attack;
}

[System.Serializable]
public class MonsterData
{
    public string id;
    public float hp;
    
    public Vector3 spawnVec;
}

[System.Serializable]
public class HomeData
{
    public float hp;
}

[System.Serializable]
public class TileData
{
    public string id;
    public float currentTime;
    public int currentStep;
    public Vector3 spawnVec;
}

[System.Serializable]
public class ShopData
{
    public int rand;
    public string id;
    public int availableStock;
}

[System.Serializable]
public class InventoryData
{
    public int currentSlot;
    public string id;
    public int amount;
    public float durability;
}

[System.Serializable]
public class ItemData
{
    public string id;
    public Vector3 spawnVec;
}

[System.Serializable]
public class RerollData
{
    public int rerollCost;
}

[System.Serializable]
public class LastPlayTime
{
    public string lastSavedTime;
    public float totalPlayTime;
}

[System.Serializable]
public class GearData
{
    public string id;
    public string type; // GearSlot의 GearType (enum.ToString())
}