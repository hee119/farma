using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class ItemManager : MonoBehaviour
{
    public GameManager.Type type;
    public int amount = 0;
    public Transform myMom;
    public string id;
    public string tileId;
    public string cropId;
    private DraggableObject draggableObject;
    public Image image;
    public GameObject itemObject;
    public Item item;
    public PrefabInfo itemPrefab;
    public Slider durabilityBar;

    private void Awake()
    {
        

        myMom = transform.parent;
        draggableObject = GetComponent<DraggableObject>();
        image = GetComponent<Image>();

        if (type != GameManager.Type.SEED && type != GameManager.Type.CROP && type != GameManager.Type.NONE)
            durabilityBar.gameObject.SetActive(true);
        else
            durabilityBar.gameObject.SetActive(false);
    }

    public bool IsMaxAmount(ItemManager itemManager)
    {
        ReturnAmount();
        if (type != itemManager.type || id != itemManager.id)
        {
            return true;
        }

        if (amount + itemManager.amount >= (int)GameManager.Instance.itemMaxAmout[itemManager.type])
        {
            return true;
        }
        return false;
    }
    
    public int ReturnAmount()
    {
        return amount;
    }

    public void SetType(string _id, string _type, string _tildId, string _cropId)
    {
        Debug.Log($"TYPE RAW = {_type}");
        Debug.Log($"PARSED TYPE = {type}");
        Debug.Log($"durabilityBar active before = {durabilityBar.gameObject.activeSelf}");
        id = _id;
        type = (GameManager.Type)Enum.Parse(typeof(GameManager.Type), _type);
        tileId = _tildId;
        cropId = _cropId;
        if (type != GameManager.Type.SEED && type != GameManager.Type.CROP && type != GameManager.Type.NONE)
        {
            itemPrefab = itemObject.GetComponent<PrefabInfo>();
            UpdateDurabilityBar();
            durabilityBar.gameObject.SetActive(true);
        }
        else
            durabilityBar.gameObject.SetActive(false);
    }

    public void UpdateAmount()
    {
        if (amount <= 0)
        {
            type = GameManager.Type.NONE;
            id = null;
            image.enabled = false;
            draggableObject.myAmount.text = "";
            itemObject.SetActive(false);
            itemObject = null;
            itemPrefab = null;
            durabilityBar.gameObject.SetActive(false);
            return;
        }
        if (amount > 1)
            draggableObject.myAmount.text = ReturnAmount().ToString();
        else
            draggableObject.myAmount.text = "";
    }

    public void UpdateDurabilityBar()
    {
        if (amount <= 0 || itemPrefab == null)
            return;
        
        durabilityBar.value = itemPrefab._durability / GameManager.Instance.AllStats[id].durability;
    }

    public void SetImage()
    {
        image = GetComponent<Image>();
    }
}
