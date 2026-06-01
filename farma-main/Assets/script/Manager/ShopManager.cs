using System;
using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class ShopManager : MonoBehaviour
{
    // --- �̱��� �ν��Ͻ� ---
    public static ShopManager Instance { get; private set; }

    public GameObject buyUI;
    public GameObject sellUI;
    [SerializeField]
    private int maxItemCount = 6;
    private TextAsset shopItemList;
    public Buy buyShop;
    private string[] _items;
    private void Awake()
    {
        // �̱��� �ߺ� üũ �� �ʱ�ȭ
        if (Instance == null)
        {
            Instance = this;
            // �ʿ��ϴٸ� ���� �ٲ� �ı����� �ʰ� ����
            // DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Debug.LogWarning("Shop �ν��Ͻ��� �̹� �����մϴ�. ���� ������Ʈ�� �ı��մϴ�.");
            Destroy(gameObject);
            return;
        }

        shopItemList = Resources.Load<TextAsset>("ShopItemList");
        _items = Array.ConvertAll(shopItemList.text.Split('\n'), item => item.Trim());
    }
    
    public void BuyUiUpdate()
    {
        Shuffle();
        foreach (Item item in buyShop.items)
        {
            PooledObject pooledObject = item.GetComponent<PooledObject>();

            if (pooledObject != null)
            {
                pooledObject.DestroyObj();
            }
        }
        buyShop.items.Clear();
        for (int i = 0; i < Random.Range(1, maxItemCount); i++)
        {
            GameObject obj = ObjectPooling.Instance.SetItemPos(_items[i], buyUI.transform).gameObject;
            PrefabInfo prefabInfo = obj.GetComponent<PrefabInfo>();
            AvailableStock availableStock = obj.GetComponent<AvailableStock>();
            availableStock.SetRandomAmount();
            obj.GetComponent<ItemClick>().AvailableStockAmountUpdate(availableStock.randomAmount);
            prefabInfo.SetInfo();
            buyShop.items.Add(obj.GetComponent<Item>());          
        }
    }

    private void Shuffle()
    {
        for (int i = 0; i < _items.Length; i++)
        {
            int rand = UnityEngine.Random.Range(i, _items.Length);
            (_items[i], _items[rand]) = (_items[rand], _items[i]);
        }
    }
}