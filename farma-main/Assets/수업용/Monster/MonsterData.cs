using UnityEngine;

[CreateAssetMenu(fileName = "NewMonsterData", menuName = "GameData/MonsterData")]

public class MonsterData : ScriptableObject
{
    [Header("기본 스탯")] public string monsterName;
    public int maxHp;
    public float moveSpeed;
    public int dropExp;

    [Header("시각 효과")] 
    public Color monsterColor;
}