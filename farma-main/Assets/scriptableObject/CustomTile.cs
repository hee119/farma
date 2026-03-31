using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "CustomTile", menuName = "Tiles/CustomTile")]
public class CustomTile : Tile
{
    public string ID {get;}
    public Tile isPlanted { get; }
    public Tile isStep1 { get; }
    public Tile isStep2 { get; }
    public Tile isStep3 { get; }
    public Tile canHarvest { get; }
    public Tile currentTile { get; private set; }
    public enum TileState
    {
        None, // 아무 역할 없음
        isWall, // 지나갈수 있는지 없는지 여부
        isFarmland // 씨앗을 심을수 있는지 여부
    }

    public enum PlantState
    {
        isPlanted, // 씨앗이 심어져있는지 여부
        isStep1, // 식물이 1단계 성장
        isStep2, // 식물이 2단계 성장
        isStep3, // 식물이 3단계 성장
        canHarvest // 수확 가능한지 여부
    }

    public void NextStep()
    {
        if (currentTile == isPlanted)
            currentTile = isStep1;

        else if (currentTile == isStep1)
            currentTile = isStep2;

        else if(currentTile == isStep2)
            currentTile = isStep3;

        else if(currentTile == isStep3)
            currentTile = canHarvest;
    }
}