using System;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
public class Item : MonoBehaviour
{
    public Hatbar hatbar;
    private SpriteRenderer itemUi;
    private RectTransform rect;
    void Awake()
    {
        hatbar = GameObject.FindGameObjectWithTag("hatbar").GetComponent<Hatbar>();
        itemUi = GetComponent<SpriteRenderer>();
        rect = GetComponent<RectTransform>();
    }

    private void Start()
    {
        if (Shop.Instance != null)
            Shop.Instance.onShopToggled += ItemRotation;
        else
            ItemRotation(false);
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log(itemUi);
            Debug.Log(hatbar);
            hatbar.CheckEmpty(gameObject);
            gameObject.SetActive(false);
            Debug.Log(gameObject.name);
        }
    }

    private void ItemRotation(bool isOpen)
    {
        rect.localEulerAngles = isOpen ? new Vector3(0, 0, 0) : new Vector3(90, 0, 0);
    }
}
