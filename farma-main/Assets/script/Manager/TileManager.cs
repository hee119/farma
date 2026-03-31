using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.Networking;

public class FarmTileState
{
    public GameObject farmTileGameObject;
    public CropState farmTileCropState;
    public FarmTileState(GameObject tileObject, CropState cropState)
    {
        farmTileGameObject = tileObject;
        farmTileCropState = cropState;
    }
}
public class TileManager : MonoBehaviour
{
    public string AllTileURL = "https://docs.google.com/spreadsheets/d/e/2PACX-1vSL_ni1aOFRJwT-lRGCWimgHqyonVPM_3YwIo2_td1NXhho97Tyw72TRupnTOB44bYBVLn1uRVKhVAQ/pub?gid=0&single=true&output=csv";
    public string csvText;
    public static TileManager instance;
    public Tilemap tilemap;
    private Vector3 worldPos;
    private Vector3Int cellPos;
    private CustomRuleTile ruleTile;
    public GameObject outLintGameObject;
    private PlayerHatbar playerHatbar;
    private Camera camera;
    public List<GameObject> farmTileList = new();
    private Dictionary<string, FarmTileState>  farmTiles = new Dictionary<string, FarmTileState>();// 농사 관련 타일

    struct TileData
    {
        public string id { get; }
        public string name { get; }
        public TileData(string _id, string _name)
        {
            id = _id;
            name = _name;
        }
    }
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(gameObject);
        }
        for (int i = 0; i < farmTileList.Count; i++)
        {
            farmTiles.Add(farmTileList[i].name, new FarmTileState(farmTileList[i], farmTileList[i].GetComponent<CropState>()));
        }
        playerHatbar = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerHatbar>();
        camera = Camera.main;
        
        outLintGameObject.SetActive(false);
    }
    private void Update()
    {
        // 마우스 위치가져와서 타일 좌표로 변환
        worldPos = camera.ScreenToWorldPoint(Input.mousePosition);
        cellPos = tilemap.WorldToCell(worldPos);
        
        TileHover();
        
        if (Input.GetMouseButton(1))
            TileClick();
        
        

    }

    public void TileHover()
    {
        Debug.Log(playerHatbar.curentItmeManager);
        ruleTile = tilemap.GetTile<CustomRuleTile>(cellPos);
        
        if(!outLintGameObject.activeSelf && playerHatbar.curentItmeManager != null && playerHatbar.curentItmeManager.type != ItemManager.Type.WEAPON && playerHatbar.curentItmeManager.type != ItemManager.Type.NONE)
            outLintGameObject.SetActive(true);

        else if (playerHatbar.curentItmeManager != null && (playerHatbar.curentItmeManager.type == ItemManager.Type.WEAPON || playerHatbar.curentItmeManager.type == ItemManager.Type.NONE) && outLintGameObject.activeSelf)
            outLintGameObject.SetActive(false);
        outLintGameObject.transform.position = new Vector3(cellPos.x + 0.5f, 0, cellPos.y - 0.5f);
    }

    public void TileClick()
    {
        if (ruleTile != null && ruleTile.isGrass == true && playerHatbar.curentItmeManager != null && playerHatbar.curentItmeManager.type == ItemManager.Type.TOOL)
            ObjectPooling.Instance.SetTilePos(farmTiles["farmland"].farmTileCropState._id, cellPos);
    }

    IEnumerator LoadCSV()
    {
        UnityWebRequest www = UnityWebRequest.Get(AllTileURL);
        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(www.error);
        }
        else
        {
            csvText = www.downloadHandler.text;
        }
        SetTileInfo(csvText);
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
            
        }
    }
}
