using UnityEngine;
using System.Collections.Generic;
public class CropState : MonoBehaviour
{
    [SerializeField] string id;
    public string _id => id;
    [SerializeField] List<Sprite> step = new();
    SpriteRenderer cropSr;
    int currentStep = 0;

    public enum CropStep
    {
        isPlented,
        isStep1,
        isStep2,
        isStep3,
        canHarvest
    }
    private void Awake()
    {
        cropSr = GetComponent<SpriteRenderer>();
    }
    public void NextStep()
    {
        currentStep += 1;
        cropSr.sprite = step[currentStep];
    }
}
