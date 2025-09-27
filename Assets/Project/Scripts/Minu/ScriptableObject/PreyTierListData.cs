using UnityEngine;
using System;
using System.Collections.Generic;

public enum ETier { FirstTier, SecondTier, ThirdTier, FourthTier, FifthTier }

[Serializable]
public struct TierBucket
{
    public ETier tier;
    public GameObject[] prefabs;   // 이 티어에서만 뽑을 프리팹들
}

[CreateAssetMenu(fileName = "PreyTierListData", menuName = "Scriptable Objects/PreyTierListData")]
public class PreyTierListData : ScriptableObject
{
    [Tooltip("티어별 프리팹 버킷")]
    public TierBucket[] buckets;

    // 빠른 조회용 맵 생성 (원하면 캐시)
    public List<GameObject> GetPrefabs(ETier tier)
    {
        if (buckets == null) return null;
        for (int i = 0; i < buckets.Length; i++)
            if (buckets[i].tier.Equals(tier)) return new List<GameObject>(buckets[i].prefabs);
        return null;
    }
}
