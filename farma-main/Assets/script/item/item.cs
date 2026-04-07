using System;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
public class item : MonoBehaviour
{
    public Hatbar hatbar;
    public GameObject itemUi;

    void Awake()
    {
        hatbar = GameObject.FindGameObjectWithTag("hatbar").GetComponent<Hatbar>();
        if(itemUi == null)
            Debug.LogError("itemUi is null");
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log(itemUi);
            Debug.Log(hatbar);
            hatbar.CheckEmpty(itemUi);
            gameObject.SetActive(false);
            Image childImage = itemUi.GetComponentInChildren<Image>();
            childImage.enabled = true;
            Debug.Log(gameObject.name);
        }
    }
}
