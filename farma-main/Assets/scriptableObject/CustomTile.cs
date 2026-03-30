using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "CustomTile", menuName = "Tiles/CustomTile")]
public class CustomTile : Tile
{
    public enum TileState
    {
        None, // 아무 역할 없음
        isWall, // 지나갈수 있는지 없는지 여부
        isFarmland, // 씨앗을 심을수 있는지 여부
        isPlanted, // 씨앗이 심어져있는지 여부
        isStep1, // 식물이 1단계 성장
        isStep2, // 식물이 2단계 성장
        canHarvest // 수확 가능한지 여부

    }


    [SerializeField] private TileState currentState; // 인스펙터에서 변경
    public TileState CurrentState => currentState;
    //get { return currentState; } 와 같은 역할
    
}