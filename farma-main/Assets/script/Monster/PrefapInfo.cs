using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class PrefapInfo : MonoBehaviour
{
    public string _id;
    private string _name;
    private int _attack;
    private float _hp;
    public float _speed;
    public string _type;
    private void Awake()
    {
        GameManager.Instance.GetData +=SetInfo;
    }

    void SetInfo()
    {
        _name = GameManager.Instance.AllStats[_id].name;
        _attack = GameManager.Instance.AllStats[_id].attack;
        _hp = GameManager.Instance.AllStats[_id].hp;
        _speed = GameManager.Instance.AllStats[_id].speed;
        _type = GameManager.Instance.AllStats[_id].type;
    }

}