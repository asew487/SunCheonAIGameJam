using UnityEngine;

[CreateAssetMenu(fileName = "PreyData", menuName = "Scriptable Objects/PreyData")]
public class PreyData : ScriptableObject
{
    [Header(" --- 해양생물 이름, 설명 -----")]
    public string preyName;
    [TextArea(2, 5)]
    public string preyDescription;

    [Header(" ----- 실루엣, 포획 스프라이트")]
    public Sprite silhouetteSprite;
    public Sprite capturedSprite;

    [Header(" ----- 칼로리, 무게 -----")]
    [Min(0f)] public float preyCalorie;
    [Min(0f)] public float preyWeight;

    // + 해양 생물 티어 int ? Enum?
}
