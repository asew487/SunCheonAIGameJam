using UnityEngine;
using System.Collections.Generic;
using System;

public class ObjectSpawner : MonoBehaviour
{
    [System.Serializable]
    public struct TieredPrefab
    {
        public GameObject prefab; // 등급별 프리팹
        public float probability; // 기본 출현 확률 (0~1) - 이제 사용되지 않음 (영역별 하드코딩 비율 사용)
    }

    [Header("Spawn Settings")]
    public TieredPrefab[] tieredPrefabs; // 등급별 프리팹과 확률 배열
    public Transform mapTransform; // 맵의 Transform (중앙 위치)
    public float minDistance = 10f; // 오브젝트 간 최소 거리
    public float mapWidth = 1000f; // 맵 가로 범위
    public float mapHeight = 1000f; // 맵 세로 범위
    [SerializeField, Range(1, 100)] private int spawnCount = 10; // Inspector에서 설정할 오브젝트 수
    public int maxAttempts = 30; // 최대 시도 횟수 (Halton 시도 제한)
    public float upperRegionRatio = 0.5f; // 상단 영역 비율 (예: 상단 50%)
    public float middleAreaHeight;

    private Dictionary<Vector2, GameObject> spawnedObjects = new Dictionary<Vector2, GameObject>(); // 위치와 오브젝트 매핑
    private System.Random rng; // 전역 RNG
    private int mapStage;

    void Awake()
    {
        NormalizeProbabilities(); // 확률 정규화
        rng = new System.Random(); // RNG 초기화
    }

    void Start()
    {
        if (mapTransform == null)
        {
            Debug.LogError("Map Transform is not assigned!");
            return;
        }
        //GenerateMap(); // 주석 유지
    }

    void NormalizeProbabilities()
    {
        float total = 0f;
        foreach (var tier in tieredPrefabs)
            total += tier.probability;

        if (Mathf.Abs(total - 1f) > 0.001f)
        {
            Debug.LogWarning("Probabilities don't sum to 1. Normalizing...");
            for (int i = 0; i < tieredPrefabs.Length; i++)
            {
                TieredPrefab tier = tieredPrefabs[i];
                tier.probability /= total;
                tieredPrefabs[i] = tier;
            }
        }
    }

    public void GenerateMap(Transform mapTransform, int stage)
    {
        spawnedObjects.Clear(); // [추가] 매 호출 시 이전 맵 데이터 지움

        this.mapTransform = mapTransform; // 필드 할당 (OnDrawGizmos용)
        mapStage = stage;

        // 맵 중앙(position)을 기준으로 범위 설정
        float startX = mapTransform.position.x - mapWidth / 2f;
        float startY = mapTransform.position.y - mapHeight / 2f;
        float endX = mapTransform.position.x + mapWidth / 2f;
        float endY = mapTransform.position.y + mapHeight / 2f;

        // 디버깅: 생성 범위 출력
        Debug.Log($"Map range: x={startX}~{endX}, y={startY}~{endY}");

        // 상단과 하단 영역 높이 계산
        float boundaryY = (startY + mapHeight * upperRegionRatio) - 0.1f;
        float lowerHeight = mapHeight * upperRegionRatio;
        float upperHeight = mapHeight * (1f - upperRegionRatio);

        // 상단과 하단 스폰 개수 설정 (균등 분배, 홀수일 경우 상단에 하나 더)
        int upperSpawnCount = spawnCount / 2;
        int lowerSpawnCount = spawnCount - upperSpawnCount;

        // 상단 포인트 생성 (upper area: boundaryY ~ endY)
        List<Vector2> upperPoints = GeneratePoints(startX, boundaryY + (middleAreaHeight / 2), endX, endY, mapWidth, upperHeight, upperSpawnCount);

        // 하단 포인트 생성 (lower area: startY ~ boundaryY)
        List<Vector2> lowerPoints = GeneratePoints(startX, startY, endX, boundaryY - (middleAreaHeight / 2), mapWidth, lowerHeight, lowerSpawnCount);

        // 상단/하단 비율 계산 및 Tier 할당
        SpawnWithRatio(upperPoints, true, startY, endY); // 상단
        SpawnWithRatio(lowerPoints, false, startY, endY); // 하단

        Debug.Log($"Total spawned objects: {spawnedObjects.Count}");
    }

    // Halton Sequence를 사용한 포인트 생성 메서드 (특정 영역에 대해)
    private List<Vector2> GeneratePoints(float startX, float startY, float endX, float endY, float width, float height, int targetCount)
    {
        List<Vector2> points = new List<Vector2>();
        int offset = rng.Next(1000); // 랜덤 offset으로 패턴 변형
        int attempts = 0;
        int index = 1 + offset;

        while (points.Count < targetCount && attempts < targetCount * maxAttempts)
        {
            float u = HaltonSequence(index, 2); // X: base 2
            float v = HaltonSequence(index, 3); // Y: base 3
            Vector2 point = new Vector2(startX + u * width, startY + v * height);

            // 범위 내 확인 (필요 없지만 안전하게)
            if (point.x >= startX && point.x < endX && point.y >= startY && point.y < endY)
            {
                bool overlaps = false;
                foreach (Vector2 existing in spawnedObjects.Keys)
                {
                    if (Vector2.Distance(point, existing) < minDistance)
                    {
                        overlaps = true;
                        break;
                    }
                }

                if (!overlaps)
                {
                    points.Add(point);
                    spawnedObjects.Add(point, null); // 자리 예약 (실제 스폰은 나중에, overlaps 체크용)
                }
            }

            index++;
            attempts++;
        }

        return points;
    }

