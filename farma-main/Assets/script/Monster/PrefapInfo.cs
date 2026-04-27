using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Serialization;

public class PrefapInfo : MonoBehaviour
{
    public string _id;
    private string _name;
    public int _attack;
    public float _hp;
    public float _speed;
    public string _type;
    public int _price;
    public string _tileId;
    private void Awake()
    {
        
    }

    private IEnumerator Start()
    {
        while (GameManager.Instance == null ||
               GameManager.Instance.AllStats == null ||
               !GameManager.Instance.AllStats.ContainsKey(_id))
        {
            yield return null;
        }

        SetInfo();
    }

    void SetInfo()
    {
            _name = GameManager.Instance.AllStats[_id].name;
            _attack = GameManager.Instance.AllStats[_id].attack;
            _hp = GameManager.Instance.AllStats[_id].hp;
            _speed = GameManager.Instance.AllStats[_id].speed;
            _type = GameManager.Instance.AllStats[_id].type;
            _price = GameManager.Instance.AllStats[_id].price;
        _tileId = GameManager.Instance.AllStats[_id].tileId;
    }
}