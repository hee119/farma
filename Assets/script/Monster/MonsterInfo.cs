using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class MonsterInfo : MonoBehaviour
{
    public int id;
    private string _name;
    private int _atk;
    private int _hp;
    [HideInInspector] public float _speed;

    private void OnEnable()
    {
        if (MonsterCSV.Instance.isLoaded)
            SetInfo();
        else
        MonsterCSV.Instance.OnDataLoaded += SetInfo;
    }

    void SetInfo()
    {
        name = MonsterCSV.Instance.data[id]._name;
        _atk = MonsterCSV.Instance.data[id]._atk;
        _hp = MonsterCSV.Instance.data[id]._hp;
        _speed = MonsterCSV.Instance.data[id]._speed;
    }

}