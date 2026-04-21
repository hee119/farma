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
    public Action<bool> onShopToggled;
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
        _items = shopItemList.text.Split('\n');
    }

    private IEnumerator Start()
    {
        // �̱����� ����� ���� Instance�� ���������� �Ҵ�� �� ������ ���� ���� �����մϴ�.
        yield return new WaitWhile(() => ObjectPooling.Instance == null || !ObjectPooling.Instance.prefabIsLoaded);
        BuyUiUpdate();
    }

    private void OnEnable()
    {
        onShopToggled?.Invoke(true);
    }
    
    private void OnDisable()
    {
        onShopToggled?.Invoke(false);
    }
    public void BuyUiUpdate()
    {
        Shuffle();
        for (int i = 0; i < Mathf.Min(maxItemCount, _items.Length); i++)
        {
            ObjectPooling.Instance.SetItemPos(_items[i],  buyUI.transform);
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