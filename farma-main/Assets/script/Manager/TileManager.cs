using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
public class TileManager : MonoBehaviour
{
    public static TileManager instance;
    public Tilemap tilemap;
    private Vector3 worldPos;
    private Vector3Int cellPos;
    private CustomRuleTile ruleTile;
    public GameObject outLintGameObject;
    private PlayerHatbar playerHatbar;
    private Camera camera;
    private Dictionary<CustomTile.TileState, float>  growthTimes = new Dictionary<CustomTile.TileState, float>();// 식물 자라는 시간
    public List<Tile> farmTilesList = new List<Tile>(); // 딕셔너리에 키와 값 넣기위해 사용
    private Dictionary<string, Tile>  farmTiles = new Dictionary<string, Tile>();// 농사 관련 타일
    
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
        playerHatbar = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerHatbar>();
        camera = Camera.main;

        growthTimes[CustomTile.TileState.isPlanted] = 10f;
        growthTimes[CustomTile.TileState.isStep1] = 10f;
        growthTimes[CustomTile.TileState.isStep2] = 10f;

        foreach (var value in farmTilesList)
        {
            farmTiles[value.name] = value;
        }
        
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
            tilemap.SetTile(cellPos, farmTiles["farmland"]);
    }
}
