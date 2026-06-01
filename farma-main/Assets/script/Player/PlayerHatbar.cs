using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.Serialization;

public class PlayerHatbar : MonoBehaviour
{
    public static PlayerHatbar Instance { get; private set; }

    Hatbar hatbar = null;
    List<SlotManage> slotManages = new List<SlotManage>();

    [SerializeField]
    public GameObject curentItme;
    [FormerlySerializedAs("curentItmePrefapInfo")] public PrefabInfo curentItmePrefabInfo;

    public ItemManager curentItmeManager { get; private set; }
    public ItemManager lastItemManager;
    public int hatValue = 0;

    private void Awake()
    {
        // ⭐ 싱글톤 로직
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        // DontDestroyOnLoad(gameObject); // 필요하면 켜

        hatbar = GameObject.FindWithTag("hatbar").GetComponent<Hatbar>();
    }

    void Start()
    {
        for(int i = 0; i < hatbar.SlotList.Count; i++)
        {
            slotManages.Add(hatbar.SlotList[i].GetComponent<SlotManage>());
        }

        slotManages[0].slotOutLine.GetComponent<Image>().color = new Color(98f/255f,98f/255f,98f/255f,231f/255f);
        CurrentItemFind(hatValue);
    }

    public void OnHatbar(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        int slotIndex  = (int)context.ReadValue<float>() - 1;
        CurrentItemFind(slotIndex);
    }

    public void CurrentItemFind(int context)
    {
        for (int i = 0; i < slotManages.Count; i++)
        {
            slotManages[i].isSelected = false;
            if (!slotManages[i].isSelected)
                slotManages[i].slotOutLine.GetComponent<Image>().color = new Color(98f / 255f, 98f / 255f, 98f / 255f, 231f / 255f);
        }

        hatValue = context;

        slotManages[hatValue].slotOutLine.GetComponent<Image>().color = new Color(0, 0, 0, 1);
        slotManages[hatValue].isSelected = true;

        if (lastItemManager != null && lastItemManager.item != null)
            lastItemManager.item.SetActive(false);

        curentItme = null;
        curentItmeManager = null;
        curentItmePrefabInfo = null;

        for (int i = 0; i < slotManages[hatValue].transform.childCount; i++)
        {
            if (slotManages[hatValue].transform.GetChild(i).CompareTag("ItemUi"))
            {
                curentItme = slotManages[hatValue].transform.GetChild(i).gameObject;
                curentItmeManager = curentItme.GetComponent<ItemManager>();
                if (curentItmeManager != null && curentItmeManager.item != null)
                    curentItmePrefabInfo = curentItmeManager.item.GetComponent<PrefabInfo>();
                lastItemManager = curentItmeManager;
            }
        }

        if (curentItmeManager != null && curentItmeManager.item != null)
        {
            curentItmeManager.item.SetActive(true);
        }
    }
}