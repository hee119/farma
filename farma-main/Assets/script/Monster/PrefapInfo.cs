using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Serialization;

public class PrefapInfo : MonoBehaviour
{
    public string _id;
    private string _name;
    [FormerlySerializedAs("_damage")] public int _attack;
    public float _hp;
    public float _speed;
    public string _type;
    public int _price;
    public string _tileId;
    public float _durability;
    public string _cropId;
    private void Awake()
    {
        SetInfo();
    }

    void SetInfo()
    {
        if (GameManager.Instance.AllStats.ContainsKey(_id))
        {
            _name = GameManager.Instance.AllStats[_id].name;
            _attack = GameManager.Instance.AllStats[_id].attack;
            _hp = GameManager.Instance.AllStats[_id].hp;
            _speed = GameManager.Instance.AllStats[_id].speed;
            _type = GameManager.Instance.AllStats[_id].type;
            _price = GameManager.Instance.AllStats[_id].price;
            _tileId = GameManager.Instance.AllStats[_id].tileId;
            _durability = GameManager.Instance.AllStats[_id].durability;
            _cropId = GameManager.Instance.AllStats[_id].cropId;
        }
    }
}