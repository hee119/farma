using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "GameData/ItemData")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public int itemValue;
    public Color itemColor;
    
}
