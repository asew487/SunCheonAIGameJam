using UnityEngine;

public enum ETutorialType { Stretch, Cal, Upgrade, Breath, GameOver}
[CreateAssetMenu(fileName = "TutorialData", menuName = "Scriptable Objects/TutorialData")]
public class TutorialData : ScriptableObject
{
    [TextArea] public string[] tutorialText;
    public float typingSpeed = 0.04f;
    public float waitTime = 1f;
    public bool isAutoProceed = false;
    public ETutorialType type;
}
