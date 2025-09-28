using Jo1;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : Singleton<UIManager>
{
    protected override void OnAwake()
    {

    }

    void Start()
    {
        Meter.SetActive(false);
        PreyDataPanel.SetActive(false);
        UpgradeView.SetActive(false);
        gameOverUI.gameObject.SetActive(false);

        if (fade != null)
        {
            fade.StartFadeIn(); // 일단 페이드 인하며 시작
        }
    }

    void Update()
    {
        if (PreyDataPanel.activeSelf && Input.GetKeyDown(KeyCode.Space))
        {
            PreyDataPanel.SetActive(false);
            GameManagers.Instance.cooldownTime = 0.3f;
        }
    }

    public GameObject Meter;
    public TextMeshProUGUI KcalText;
    public Image breathBar;
    public GameObject UpgradeView;

    [Header(" ----- Fade In / Out -----")]
    public FadeController fade;
    public GameObject GameOverPanel;
    public TextMeshProUGUI scoreText;
    public Image birdImage;
    public Sprite hungryBirdSprite;
    public Sprite fullBirdSprite;
    public float fullKcal;

    [Header(" ----- Prey ���� �г� -----")]
    public GameObject PreyDataPanel;
    public TextMeshProUGUI preyTierText;
    public TextMeshProUGUI preyNameText;
    public TextMeshProUGUI preyDescriptionText;
    public TextMeshProUGUI preyCalText;
    public Image preyImage;
    public Image preyGlowEffect;
    public Material[] glowEffectMat;

    // Ƽ�� UI ǥ�ÿ����� ����
    private static readonly Dictionary<ETier, string> tierNames = new()
{
    { ETier.FirstTier,  "<cw>★</cw>" },
    { ETier.SecondTier, "<cw>★★</cw>" },
    { ETier.ThirdTier,  "<cw>★★★</cw>" },
    { ETier.FourthTier, "<cw>★★★★</cw>" },
    { ETier.FifthTier,  "<cw>★★★★★</cw>" }
};

    public void ShowMeter()
    {
        Meter.SetActive(true);
    }

    public void HideMeter()
    {
        Meter.SetActive(false);
    }

    public void UpdateKcalText()
    {
        KcalText.text = GameManagers.Instance.Kcal.ToString() + " Kcal";
    }

    public void UpdateBreathBar(float value)
    {
        breathBar.fillAmount = value;
    }

    public void UpdateBreathBarColor(Color color)
    {
        breathBar.color = color;
    }

    public void ShowPreyData(PreyData data)
    {
        PreyDataPanel.SetActive(true);

        PreyTierToText(data.tier);

        if (data.tier == ETier.FifthTier)
        {
            preyNameText.text = "<ra><cs>" + data.preyName + "</cs></ra>";
        }
        else
        {
            preyNameText.text = "<cj>" + data.preyName + "</cj>";
        }
        preyNameText.GetComponent<CustomRichText>().ShowText(preyNameText.text);
        preyDescriptionText.text = data.preyDescription;
        preyCalText.text = data.preyCalorie.ToString() + " Kcal";
        preyImage.sprite = data.preySprite;
        preyImage.SetNativeSize();
        preyGlowEffect.material = glowEffectMat[(int)data.tier];

        if (data.tier >= ETier.ThirdTier)
        {
            CameraManager.Instance.PlayFanfareEffects();
        }

        GameManagers.Instance.Kcal += data.preyCalorie;
        SoundManager.Instance.PlaySFX(SFX.SFX8_Tada);
    }

    public void PreyTierToText(ETier tier)
    {
        preyTierText.text = tierNames.TryGetValue(tier, out var name) ? name : "-";
        preyTierText.GetComponent<CustomRichText>().ShowText(preyTierText.text);
    }

    public void SetActiveUpgradeView(bool isActive)
    {
        UpgradeView.SetActive(isActive);
    }

    public void ShowGameOverPanel()
    {
        if (GameOverPanel == null) { return; }

        GameOverPanel.SetActive(true);
        float kcal = GameManagers.Instance.Kcal;
        scoreText.text = kcal.ToString();
        birdImage.sprite = kcal >= fullKcal ? fullBirdSprite : hungryBirdSprite;
    }

    public void OnClickMainBtn()
    {
        SceneManager.LoadScene("MainScene");
    }

    public void OnClickRetryBtn()
    {
        int index = SceneManager.GetActiveScene().buildIndex;

        SceneManager.LoadScene(index);
    }

    public bool IsUIPopup()
    {
        return PreyDataPanel.activeSelf || UpgradeView.activeSelf;
    }

    [SerializeField] private GameOverUI gameOverUI;
    public void ShowGameOverUI()
    {
        if (gameOverUI != null)
        {
            gameOverUI.gameObject.SetActive(true);
        }
    }
}
