using UnityEngine;
using System.Collections.Generic;
public class PlayerInventory : MonoBehaviour
{
    [Header("내 가방")]
    public List<ItemData> myItems = new List<ItemData>();

    public void AddItem(ItemData newItem)
    {
        myItems.Add(newItem);
        Debug.Log($"[{newItem.itemName}을(를) 획득했습니다! (현재 가방 속 아이템: {myItems.Count}개");
    }
}