    // 비율적 Tier 할당 및 스폰 메서드
    private void SpawnWithRatio(List<Vector2> groupPoints, bool isUpper, float startY, float endY)
    {
        if (groupPoints.Count == 0) return;

        float[] probs = null;

        switch (mapStage)
        {
            case 0:
                probs = isUpper
            ? new float[] { 0.6f, 0.4f, 0f, 0f, 0f } // 상단
            : new float[] { 0.5f, 0.4f, 0.1f, 0f, 0f }; // 하단
                break;
            case 1:
                probs = isUpper
            ? new float[] { 0, 0.6f, 0.4f, 0f, 0f } // 상단
            : new float[] { 0, 0.5f, 0.4f, 0.1f, 0f }; // 하단
                break;
            case 2:
                probs = isUpper
            ? new float[] { 0, 0, 0.6f, 0.4f, 0f } // 상단
            : new float[] { 0, 0, 0.5f, 0.4f, 0.1f }; // 하단
                break;
            case 3:
                probs = isUpper
            ? new float[] { 0, 0, 0.5f, 0.4f, 0.1f } // 상단
            : new float[] { 0, 0, 0.5f, 0.4f, 0.1f }; // 하단
                break;
        }


        // Tier 수량 계산
        int[] tierCounts = new int[probs.Length];
        for (int i = 0; i < probs.Length; i++)
        {
            tierCounts[i] = Mathf.RoundToInt(probs[i] * groupPoints.Count);
        }

        // 합계 조정 (오차 최소화)
        int total = 0;
        for (int i = 0; i < tierCounts.Length; i++) total += tierCounts[i];
        while (total != groupPoints.Count)
        {
            if (total < groupPoints.Count)
            {
                // 가장 큰 prob Tier에 +1
                int maxIdx = 0;
                for (int i = 1; i < probs.Length; i++)
                    if (probs[i] > probs[maxIdx]) maxIdx = i;
                tierCounts[maxIdx]++;
                total++;
            }
            else if (total > groupPoints.Count)
            {
                // 가장 작은 prob Tier에 -1 (0 이상 유지)
                int minIdx = 0;
                for (int i = 1; i < probs.Length; i++)
                    if (probs[i] < probs[minIdx]) minIdx = i;
                if (tierCounts[minIdx] > 0)
                {
                    tierCounts[minIdx]--;
                    total--;
                }
            }
        }

        // points 셔플 (랜덤 위치 할당)
        Shuffle(groupPoints);

        // Tier 할당 및 스폰
        int pos = 0;
        for (int tier = 0; tier < tierCounts.Length; tier++)
        {
            for (int c = 0; c < tierCounts[tier]; c++)
            {
                Vector2 point = groupPoints[pos];
                GameObject prefab = tieredPrefabs[tier].prefab;
                Vector3 spawnPos = new Vector3(point.x, point.y, 0);
                GameObject obj = Instantiate(prefab, spawnPos, Quaternion.identity);
                spawnedObjects[point] = obj; // 실제 오브젝트 할당 (예약된 자리)
                int tierIndex = tier + 1;
                Debug.Log($"Spawned Tier {tierIndex} at {spawnPos}");
                pos++;
            }
        }
    }

    // Fisher-Yates Shuffle (랜덤성 유지)
    private void Shuffle(List<Vector2> list)
    {
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            Vector2 value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }

    private float HaltonSequence(int index, int baseNum)
    {
        float res = 0f;
        float f = 1f / baseNum;
        int i = index;
        while (i > 0)
        {
            res += f * (i % baseNum);
            i = Mathf.FloorToInt(i / (float)baseNum);
            f /= baseNum;
        }
        return res;
    }

    void OnDrawGizmos()
    {
        if (mapTransform == null) return;

        // 맵 경계 시각화
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(mapTransform.position, new Vector3(mapWidth, mapHeight, 0));

        // 상단/하단 경계선
        Gizmos.color = Color.green;
        float boundaryY = mapTransform.position.y - mapHeight / 2f + mapHeight * upperRegionRatio;
        Gizmos.DrawLine(
            new Vector3(mapTransform.position.x - mapWidth / 2f, boundaryY - (middleAreaHeight / 2), 0),
            new Vector3(mapTransform.position.x + mapWidth / 2f, boundaryY - (middleAreaHeight / 2), 0));
        Gizmos.DrawLine(
            new Vector3(mapTransform.position.x - mapWidth / 2f, boundaryY + (middleAreaHeight / 2), 0),
            new Vector3(mapTransform.position.x + mapWidth / 2f, boundaryY + (middleAreaHeight / 2), 0));

        // 오브젝트 위치 시각화
        Gizmos.color = Color.red;
        foreach (Vector2 pos in spawnedObjects.Keys)
            Gizmos.DrawWireSphere(new Vector3(pos.x, pos.y, 0), 0.5f);
    }
}