using System;
using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class Shop : MonoBehaviour
{
    // --- 싱글톤 인스턴스 ---
    public static Shop Instance { get; private set; }

    public GameObject buyUI;
    public GameObject sellUI;
    private PrefapInfo[] _items;
    private int maxItemCount = 3;

    public Action shopOpen;

    private void Awake()
    {
        // 싱글톤 중복 체크 및 초기화
        if (Instance == null)
        {
            Instance = this;
            // 필요하다면 씬이 바뀌어도 파괴되지 않게 설정
            // DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Debug.LogWarning("Shop 인스턴스가 이미 존재합니다. 현재 오브젝트를 파괴합니다.");
            Destroy(gameObject);
            return;
        }

        _items = Resources.LoadAll<PrefapInfo>("Prefabs");
    }

    private IEnumerator Start()
    {
        // 싱글톤을 사용할 때는 Instance가 정상적으로 할당된 후 로직이 도는 것이 안전합니다.
        yield return new WaitWhile(() => ObjectPooling.Instance == null || !ObjectPooling.Instance.prefabIsLoaded);
        BuyUiUpdate();
    }

    public void BuyUiUpdate()
    {
        Shuffle();

        // 기존 UI 아이템 청소 로직이 필요할 수 있습니다 (중복 생성 방지)
        foreach (Transform child in buyUI.transform)
        {
            // ObjectPooling 시스템에 따라 반납하거나 파괴
            // 예: ObjectPooling.Instance.ReturnToPool(child.gameObject);
        }

        for (int i = 0; i < Mathf.Min(maxItemCount, _items.Length); i++)
        {
            ObjectPooling.Instance.SetItemPos(_items[i]._id, buyUI.transform);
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

    // 외부에서 상점을 열 때 호출할 함수 예시
    public void OpenShopUI()
    {
        buyUI.SetActive(true);
        shopOpen?.Invoke();
    }
}