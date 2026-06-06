using UnityEngine;
using UnityEngine.UI;
public class SlotSelecter : MonoBehaviour
{
    public Button[] slotButtons;

    private void Start()
    {
        for (int i = 0; i < slotButtons.Length; i++)
        {
            int index = i; // 중요
            slotButtons[i].onClick.AddListener(() =>
            {
                SelectSlot(index);
            });
        }
    }

    void SelectSlot(int index)
    {
            Debug.Log($"슬롯 선택: {index}"); 
        DataManager.Instance.currentSlot = index;
    }
}
