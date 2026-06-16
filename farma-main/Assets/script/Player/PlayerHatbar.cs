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
    [SerializeField]
    public List<SlotManage> slotManages = new List<SlotManage>();

    [SerializeField]
    public GameObject curentItme;
    [FormerlySerializedAs("curentItmePrefapInfo")] public PrefabInfo curentItmePrefabInfo;

    public ItemManager curentItmeManager { get; private set; }
    public ItemManager lastItemManager;
    public int hatValue = 0;
    private bool ignoreScroll;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        var hatbarObj = GameObject.FindWithTag("hatbar");
        Debug.Log("hatbarObj: " + hatbarObj); // null이면 여기가 문제
        hatbar = hatbarObj.GetComponent<Hatbar>();
        Debug.Log("hatbar: " + hatbar);
    }

    void Start()
    {
        if (hatbar == null)
        {
            Debug.LogError("hatbar를 찾지 못했습니다! 태그 확인하세요.");
            return;
        }

        for (int i = 0; i < hatbar.SlotList.Count; i++)
        {
            var slot = hatbar.SlotList[i].GetComponent<SlotManage>();
            if (slot == null)
                Debug.LogError($"SlotList[{i}]에 SlotManage 컴포넌트가 없습니다!");
            slotManages.Add(slot);
        }

        slotManages[0].slotOutLine.GetComponent<Image>().color = new Color(98f / 255f, 98f / 255f, 98f / 255f, 231f / 255f);
        CurrentItemFind(hatValue);
    }

    public void OnHatbar(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        ignoreScroll = true; // 남아있는 스크롤 무시

        int slotIndex = (int)context.ReadValue<float>() - 1;
        CurrentItemFind(slotIndex);

        Invoke(nameof(EnableScroll), 0.2f);
    }

    private void EnableScroll()
    {
        ignoreScroll = false;
    }
    
    public void OnMouseScroll(InputAction.CallbackContext context)
    {
        if (!context.performed || ignoreScroll)
            return;
        Debug.Log($"{context.phase} / {context.ReadValue<Vector2>()}");
        float scroll = context.ReadValue<Vector2>().y;

        if (Mathf.Approximately(scroll, 0))
            return;
        if (scroll < 0)
        {
            hatValue = (hatValue + 1) % 10;
        }
        else if (scroll > 0)
        {
            hatValue = (hatValue - 1 + 10) % 10;
        }
        
        CurrentItemFind(hatValue);
    }

    public void CurrentItemFind(int context)
    {
        for (int i = 0; i < slotManages.Count; i++)
        {
            slotManages[i].isSelected = false;
            if (!slotManages[i].isSelected)
            {
                Debug.Log(i);
                if(slotManages[i].slotOutLine != null)
                    slotManages[i].slotOutLine.GetComponent<Image>().color = new Color(98f / 255f, 98f / 255f, 98f / 255f, 231f / 255f);
            }
        }

        hatValue = context;

        slotManages[hatValue].slotOutLine.GetComponent<Image>().color = new Color(0, 0, 0, 1);
        slotManages[hatValue].isSelected = true;

        if (lastItemManager != null && lastItemManager.itemObject != null)
            lastItemManager.itemObject.SetActive(false);

        curentItme = null;
        curentItmeManager = null;
        curentItmePrefabInfo = null;

        for (int i = 0; i < slotManages[hatValue].transform.childCount; i++)
        {
            if (slotManages[hatValue].transform.GetChild(i).CompareTag("ItemUi"))
            {
                curentItme = slotManages[hatValue].transform.GetChild(i).gameObject;
                curentItmeManager = curentItme.GetComponent<ItemManager>();
                if (curentItmeManager != null && curentItmeManager.itemObject != null)
                    curentItmePrefabInfo = curentItmeManager.itemObject.GetComponent<PrefabInfo>();
                lastItemManager = curentItmeManager;
            }
        }

        if (curentItmeManager != null && curentItmeManager.itemObject != null)
        {
            curentItmeManager.itemObject.SetActive(true);
        }
    }
}