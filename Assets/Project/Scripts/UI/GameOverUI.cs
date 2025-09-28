using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private Image image;
    [SerializeField] private Sprite[] sprites;
    private RectTransform rectTransform;
    private Vector2 initPos;

    void Start()
    {
        rectTransform = image.GetComponent<RectTransform>();
        initPos = rectTransform.anchoredPosition;
    }
    private void OnEnable()
    {
        scoreText.text = $"Kcal : {GameManagers.Instance.Kcal}";
        if (GameManagers.Instance.Kcal >= 50)
        {
            image.sprite = sprites[0];
            SoundManager.Instance.PlaySFX(SFX.SFX16_Win);
        }
        else
        {
            image.sprite = sprites[1];
            SoundManager.Instance.PlaySFX(SFX.SFX17_Fail);
        }

        PlayAnimation();
    }

    void PlayAnimation()
    {
        rectTransform.anchoredPosition = initPos + new Vector2(0f, 1500f);
        DOTween.Sequence()
            .Append(rectTransform.DOAnchorPos(initPos, 1f).SetEase(Ease.OutBack));
    }

    public void Retry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ExitToMain()
    {
        SceneManager.LoadScene(0);
    }
}
