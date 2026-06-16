using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.Networking;


public class TileManager : MonoBehaviour
{
    public static TileManager Instance;
    public Tilemap tilemap;
    private Vector3 worldPos;
    private Vector3Int cellPos;
    private CustomRuleTile ruleTile;
    public GameObject outLintGameObject;
    private Camera camera;
    [SerializeField]
    public List<GameObject> farmTileList = new();
    public Dictionary<string, FarmTileState>  farmTiles = new Dictionary<string, FarmTileState>();// 농사 관련 타일
    private Vector3Int lastCellPos = new Vector3Int(-9999, -9999, -9999);
    private CropState targetObj;
    public HomeStats homeStats;
    public PlayerStats playerStats;
    public struct TileInfo
    {
        public string id { get; }
        public string name { get; }
        public float isStep1Time;
        public float isStep2Time;
        public float isStep3Time;
        public float canHarvestTime;
        public TileInfo(string _id, string _name, float _isStep1Time, float _isStep2Time, float _isStep3Time, float _canHarvestTime)
        {
            id = _id;
            name = _name;
            isStep1Time = _isStep1Time;
            isStep2Time = _isStep2Time;
            isStep3Time = _isStep3Time;
            canHarvestTime = _canHarvestTime;
        }
    }
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        
        camera = Camera.main;
        
        outLintGameObject.SetActive(false);

