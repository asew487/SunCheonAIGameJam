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

        if(fade != null)
        {
            fade.StartFadeIn(); // 일단 페이드 인하며 시작
        }
    }

    void Update()
    {
        if (PreyDataPanel.activeSelf && Input.GetKeyDown(KeyCode.Space))
        {
            PreyDataPanel.SetActive(false);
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
    { ETier.FirstTier,  "<cw>티어1</cw>" },
    { ETier.SecondTier, "<cw>티어2</cw>" },
    { ETier.ThirdTier,  "<cw>티어3</cw>" },
    { ETier.FourthTier, "<cw>티어4</cw>" },
    { ETier.FifthTier,  "<cw>티어5</cw>" }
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

    public void ShowPreyData(PreyData data)
    {
        // UI ���� ǥ��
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
        preyCalText.text = data.preyCalorie.ToString();
        preyImage.sprite = data.preySprite;
        preyGlowEffect.material = glowEffectMat[(int)data.tier];

        GameManagers.Instance.Kcal += data.preyCalorie;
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
        GameOverPanel.SetActive(true);
        scoreText.text = GameManagers.Instance.Kcal.ToString();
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
}
