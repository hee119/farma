using UnityEngine;

[System.Serializable]
public class SaveData : MonoBehaviour
{
    public string playerName;
    public int level;
    public float hp;
    public Vector3 position;

    public SaveData(string _name, int _level, float _hp, Vector3 _pos)
    {
        playerName = _name;
        level = _level;
        hp = _hp;
        position = _pos;
    }
}
