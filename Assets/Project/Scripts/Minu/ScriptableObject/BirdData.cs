using System;
using UnityEngine;

[CreateAssetMenu(fileName = "BirdData", menuName = "Scriptable Objects/BirdData", order = 0)]

[Serializable]
public class BirdData : ScriptableObject
{
    [Header("===== Base Stats (기본 스탯) =====")]
    [Tooltip("최대 들 수 있는 무게. 해양 생물보다 큰 만큼 더 빨리 끌어올림")]
    [Min(0f)] public float power = 10f;

    [Tooltip("좌우 이동 속도")]
    [Min(0f)] public float moveSpeed = 6f;

    [Tooltip("목 늘어나는 속도")]
    [Min(0f)] public float stretchSpeed = 5f;

    [Tooltip("숨참기 시간(초)")]
    [Min(0f)] public float breathTime = 15f;

    [Tooltip("입장/행동에 소모되는 칼로리")]
    [Min(0f)] public float calorie = 0f;

    [Header("===== 업그레이드 정의 =====")]
    public UpgradeStat[] upgradeStats;

    [Serializable]
    public class UpgradeStat
    {
        [Tooltip("이 티어 적용 시 곱해지는 배율(1=변화 없음)")]
        [Min(0f)] public float powerMul = 1f;
        [Min(0f)] public float moveSpeedMul = 1f;
        [Min(0f)] public float stretchSpeedMul = 1f;
        [Min(0f)] public float breathTimeMul = 1f;

        [Tooltip("이 티어에 도달하는 데 필요한 비용/조건")]
        public int cost;
    }

    // 런타임용 스탯 스냅샷 생성
    public BirdStatsRuntime CreateRuntime()
        => BirdStatsRuntime.From(this);
}

// ===== 런타임 스탯(게임 중 수정 가능) =====
[Serializable]
public class BirdStatsRuntime
{
    readonly float basePower, baseMove, baseStretch, baseBreath, baseCal;
    float mulPower = 1f, mulMove = 1f, mulStretch = 1f, mulBreath = 1f;

    public float power => basePower * mulPower;
    public float moveSpeed => baseMove * mulMove;
    public float stretchSpeed => baseStretch * mulStretch;
    public float breathTime => baseBreath * mulBreath;
    public float entryCalorieCost => baseCal;

    public static BirdStatsRuntime From(BirdData so) => new BirdStatsRuntime(so);
    BirdStatsRuntime(BirdData so)
    {
        basePower = so.power;
        baseMove = so.moveSpeed;
        baseStretch = so.stretchSpeed;
        baseBreath = so.breathTime;
        baseCal = so.calorie;
    }

    public void ApplyUpgrade(in BirdData.UpgradeStat stat)
    {
        mulPower *= stat.powerMul;
        mulMove *= stat.moveSpeedMul;
        mulStretch *= stat.stretchSpeedMul;
        mulBreath *= stat.breathTimeMul;
    }
}
