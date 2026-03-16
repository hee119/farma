using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections.Generic;
public class PlayerHatbar : MonoBehaviour
{
    List<GameObject> slot = new List<GameObject>();
    List<slotManage> slotManages = new List<slotManage>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for(int i = 0; i < 9; i++)
        {
            slotManages[i] = slot[i].GetComponent<slotManage>();
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    void OnHatbar(InputValue value)
    {
        int hatValue = value.Get<int>();
        slotManages[hatValue].slotOutLine.GetComponent<Image>().color = new Color(0,0,0,100);
        for (int i = 0; i < 9; i++)
        {
            if(slotManages[i].isSelected == )
        }
    }
}
