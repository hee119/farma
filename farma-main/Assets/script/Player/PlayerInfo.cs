using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using System;

public class PlayerInfo : MonoBehaviour
{

    public string _id { get; private set; }
    public string _name { get; private set; }
    public int _attack { get; private set; }
    [HideInInspector] public float _speed;
    public float _hp { get; private set; }
    PlayerMove playerMove;
    void Awake()
    {
        playerMove = GetComponent<PlayerMove>();
        GameManager.Instance.GetData += PlayerSet;

    }

    void PlayerSet()
    {
        _id = GameManager.Instance.AllStats["Player"].id;
        _name = GameManager.Instance.name;
        _attack = GameManager.Instance.AllStats["Player"].attack;
        _speed = GameManager.Instance.AllStats["Player"].speed;
        _hp = GameManager.Instance.AllStats["Player"].hp;
    }

    
}
