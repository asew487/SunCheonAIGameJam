using System;
using UnityEngine;

[CreateAssetMenu(fileName = "BirdData", menuName = "Scriptable Objects/BirdData")]

public class BirdData : ScriptableObject
{
    [Header("Bird Information")]
    public int power;
    public int maxStamina;
    public float speed;
    public int kcal;

    // [Header("Bird Upgrade")]
    // public int powerUpgradeAmount = 1;
    // public int staminaUpgradeAmount = 1;
    // public float speedUpgradeAmount = 1f;
}
