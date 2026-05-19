using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class MinimapManager : MonoBehaviour
{
    [Header("미니맵 설정")]
    public Camera minimapCamera;
    public RectTransform iconContainer;
    public float minimapSize = 200f;

    [Header("아이콘 프리팹")]
    public GameObject playerIconPrefab;
    public GameObject monsterIconPrefab;

    private Transform playerTransform;
    private int monsterLayer;

    private Dictionary<Transform, RectTransform> monsterIcons
        = new Dictionary<Transform, RectTransform>();

    private RectTransform playerIcon;

    void Start()
    {
        monsterLayer = LayerMask.NameToLayer("Monster");

        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
            playerIcon = Instantiate(playerIconPrefab, iconContainer)
                .GetComponent<RectTransform>();
        }
    }

    void Update()
    {
        RefreshMonsterIcons();
        UpdateIconPositions();
    }

    private void RefreshMonsterIcons()
    {
        GameObject[] allObjects = GameObject.FindObjectsByType<GameObject>(
            FindObjectsSortMode.None);

        List<Transform> activeMonsters = new List<Transform>();

        foreach (GameObject obj in allObjects)
        {
            if (obj.layer == monsterLayer && obj.activeInHierarchy)
                activeMonsters.Add(obj.transform);
        }

        foreach (Transform monster in activeMonsters)
        {
            if (!monsterIcons.ContainsKey(monster))
            {
                RectTransform icon = Instantiate(monsterIconPrefab, iconContainer)
                    .GetComponent<RectTransform>();
                monsterIcons.Add(monster, icon);
            }
        }

        List<Transform> deadMonsters = new List<Transform>();

        foreach (var pair in monsterIcons)
        {
            if (pair.Key == null || !pair.Key.gameObject.activeInHierarchy)
                deadMonsters.Add(pair.Key);
        }

        foreach (Transform dead in deadMonsters)
        {
            if (monsterIcons[dead] != null)
                Destroy(monsterIcons[dead].gameObject);
            monsterIcons.Remove(dead);
        }
    }

    private void UpdateIconPositions()
    {
        if (playerTransform != null && playerIcon != null)
        {
            bool visible;
            playerIcon.anchoredPosition = WorldToMinimapPosition(playerTransform.position, out visible);
            playerIcon.gameObject.SetActive(visible);
        }

        foreach (var pair in monsterIcons)
        {
            if (pair.Key != null && pair.Value != null)
            {
                bool visible;
                pair.Value.anchoredPosition = WorldToMinimapPosition(pair.Key.position, out visible);
                pair.Value.gameObject.SetActive(visible);
            }
        }
    }

    private Vector2 WorldToMinimapPosition(Vector3 worldPos, out bool isVisible)
    {
        Vector3 viewportPos = minimapCamera.WorldToViewportPoint(worldPos);

        isVisible = viewportPos.x >= 0f && viewportPos.x <= 1f &&
                    viewportPos.y >= 0f && viewportPos.y <= 1f;

        float x = (viewportPos.x - 0.5f) * minimapSize;
        float y = (viewportPos.y - 0.5f) * minimapSize;

        return new Vector2(x, y);
    }
}