using UnityEngine;

[CreateAssetMenu(fileName = "NewMonsterData", menuName = "GameData/MonsterData")]

public class MonsterData : ScriptableObject
{
    [Header("기본 스탯")] public string monsterName;
    public int maxHp;
    public float moveSpeed;
    public int dropExp;

    [Header("전투 스탯")]
    public int attackDamage;
    public float attackCooldown;

    [Header("드롭 아이템 데이터")]
    public GameObject dropItemPrefab;
    public ItemData dropItemData;

    [Header("시각 효과")] 
    public Color monsterColor;
}