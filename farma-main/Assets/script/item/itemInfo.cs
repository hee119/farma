using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using System;

public class ItemInfo : MonoBehaviour
{

    public string _id;
    public string _name { get; private set; }
    public int _attack { get; private set; }
    public float _speed { get; private set; }
    public float _hp { get; private set; }
    void Awake()
    {
        GameManager.Instance.GetData += ItemSet;

    }

    void ItemSet()
    {
        _name = GameManager.Instance.AllStats[_id].name;
        _attack = GameManager.Instance.AllStats[_id].attack;
        _speed = GameManager.Instance.AllStats[_id].speed;
        _hp = GameManager.Instance.AllStats[_id].hp;
    }

    
}