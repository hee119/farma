using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections.Generic;
public class PlayerHatbar : MonoBehaviour
{
    Hatbar hatbar = null;
    List<SlotManage> slotManages = new List<SlotManage>();
    [SerializeField]
    public GameObject curentItme;
    public ItemManager curentItmeManager { get; private set; }
    public ItemManager lastItemManager;
    private void Awake()
    {
        hatbar = GameObject.FindWithTag("hatbar").GetComponent<Hatbar>();
    }

    void Start()
    {
        
        for(int i = 0; i < hatbar.SlotList.Count; i++)
        {
            slotManages.Add(hatbar.SlotList[i].GetComponent<SlotManage>());
        }
        slotManages[0].slotOutLine.GetComponent<Image>().color = new Color(98f/255f,98f/255f,98f/255f,231f/255f);  
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnHatbar(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        Debug.Log(context);
        for (int i = 0; i < slotManages.Count; i++)
        {
            slotManages[i].isSelected = false;
            if (!slotManages[i].isSelected)
                slotManages[i].slotOutLine.GetComponent<Image>().color = new Color(98f / 255f, 98f / 255f, 98f / 255f, 231f / 255f);
        }

        int hatValue = (int)context.ReadValue<float>() - 1;
        slotManages[hatValue].slotOutLine.GetComponent<Image>().color = new Color(0, 0, 0, 1);
        slotManages[hatValue].isSelected = true;
        if (lastItemManager != null && lastItemManager.item != null)
            lastItemManager.item.SetActive(false);

        curentItme = null;
        curentItmeManager = null;
        for (int i = 0; i < slotManages[hatValue].transform.childCount; i++)
        {
            if (slotManages[hatValue].transform.GetChild(i).CompareTag("ItemUi"))
            {
                curentItme = slotManages[hatValue].transform.GetChild(i).gameObject;
                curentItmeManager = curentItme.GetComponent<ItemManager>();
                lastItemManager = curentItmeManager;
                Debug.Log("¿€µø¡ﬂ");
            }
        }

        if (curentItmeManager != null && curentItmeManager.item != null)
        {
            curentItmeManager.item.SetActive(true);
        }
    }
}
