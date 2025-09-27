using Jo1;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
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

    }

    public GameObject Meter;
    public TextMeshProUGUI KcalText;
    public Image breathBar;

    [Header(" ----- Prey 정보 패널 -----")]
    public GameObject PreyDataPanel;
    public TextMeshProUGUI preyTierText;
    public TextMeshProUGUI preyNameText;
    public TextMeshProUGUI preyDescriptionText;
    public TextMeshProUGUI preyCalText;
    public Image preyImage;
    public Image preyGlowEffect;
    public Material[] glowEffectMat;

    // 티어 UI 표시용으로 매핑
    private static readonly Dictionary<ETier, string> tierNames = new()
{
    { ETier.FirstTier,  "커먼" },
    { ETier.SecondTier, "레어" },
    { ETier.ThirdTier,  "슈퍼" },
    { ETier.FourthTier, "에픽" },
    { ETier.FifthTier,  "레전더리" }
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
        // UI 내용 표시
        PreyDataPanel.SetActive(true);

        preyNameText.text = data.preyName;
        preyDescriptionText.text = data.preyDescription;
        preyCalText.text = data.preyCalorie.ToString();
        preyImage.sprite = data.capturedSprite;
        preyGlowEffect.material = glowEffectMat[(int)data.tier];
        PreyTierToText(data.tier);

        // 게임에 적용할 것
        GameManagers.Instance.Kcal += data.preyCalorie;
        GameManagers.Instance.capturedPreyData = null;
        // ToDo 움직임 막기, 시간초 안 흐르게 하기
    }

    public void PreyTierToText(ETier tier)
    {
        preyTierText.text = tierNames.TryGetValue(tier, out var name) ? name : "-";
    }
}
