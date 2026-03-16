using System;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
public class item : MonoBehaviour
{
    public Hatbar hatbar;
    public GameObject itemUi;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            hatbar.CheckEmpty(itemUi);
            gameObject.SetActive(false);
            Debug.Log(gameObject.name);
        }
    }
}
