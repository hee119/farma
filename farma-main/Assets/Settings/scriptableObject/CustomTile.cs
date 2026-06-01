using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "CustomTile", menuName = "Tiles/CustomTile")]
public class CustomTile : Tile
{
    [SerializeField] private TileState currentState;
    public TileState CurrentState => currentState;

    public enum TileState
    {
        None, // 아무 역할 없음
        isWall, // 지나갈수 있는지 없는지 여부
        isFarmland // 씨앗을 심을수 있는지 여부
    }
}