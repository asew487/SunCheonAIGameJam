using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class TutorialUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI tutorialText;
    [SerializeField] private Image birdProfile;
    [SerializeField] private GameObject twinkleImage;
    [SerializeField] private GameObject happyImage;

    public Image BirdProfile
    {
        get => birdProfile;
        set => birdProfile.sprite = value.sprite;
    }

    public IEnumerator TypeLine(string line, float typingSpeed)
    {
        tutorialText.text = "";
        foreach (char c in line)
        {
            tutorialText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }

        SoundManager.Instance.PlaySFX(SFX.SFX11_BBiyak);
    }

    public Tween BirdProfileDoTween(float duration = 0.3f)
    {
        var rt = birdProfile.rectTransform;
        rt.localRotation = Quaternion.identity;

        var seq = DOTween.Sequence();
        seq.Append(rt.DOScaleX(0f, duration * 0.5f).SetEase(Ease.InQuad))
           .Append(rt.DOScaleX(1f, duration * 0.5f).SetEase(Ease.OutBack, 1.4f))
           .Join(rt.DOPunchRotation(new Vector3(0f, 8f, 0f), 0.25f));
        return seq;
    }

    public void SetEmotion(bool isHappy)
    {
        twinkleImage.SetActive(!isHappy);
        happyImage.SetActive(isHappy);
    }

    public void InActiveEmotion()
    {
        twinkleImage.SetActive(false);
        happyImage.SetActive(false);
    }
}
