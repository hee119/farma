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
