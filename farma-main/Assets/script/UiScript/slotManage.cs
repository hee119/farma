using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
public class slotManage : MonoBehaviour
{
    public bool isEmpty {get;set;} = true;
    public GameObject slotOutLine { get; set; }
    public bool isSelected { get; set; }

    private void Awake()
    {
        if(slotOutLine == null)
        slotOutLine = gameObject.transform.GetChild(0).gameObject;
        isSelected = false;
    }
}
