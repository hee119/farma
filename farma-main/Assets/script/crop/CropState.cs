using System.Collections;
using UnityEngine;
using System.Collections.Generic;
public class CropState : MonoBehaviour
{
    [SerializeField] string id;
    public string _id => id;
    [SerializeField] List<Sprite> step = new();
    SpriteRenderer cropSr;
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
        Init();
    }

    void Init()
    {
        name = TileManager.instance.farmTiles[_id].farmTileTileData.name;
        isStep1Time = TileManager.instance.farmTiles[_id].farmTileTileData.isStep1Time;
        isStep2Time = TileManager.instance.farmTiles[_id].farmTileTileData.isStep2Time;
        isStep3Time = TileManager.instance.farmTiles[_id].farmTileTileData.isStep3Time;
        canHarvestTime = TileManager.instance.farmTiles[_id].farmTileTileData.canHarvestTime;
        harvestTime = new float[]{isStep1Time, isStep2Time, isStep3Time, canHarvestTime};
        
        currentStep = 0;
        currentTime = 0;
        cropSr.sprite = step[0];
        if (id != "FarmLand")
        {
            StartCoroutine(NextStep());
        }        
    }

    // 식물 성장 함수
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
