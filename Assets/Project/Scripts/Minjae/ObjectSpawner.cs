using UnityEngine;
using System.Collections.Generic;
using System;

public class ObjectSpawner : MonoBehaviour
{
    [System.Serializable]
    public struct TieredPrefab
    {
        public GameObject prefab; // ��޺� ������
        public float probability; // �⺻ ���� Ȯ�� (0~1) - ���� ������ ���� (������ �ϵ��ڵ� ���� ���)
    }

    [Header("Spawn Settings")]
    public TieredPrefab[] tieredPrefabs; // 티어별 프리팹과 확률 배열
    public Transform mapTransform; // 맵의 Transform (중심 위치)
    public float minDistance = 10f; // 오브젝트 간 최소 거리
    public float mapWidth = 1000f; // 맵 전체 너비
    public float mapHeight = 1000f; // 맵 전체 높이
    [SerializeField, Range(1, 100)] private int spawnCount = 10; // Inspector에서 조절할 오브젝트 수
    public int maxAttempts = 30; // 최대 시도 횟수 (Halton 시도 제한)

    private Dictionary<Vector2, GameObject> spawnedObjects = new Dictionary<Vector2, GameObject>(); // ��ġ�� ������Ʈ ����
    private System.Random rng; // ���� RNG

    void Awake()
    {
        NormalizeProbabilities(); // Ȯ�� ����ȭ
        rng = new System.Random(); // RNG �ʱ�ȭ
    }

    void Start()
    {
        mapTransform = this.transform;
        if (mapTransform == null)
        {
            Debug.LogError("Map Transform is not assigned!");
            return;
        }
        GenerateMap(mapTransform);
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

    public void GenerateMap(Transform mapTransform)
    {
        spawnedObjects.Clear(); // 맵 호출 시 기존 맵 오브젝트 제거

        this.mapTransform = mapTransform; // 필드 할당 (OnDrawGizmos용)

        // 맵 중심(position)을 기준으로 범위 계산
        float startX = mapTransform.position.x - mapWidth / 2f;
        float startY = mapTransform.position.y - mapHeight / 2f;
        float endX = mapTransform.position.x + mapWidth / 2f;
        float endY = mapTransform.position.y + mapHeight / 2f;

        // 디버깅: 범위 정보 출력
        Debug.Log($"Map range: x={startX}~{endX}, y={startY}~{endY}");

        // 전체 맵에서 포인트 생성
        List<Vector2> allPoints = GeneratePoints(startX, startY, endX, endY, mapWidth, mapHeight, spawnCount);

        // 전체 영역에서 Tier 할당
        SpawnWithRatio(allPoints, startY, endY);

        Debug.Log($"Total spawned objects: {spawnedObjects.Count}");
    }

    // Halton Sequence�� ����� ����Ʈ ���� �޼��� (Ư�� ������ ����)
    private List<Vector2> GeneratePoints(float startX, float startY, float endX, float endY, float width, float height, int targetCount)
    {
        List<Vector2> points = new List<Vector2>();
        int offset = rng.Next(1000); // ���� offset���� ���� ����
        int attempts = 0;
        int index = 1 + offset;

        while (points.Count < targetCount && attempts < targetCount * maxAttempts)
        {
            float u = HaltonSequence(index, 2); // X: base 2
            float v = HaltonSequence(index, 3); // Y: base 3
            Vector2 point = new Vector2(startX + u * width, startY + v * height);

            // ���� �� Ȯ�� (�ʿ� ������ �����ϰ�)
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
                    spawnedObjects.Add(point, null); // �ڸ� ���� (���� ������ ���߿�, overlaps üũ��)
                }
            }

            index++;
            attempts++;
        }

        return points;
    }

    // 선택된 Tier 할당 및 스폰 메소드
    private void SpawnWithRatio(List<Vector2> groupPoints, float startY, float endY)
    {
        if (groupPoints.Count == 0) return;

        // Tier 개수 계산
        int[] mobCounts = new int[tieredPrefabs.Length];
        for (int i = 0; i < tieredPrefabs.Length; i++)
        {
            mobCounts[i] = Mathf.RoundToInt(tieredPrefabs[i].probability * groupPoints.Count);
        }

        // 총합 보정 (반올림 최소화)
        int total = 0;
        for (int i = 0; i < mobCounts.Length; i++) total += mobCounts[i];
        while (total != groupPoints.Count)
        {
            if (total < groupPoints.Count)
            {
                // 가장 큰 prob Tier에 +1
                int maxIdx = 0;
                for (int i = 1; i < tieredPrefabs.Length; i++)
                    if (tieredPrefabs[i].probability > tieredPrefabs[maxIdx].probability) maxIdx = i;
                mobCounts[maxIdx]++;
                total++;
            }
            else if (total > groupPoints.Count)
            {
                // 가장 작은 prob Tier에 -1 (0 이상 유지)
                int minIdx = 0;
                for (int i = 1; i < tieredPrefabs.Length; i++)
                    if (tieredPrefabs[i].probability < tieredPrefabs[minIdx].probability) minIdx = i;
                if (mobCounts[minIdx] > 0)
                {
                    mobCounts[minIdx]--;
                    total--;
                }
            }
        }

        // Y 좌표 기준으로 정렬 (낮은 Y값부터 - 아래쪽부터)
        groupPoints.Sort((a, b) => a.y.CompareTo(b.y));

        int pos = 0;
        // 인덱스가 클수록 아래쪽(낮은 Y값)에 스폰되도록 역순으로 할당
        for (int tier = tieredPrefabs.Length - 1; tier >= 0; tier--)
        {
            for (int c = 0; c < mobCounts[tier]; c++)
            {
                Vector2 point = groupPoints[pos];
                GameObject prefab = tieredPrefabs[tier].prefab;
                Vector3 spawnPos = new Vector3(point.x, point.y, 0);
                GameObject obj = Instantiate(prefab, spawnPos, Quaternion.identity);
                spawnedObjects[point] = obj;
                obj.transform.SetParent(this.transform);
                pos++;
            }
        }
    }

    // Fisher-Yates Shuffle (������ ����)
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

        // 오브젝트 위치 시각화
        Gizmos.color = Color.red;
        foreach (Vector2 pos in spawnedObjects.Keys)
            Gizmos.DrawWireSphere(new Vector3(pos.x, pos.y, 0), 0.5f);
    }
}