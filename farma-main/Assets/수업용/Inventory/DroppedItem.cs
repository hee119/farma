using UnityEngine;

public class DroppedItem : MonoBehaviour
{
    [Header("이 아이템의 정보")]
    public ItemData itemInfo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(itemInfo != null)
        {
            GetComponent<Renderer>().material.SetColor("_BaseColor", itemInfo.itemColor);
            gameObject.name = "Drop_" + itemInfo.itemName;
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
