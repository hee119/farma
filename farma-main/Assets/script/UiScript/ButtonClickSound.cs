using UnityEngine;

public class ButtonClickSound : MonoBehaviour
{
    public string buttonClickSound = "ButtonClick";
    
    public void ButtonClick()
    {
        SFXManager.Instance.Play(buttonClickSound);
    }
}