        LoadCsv();
    }

    private void Start()
    {
        PlayerAttack.Instance.playerClickRight += TileClickRight;
        PlayerAttack.Instance.playerClickLeft += TileClickLeft;
    }
    private void Update()
    {
        // 마우스 위치가져와서 타일 좌표로 변환
        worldPos = camera.ScreenToWorldPoint(Input.mousePosition);
        cellPos = tilemap.WorldToCell(worldPos);
        
        TileHover();        
    }

    public void TileHover()
    {
        if (homeStats.homeDead || playerStats.playerDead)
        {
            outLintGameObject.SetActive(false);
            return;
        }
        ruleTile = tilemap.GetTile<CustomRuleTile>(cellPos);
        
        Vector3 center = new Vector3(cellPos.x + 0.5f, 0.5f, cellPos.y - 0.5f);
        Vector3 halfExtents = new Vector3(0.6f, 1f, 0.6f);

        Collider[] buildingHits = Physics.OverlapBox(
            center,
            halfExtents,
            Quaternion.identity,
            LayerMask.GetMask("Building")
        );
        
        Ray ray = camera.ScreenPointToRay(Input.mousePosition);
        
        if (buildingHits.Length > 0)
        {
            outLintGameObject.SetActive(false);
        }
        else if (Physics.Raycast(ray, Mathf.Infinity, LayerMask.GetMask("CropTile")))
        {
            outLintGameObject.SetActive(true);
            outLintGameObject.transform.position = new Vector3(cellPos.x + 0.5f, -0.31f, cellPos.y - 0.5f);
        }
        else
        {
            if (!outLintGameObject.activeSelf && PlayerHatbar.Instance.curentItmeManager != null &&
                PlayerHatbar.Instance.curentItmeManager.type != GameManager.Type.WEAPON &&
                PlayerHatbar.Instance.curentItmeManager.type != GameManager.Type.NONE &&
            PlayerHatbar.Instance.curentItmeManager.type != GameManager.Type.CROP)
                outLintGameObject.SetActive(true);

            else if (PlayerHatbar.Instance.curentItmeManager != null &&
                     (PlayerHatbar.Instance.curentItmeManager.type == GameManager.Type.WEAPON ||
                      PlayerHatbar.Instance.curentItmeManager.type == GameManager.Type.NONE || 
                      PlayerHatbar.Instance.curentItmeManager.type == GameManager.Type.CROP) &&
                     outLintGameObject.activeSelf)
                outLintGameObject.SetActive(false);
            outLintGameObject.transform.position = new Vector3(cellPos.x + 0.5f, -0.31f, cellPos.y - 0.5f);
        }
    }

    public void TileClickLeft()
    {
        StartCoroutine(TileClickCoroutineLeft());
    }

    public void TileClickRight()
    {
        StartCoroutine(TileClickCoroutineRight());
    }
    public IEnumerator TileClickCoroutineRight()
    {
        while (PlayerAttack.Instance.isHoldingRight)
        {
            Ray ray = camera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (ruleTile == null || PlayerHatbar.Instance.curentItmeManager == null) yield break;

            int GrassLayer = 1 << LayerMask.NameToLayer("Grass");
            int FarmTileLayer = 1 << LayerMask.NameToLayer("FarmTile");

            // 건물이 맞는지 확인
            if (!outLintGameObject.activeSelf)
            {
                yield return null;
                continue;
            }

            // 농지(FarmTile)가 있는지 먼저 확인
            if (Physics.Raycast(ray, out hit, Mathf.Infinity, FarmTileLayer))
            {
                targetObj = hit.collider.gameObject.GetComponent<CropState>();

                // 이미 농지를 맞췄으므로 작물을 심는다
                if (PlayerHatbar.Instance.curentItmeManager.type == GameManager.Type.SEED && lastCellPos != cellPos)
                {
                    GetCrop crop = hit.collider.gameObject.GetComponent<GetCrop>();
                    targetObj.Init(PlayerHatbar.Instance.curentItmeManager.tileId);
                    crop.Init();
                    targetObj.gameObject.layer = LayerMask.NameToLayer("CropTile");
                    lastCellPos = cellPos;
                    PlayerHatbar.Instance.curentItmeManager.amount -= 1;
                    PlayerHatbar.Instance.curentItmeManager.UpdateAmount();
                    SFXManager.Instance.Play("Plant");
                }
                Debug.Log(hit.collider.gameObject.name);
                yield return null;
                continue;
            }

            // 위에 아무것도 없을 때만 바닥(Grass) 확인해서 설치
            if (Physics.Raycast(ray, out hit, Mathf.Infinity, GrassLayer))
            {
                if (ruleTile.isGrass && PlayerHatbar.Instance.curentItmeManager.type == GameManager.Type.TOOL && lastCellPos != cellPos)
                {
                    ObjectPooling.Instance.SetTilePos(farmTiles["FarmLand"].farmTileCropState.Id, cellPos);
                    lastCellPos = cellPos;
                    SFXManager.Instance.Play("Plowing");
                    EquipmentManager.Instance.DurabilityControl();
                }
                Debug.Log(hit.collider.gameObject.name);
            }
            yield return null;
        }
        lastCellPos = new Vector3Int(-9999, -9999, -9999);
    }

    public IEnumerator TileClickCoroutineLeft()
    {
        while (PlayerAttack.Instance.isHoldingLeft)
        {
            Ray ray = camera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            int CropTileLayer = 1 << LayerMask.NameToLayer("CropTile");
            // 작물(CropTile)이 있는지 확인
            if (Physics.Raycast(ray, out hit, Mathf.Infinity, CropTileLayer))
            {
                if (lastCellPos != cellPos)
                {
                    // 이미 작물이 심어져 있고 성장한 상태라면 수확
                    GetCrop crop = hit.collider.gameObject.GetComponent<GetCrop>();
                    CropState cropState = crop.GetComponent<CropState>();
                    crop.gameObject.layer = LayerMask.NameToLayer("FarmTile");
                    if (cropState.currentStep == (int)CropState.CropStep.canHarvest)
                    {
                        crop.GetCropUi();
                    }
                    else
                    {
                        crop.GetSeedUi();
                    }

                    cropState.Init("FarmLand");
                    SFXManager.Instance.Play("Harvest");
                    // 설치하자마자 수확하는것 방지
                    lastCellPos = cellPos;
                }
            }
            yield return null;
        }
    }

    void LoadCsv()
    {
        {
            TextAsset csv = Resources.Load<TextAsset>("tileData"); // Resources 폴더에 CSV 넣기
            if (csv == null)
            {
                Debug.LogError("타일 CSV 파일 없음");
                return;
            }
            SetTileInfo(csv.text);
        }
    }

    public void SetTileInfo(string csvText)
    {
        string[] lines = csvText.Split('\n');
        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;

            string[] line = lines[i].Split(',');

            string idString = line[0].Trim().Replace("\r", "").Replace("\ufeff", "").Replace("\"", "");
            string name = line[1].Trim().Replace("\r", "").Replace("\ufeff", "").Replace("\"", "");
            float isStep1Time = float.Parse(line[2].Trim().Replace("\r", "").Replace("\ufeff", "").Replace("\"", ""));
            float isStep2Time = float.Parse(line[3].Trim().Replace("\r", "").Replace("\ufeff", "").Replace("\"", ""));
            float isStep3Time = float.Parse(line[4].Trim().Replace("\r", "").Replace("\ufeff", "").Replace("\"", ""));
            float canHarvestTime = float.Parse(line[5].Trim().Replace("\r", "").Replace("\ufeff", "").Replace("\"", ""));
            
            TileInfo tileInfo = new TileInfo(idString, name, isStep1Time, isStep2Time, isStep3Time, canHarvestTime);
            GameObject tileObj = farmTileList.Find(obj => obj.GetComponent<CropState>().Id == idString);
            CropState cropState = tileObj.GetComponent<CropState>();
            Debug.Log($"CSV id: {idString}, GameObject _id: {cropState.Id}, farmTileList count: {farmTileList.Count}");
            farmTiles.Add(cropState.Id, new FarmTileState(farmTileList[i - 1], cropState, tileInfo));
        }
        foreach(var kvp in farmTiles)
        {
            string key = kvp.Key;
            var tileState = kvp.Value;
            var tileInfo = tileState.farmTileTileData;

            Debug.Log($"farmTiles key: {key}, TileInfo -> " +
                      $"id: {tileInfo.id}, name: {tileInfo.name}, " +
                      $"Step1: {tileInfo.isStep1Time}, Step2: {tileInfo.isStep2Time}, " +
                      $"Step3: {tileInfo.isStep3Time}, Harvest: {tileInfo.canHarvestTime}");
        }
    }
}
public class FarmTileState
{
    public GameObject farmTileGameObject;
    public CropState farmTileCropState;
    public TileManager.TileInfo farmTileTileData;
    public FarmTileState(GameObject tileObject, CropState cropState, TileManager.TileInfo tileData)
    {
        farmTileGameObject = tileObject;
        farmTileCropState = cropState;
        farmTileTileData = tileData;
    }
}