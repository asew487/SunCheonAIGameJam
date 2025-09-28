using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public struct TierWeight
{
    public ETier tier;
    [Range(0f, 1f)] public float weight;
}

public class ObjectSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public PreyTierListData preyTierList;   // ★ 티어별 버킷 SO
    public TierWeight[] tierWeights;        // ★ 티어 확률표

    public Transform spawnContainer;
    public Transform mapTransform;
    public Vector2 mapOffset = Vector2.zero; // ★ 맵 오프셋
    public float minDistance = 10f;
    public float mapWidth = 1000f;
    public float mapHeight = 1000f;
    [SerializeField, Range(1, 500)] int spawnCount = 30;
    public int maxAttempts = 30;

    // 내부
    readonly Dictionary<Vector2, GameObject> spawnedObjects = new();
    readonly Dictionary<ETier, List<GameObject>> tierBuckets = new();
    HashSet<ETier> activeTiers;
    System.Random rng;

    void Awake()
    {
        rng = new System.Random();
        if (!mapTransform) mapTransform = transform;

        BuildActiveTiers();
        BuildTierBuckets();     // SO에서 바로 가져옴 (컴포넌트 검사 없음)
        NormalizeTierWeights();
    }

    void Start() => GenerateMap(mapTransform);

    void BuildActiveTiers()
    {
        activeTiers = new HashSet<ETier>();
        foreach (var tw in tierWeights)
            if (tw.weight > 0f) activeTiers.Add(tw.tier);

        if (activeTiers.Count == 0)
            Debug.LogWarning("[Spawner] 활성 티어가 없습니다 (weight>0).");
    }

    void BuildTierBuckets()
    {
        tierBuckets.Clear();
        if (!preyTierList || preyTierList.buckets == null)
        {
            Debug.LogError("[Spawner] PreyTierListData가 비어있습니다.");
            return;
        }

        // 활성 티어만 버킷 구성
        foreach (var tw in tierWeights)
        {
            if (tw.weight <= 0f) continue;
            var list = preyTierList.GetPrefabs(tw.tier) ?? new List<GameObject>();
            tierBuckets[tw.tier] = list;

            if (list.Count == 0)
                Debug.LogWarning($"[Spawner] 티어 {tw.tier} 버킷이 비었습니다 (weight>0).");
        }
    }

    void NormalizeTierWeights()
    {
        float sum = 0f;
        foreach (var tw in tierWeights) sum += Mathf.Max(0f, tw.weight);
        if (sum <= 1e-6f)
        {
            Debug.LogWarning("[Spawner] tierWeights 합 0 → 균등분포로 조정");
            int n = Mathf.Max(1, tierWeights.Length);
            for (int i = 0; i < tierWeights.Length; i++)
            {
                var t = tierWeights[i]; t.weight = 1f / n; tierWeights[i] = t;
            }
            return;
        }
        for (int i = 0; i < tierWeights.Length; i++)
        {
            var t = tierWeights[i];
            t.weight = Mathf.Max(0f, t.weight) / sum;
            tierWeights[i] = t;
        }
    }

    public void GenerateMap(Transform mapTr)
    {
        spawnedObjects.Clear();

        // 맵 오프셋 적용
        Vector3 mapCenter = mapTr.position + (Vector3)mapOffset;
        float sx = mapCenter.x - mapWidth * 0.5f;
        float sy = mapCenter.y - mapHeight * 0.5f;
        float ex = mapCenter.x + mapWidth * 0.5f;
        float ey = mapCenter.y + mapHeight * 0.5f;

        var points = GeneratePoints(sx, sy, ex, ey, mapWidth, mapHeight, spawnCount);
        SpawnByTier(points);

        Debug.Log($"[Spawner] Spawned: {spawnedObjects.Count}/{spawnCount}");
    }

    List<Vector2> GeneratePoints(float sx, float sy, float ex, float ey, float width, float height, int targetCount)
    {
        var pts = new List<Vector2>();
        int offset = rng.Next(1000), attempts = 0, idx = 1 + offset;

        while (pts.Count < targetCount && attempts < targetCount * maxAttempts)
        {
            float u = HaltonSequence(idx, 2), v = HaltonSequence(idx, 3);
            Vector2 p = new(sx + u * width, sy + v * height);

            if (p.x >= sx && p.x < ex && p.y >= sy && p.y < ey)
            {
                bool overlap = false;
                foreach (var exist in spawnedObjects.Keys)
                    if (Vector2.Distance(p, exist) < minDistance) { overlap = true; break; }

                if (!overlap) { pts.Add(p); spawnedObjects.Add(p, null); }
            }
            idx++; attempts++;
        }
        return pts;
    }

    void SpawnByTier(List<Vector2> points)
    {
        if (points == null || points.Count == 0) return;

        // 수량 배분
        int n = points.Count;
        var counts = new Dictionary<ETier, int>();
        foreach (var tw in tierWeights)
            if (tw.weight > 0f) counts[tw.tier] = Mathf.RoundToInt(tw.weight * n);

        // 합 보정
        int total = 0; foreach (var v in counts.Values) total += v;
        while (total != n)
        {
            if (total < n)
            {
                // 가장 큰 weight에 +1
                int best = 0; float bw = -1f;
                for (int i = 0; i < tierWeights.Length; i++)
                    if (tierWeights[i].weight > bw) { bw = tierWeights[i].weight; best = i; }
                var t = tierWeights[best].tier;
                if (activeTiers.Contains(t)) { counts[t] = counts.GetValueOrDefault(t) + 1; total++; } else break;
            }
            else
            {
                // 가장 작은 weight에서 -1
                int worst = 0; float ww = 1e9f;
                for (int i = 0; i < tierWeights.Length; i++)
                    if (tierWeights[i].weight < ww) { ww = tierWeights[i].weight; worst = i; }
                var t = tierWeights[worst].tier;
                if (activeTiers.Contains(t) && counts.TryGetValue(t, out var v) && v > 0) { counts[t] = v - 1; total--; }
                else break;
            }
        }

        // 아래→위 정렬 후, 고티어 먼저 채워서 아래쪽에 배치
        points.Sort((a, b) => a.y.CompareTo(b.y));

        int pos = 0;
        for (int i = tierWeights.Length - 1; i >= 0; i--)  // 역순: 높은 티어 먼저
        {
            var tier = tierWeights[i].tier;
            if (!activeTiers.Contains(tier)) continue;

            int want = counts.TryGetValue(tier, out var cnt) ? cnt : 0;
            if (want <= 0) continue;

            if (!tierBuckets.TryGetValue(tier, out var bucket) || bucket == null || bucket.Count == 0)
            {
                Debug.LogWarning($"[Spawner] 티어 {tier} 버킷 없음/비어있음");
                continue;
            }

            for (int c = 0; c < want && pos < points.Count; c++, pos++)
            {
                var p = points[pos];
                var prefab = bucket[rng.Next(bucket.Count)];
                var obj = Instantiate(prefab, new Vector3(p.x, p.y, 0f), Quaternion.identity, spawnContainer);
                obj.transform.localRotation = Quaternion.Euler(0, 0, rng.Next(360));
                spawnedObjects[p] = obj;
            }
        }
    }

    float HaltonSequence(int index, int baseNum)
    {
        float res = 0f, f = 1f / baseNum; int i = index;
        while (i > 0) { res += f * (i % baseNum); i /= baseNum; f /= baseNum; }
        return res;
    }

    // 스폰 범위 표시
    void OnDrawGizmos()
    {
        Transform mapTr = mapTransform ? mapTransform : transform;
        Vector3 center = mapTr.position + (Vector3)mapOffset; // 오프셋 적용
        Vector3 size = new Vector3(mapWidth, mapHeight, 0f);

        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(center, size);
    }
}

// Dictionary 확장 (없으면 추가)
public static class DictExt
{
    public static V GetValueOrDefault<K, V>(this Dictionary<K, V> d, K key, V def = default) =>
        d.TryGetValue(key, out var v) ? v : def;
}
