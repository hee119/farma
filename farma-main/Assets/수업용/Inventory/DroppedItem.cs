using UnityEngine;
using TMPro;
public class DroppedItem : MonoBehaviour
{
    [Header("이 아이템의 정보")]
    public ItemData itemInfo;

    [Header("UI 연결")]
    public TextMeshPro nameText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(itemInfo != null)
        {
            GetComponent<Renderer>().material.SetColor("_BaseColor", itemInfo.itemColor);
            gameObject.name = "Drop_" + itemInfo.itemName;
        }

        if(nameText != null)
        {
            nameText.text = itemInfo.itemName;
            nameText.color = itemInfo.itemColor;
        }
    }

    private void Update()
    {
        if(nameText != null && Camera.main != null)
        {
            nameText.transform.rotation = Camera.main.transform.rotation;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerInventory inventory = other.GetComponent<PlayerInventory>();
            if(inventory != null)
            {
                inventory.AddItem(itemInfo);

                Destroy(gameObject);
            }
        }
    }
}
