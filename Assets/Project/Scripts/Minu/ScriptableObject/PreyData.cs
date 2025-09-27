using MyBox;
using System;
using UnityEngine;

[CreateAssetMenu(fileName = "PreyData", menuName = "Scriptable Objects/PreyData")]
public class PreyData : ScriptableObject
{
    [OverrideLabel("해양생물 이름")]
    public string preyName;
    [TextArea(2, 5), OverrideLabel("해양생물 설명")]
    public string preyDescription;
    [OverrideLabel("해양생물 포획 이미지")]
    public Sprite capturedSprite;
    [Min(0f), OverrideLabel("해양생물 칼로리")]
    public float preyCalorie;
    [Min(0f), OverrideLabel("해양생물 무게")]
    public float preyWeight;
    [OverrideLabel("해양생물 티어")]
    public ETier tier;
}
