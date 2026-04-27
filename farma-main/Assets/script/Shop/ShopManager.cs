using System;
using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class Shop : MonoBehaviour
{
    // --- �̱��� �ν��Ͻ� ---
    public static Shop Instance { get; private set; }

    public GameObject buyUI;
    public GameObject sellUI;
    [SerializeField]
    private int maxItemCount = 3;
    private TextAsset shopItemList;
    public Buy shop;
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

        StartCoroutine(ObjectPoolingWait());
        shopItemList = Resources.Load<TextAsset>("ShopItemList");
        _items = Array.ConvertAll(shopItemList.text.Split('\n'), item => item.Trim());
    }

    private IEnumerator ObjectPoolingWait()
    {
        // �̱����� ����� ���� Instance�� ���������� �Ҵ�� �� ������ ���� ���� �����մϴ�.
        yield return new WaitWhile(() => ObjectPooling.Instance == null || !ObjectPooling.Instance.prefabIsLoaded);
        BuyUiUpdate();
    }
    
    public void BuyUiUpdate()
    {
        Shuffle();
        shop.items.Clear();
        for (int i = 0; i < Mathf.Min(maxItemCount, _items.Length); i++)
        {
          shop.items.Add(ObjectPooling.Instance.SetItemPos(_items[i],  buyUI.transform).GetComponent<Item>());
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