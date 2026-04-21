using System;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
public class item : MonoBehaviour
{
    public Hatbar hatbar;
    private SpriteRenderer itemUi;

    void Awake()
    {
        hatbar = GameObject.FindGameObjectWithTag("hatbar").GetComponent<Hatbar>();
        itemUi = GetComponent<SpriteRenderer>();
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
}
