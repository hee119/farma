using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shop : MonoBehaviour
{
    public GameObject buyUI;
    public GameObject sellUI;
    private PrefapInfo[] _items;
    [SerializeField]
    private int maxItemCount = 3;

    private void Awake()
    {
        _items = Resources.LoadAll<PrefapInfo>("ItemPrefab");
    }

    private IEnumerator Start()
    {
        yield return new WaitWhile(() =>  !ObjectPooling.Instance.prefabIsLoaded);
        BuyUiUpdate();
    }

    private void BuyUiUpdate()
    {
        Shuffle();
        for (int i = 0; i < maxItemCount; i++)
        {
            ObjectPooling.Instance.SetItemPos(_items[i]._id, buyUI.transform);
        }
    }
    
    private void Shuffle()
    {
        for (int i = 0; i < _items.Length; i++)
        {
            int rand = UnityEngine.Random.Range(i, _items.Length);
            (_items[i],_items[rand]) = (_items[rand],_items[i]);
        }
    }
}
