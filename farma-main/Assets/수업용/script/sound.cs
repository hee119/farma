using UnityEngine;
using System.Collections;

public class TerrainLayerCheck : MonoBehaviour
{
    [Header("세팅")]
    public PlayerController playerController;
    public AudioSource audioSource;
    public float footStepInterval = 0.4f;

    [Header("현재 상태 (디버그용)")]
    [SerializeField] string layerName;
    private float timer;

    private void Awake()
    {
        // 시작 시 현재 씬의 터레인 레이어 구성 확인
        Terrain terrain = Terrain.activeTerrain;
        if (terrain != null)
        {
            TerrainData data = terrain.terrainData;
            for (int i = 0; i < data.terrainLayers.Length; i++)
            {
                Debug.Log($"[Terrain Info] 인덱스 {i}: {data.terrainLayers[i].name}");
            }
        }
        else
        {
            Debug.LogError("씬에 활성화된 Terrain이 없습니다!");
        }
    }

    private void Start()
    {
        StartCoroutine(FootstepRoutine());
    }

    private void Update()
    {
        // 0.2초마다 바닥 재질 검사 (성능 최적화)
        timer += Time.deltaTime;
        if (timer >= 0.2f)
        {
            timer = 0f;
            CheckTerrain();
        }
    }

    void CheckTerrain()
    {
        // 플레이어 발 위치에서 아래로 레이캐스트
        // transform.position이 발바닥이라면 Vector3.up * 0.1f를 더해 살짝 위에서 쏘는 것이 정확합니다.
        if (Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, out RaycastHit hit, 2f))
        {
            Terrain terrain = hit.collider.GetComponent<Terrain>();

            if (terrain == null) return;

            TerrainData data = terrain.terrainData;
            Vector3 pos = hit.point - terrain.transform.position;

            // 월드 좌표를 알파맵 좌표(0~1)로 변환 후 텍스처 해상도 곱하기
            int x = Mathf.Clamp((int)((pos.x / data.size.x) * data.alphamapWidth), 0, data.alphamapWidth - 1);
            int z = Mathf.Clamp((int)((pos.z / data.size.z) * data.alphamapHeight), 0, data.alphamapHeight - 1);

            // 해당 위치의 알파맵 데이터 추출 (1x1 픽셀)
            float[,,] alpha = data.GetAlphamaps(x, z, 1, 1);

            int index = 0;
            float maxWeight = 0;

            // 가장 가중치가 높은(가장 많이 칠해진) 레이어 인덱스 찾기
            for (int i = 0; i < alpha.GetLength(2); i++)
            {
                if (alpha[0, 0, i] > maxWeight)
                {
                    maxWeight = alpha[0, 0, i];
                    index = i;
                }
            }

            // 레이어 이름 가져오기 및 소문자 변환
            layerName = data.terrainLayers[index].name.ToLower();
        }
    }

    private IEnumerator FootstepRoutine()
    {
        while (true)
        {
            // 플레이어가 이동 중일 때만 소리 재생
            if (playerController.hasInput && playerController.isGrounded)
            {
                float currentInterval = footStepInterval;
                float volume = 0.3f;

                if (playerController.isRunning)
                {
                    currentInterval = 0.3f; // 뛰기용 간격
                    volume = 0.7f;         // 뛰기용 볼륨
                }
                else
                {
                    currentInterval = 0.5f; // 걷기용 간격
                    volume = 0.3f;         // 걷기용 볼륨
                }

                // 사운드 매니저 호출 (layerName에 "stone", "dirt", "grass" 등이 포함됨)
                if (FootSoundManager.Instance != null)
                {
                    FootSoundManager.Instance.soundPlay(audioSource, layerName, volume);
                }

                yield return new WaitForSeconds(currentInterval);
            }
            else
            {
                yield return null; // 이동 중이 아니면 프레임 대기
            }
        }
    }
}