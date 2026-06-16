using System;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Serialization;
using UnityEngine.UI;
public class Item : MonoBehaviour
{
    public Hatbar hatbar;
    private SpriteRenderer itemUi;
    private RectTransform rect;
    public GameObject item;
    public PrefabInfo _prefabInfo;
    public GameObject target;
    private bool isPicked = false;
    private PlayerStats playerStats;
    public List<Image> gearImage = new List<Image>();
    void Awake()
    {
        hatbar = GameObject.FindGameObjectWithTag("hatbar").GetComponent<Hatbar>();
        itemUi = GetComponent<SpriteRenderer>();
        rect = GetComponent<RectTransform>();
        playerStats = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerStats>();
        target = playerStats.playerSprite;
        _prefabInfo = GetComponent<PrefabInfo>();
        gearImage = new List<Image>(GetComponentsInChildren<Image>(true));

        Image myImage = GetComponent<Image>();
        if (myImage != null)
        {
            gearImage.Remove(myImage);
        }    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isPicked)
        {
            isPicked = true;
            Debug.Log(itemUi);
            Debug.Log(hatbar);
            hatbar.CheckEmpty(gameObject);
            gameObject.SetActive(false);
        }
    }

    public void ItemRotation(bool isOpen)
    {
        rect.localEulerAngles = isOpen ? new Vector3(0, 0, 0) : new Vector3(90, 0, 0);
    }

    public void ItemInit()
    {
        item.transform.SetParent(target.transform);
        item.transform.localPosition = new Vector3(-0.385f, 0.305f, -0.175f);
        item.transform.localRotation = Quaternion.identity;
        
        item.SetActive(false);
    }

    public void OnEnable()
    {
        isPicked = false;
    }
    
    public void PickUp(bool canSfx)
    {
        if (isPicked)
            return;

        isPicked = true;
        _prefabInfo.SetInfo();
        hatbar.CheckEmpty(gameObject, canSfx);
        gameObject.SetActive(false);
    }
}
