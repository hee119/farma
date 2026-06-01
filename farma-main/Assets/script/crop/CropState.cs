using System.Collections;
using UnityEngine;
using System.Collections.Generic;
public class CropState : MonoBehaviour
{
    [SerializeField] string id;
    public string Id { get => id; set => id = value; }
    [SerializeField] List<Sprite> step = new();
    SpriteRenderer cropSr;
    Coroutine nextStepCoroutine;
    public int currentStep { get; private set; } = 0;
    public string name;
    public float isStep1Time;
    public float isStep2Time;
    public float isStep3Time;
    public float canHarvestTime;
    public float[] harvestTime;
    public float currentTime;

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
        Id = id;
    }

    private void Start()
    {
        Init();
    }

    public void Init(string newId = null)
    {
        if (nextStepCoroutine != null)
        {
            StopCoroutine(nextStepCoroutine);
            nextStepCoroutine = null;
        }

        if (newId != null)
        {
            Id = newId;
        }

        step.Clear();
        foreach (ImageData data in TileImageManager.Instance.imageData)
        {
            if (data.id == Id)
            {
                foreach (Sprite s in data.sprite)
                {
                    step.Add(s);
                }
                break;
            }
        }

        if (Id != "FarmLand")
        {
            name = TileManager.Instance.farmTiles[Id].farmTileTileData.name;
            isStep1Time = TileManager.Instance.farmTiles[Id].farmTileTileData.isStep1Time;
            isStep2Time = TileManager.Instance.farmTiles[Id].farmTileTileData.isStep2Time;
            isStep3Time = TileManager.Instance.farmTiles[Id].farmTileTileData.isStep3Time;
            canHarvestTime = TileManager.Instance.farmTiles[Id].farmTileTileData.canHarvestTime;
            harvestTime = new float[] { isStep1Time, isStep2Time, isStep3Time, canHarvestTime };
            nextStepCoroutine = StartCoroutine(NextStep());
        }

        currentStep = 0;
        currentTime = 0;
        
        cropSr.sprite = step[0];

    }

    public IEnumerator NextStep()
    {
        while (currentStep < harvestTime.Length)
        {
            Debug.Log(harvestTime.Length);
            while (currentTime < harvestTime[currentStep])
            {
                currentTime += Time.deltaTime;
                yield return null;
            }
            currentStep += 1;
            currentTime = 0;
            cropSr.sprite = step[currentStep];
            Debug.Log(currentStep);
        }

        currentStep = (int)CropStep.canHarvest;
    }
}