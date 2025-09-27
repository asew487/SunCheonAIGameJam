using System.Collections;
using TMPro;
using UnityEngine;

public class TutorialUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI tutorialText;

    public IEnumerator TypeLine(string line, float typingSpeed)
    {
        tutorialText.text = "";
        foreach (char c in line)
        {
            tutorialText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
    }
}
