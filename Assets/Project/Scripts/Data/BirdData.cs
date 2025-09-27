using UnityEngine;

[CreateAssetMenu(fileName = "BirdData", menuName = "Scriptable Objects/BirdData")]
public class BirdData : ScriptableObject
{
    [Header("Bird Information")]
    public int power;
    public float maxStamina;
    public float speed;
    public float kcal;
}
