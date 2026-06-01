using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "CustomRuleTile", menuName = "Tiles/CustomRuleTile")]
public class CustomRuleTile : RuleTile
{
    public bool isGrass; // 농사 가능한 타일인지 여부
}