using Jo1;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeView : Singleton<UpgradeView>
{
    [SerializeField] Button powerUpgradeBtn;
    [SerializeField] Button speedUpgradeBtn;
    [SerializeField] Button staminaUpgradeBtn;

    [SerializeField] TextMeshProUGUI powerUpgradeText;
    [SerializeField] TextMeshProUGUI speedUpgradeText;
    [SerializeField] TextMeshProUGUI staminaUpgradeText;

    [SerializeField] TextMeshProUGUI powerKcalText;
    [SerializeField] TextMeshProUGUI speedKcalText;
    [SerializeField] TextMeshProUGUI staminaKcalText;

    const string kcalSuffix = " Kcal";
    
    [Header("Upgrade Settings")]
    [SerializeField] int powerUpgradeCost = 150;
    [SerializeField] int speedUpgradeCost = 200;
    [SerializeField] int staminaUpgradeCost = 100;
     int curPowerUpgradeCost = 150;
     int curSpeedUpgradeCost = 200;
    int curStaminaUpgradeCost = 100;

    [SerializeField] int powerUpgradeAmount = 1;
    public int PowerUpgradeAmount => powerUpgradeAmount;
    [SerializeField] int speedUpgradeAmount = 1;
    public int SpeedUpgradeAmount => speedUpgradeAmount;
    [SerializeField] int staminaUpgradeAmount = 1;
    public int StaminaUpgradeAmount => staminaUpgradeAmount;

    protected override void OnAwake()
    {
    }

    void Start()
    {
        // 버튼 이벤트 연결
        if (powerUpgradeBtn != null)
            powerUpgradeBtn.onClick.AddListener(PowerUpgrade);
        if (speedUpgradeBtn != null)
            speedUpgradeBtn.onClick.AddListener(SpeedUpgrade);
        if (staminaUpgradeBtn != null)
            staminaUpgradeBtn.onClick.AddListener(DivingUpgrade);
    }

    void Update()
    {
        UpdateButtonStates();
    }

    void UpdateButtonStates()
    {
        // GameManager에서 현재 kcal 확인하여 버튼 활성화/비활성화
        if (GameManagers.Instance != null)
        {
            int currentKcal = GameManagers.Instance.Kcal;

            if (powerUpgradeBtn != null)
                powerUpgradeBtn.interactable = currentKcal >= powerUpgradeCost;
            if (speedUpgradeBtn != null)
                speedUpgradeBtn.interactable = currentKcal >= speedUpgradeCost;
            if (staminaUpgradeBtn != null)
                staminaUpgradeBtn.interactable = currentKcal >= staminaUpgradeCost;
        }

        // 업그레이드 정보 텍스트 업데이트
        if (powerUpgradeText != null)
            powerUpgradeText.text = $"{powerUpgradeAmount} / 30";
        if (speedUpgradeText != null)
            speedUpgradeText.text = $"{speedUpgradeAmount} / 30";
        if (staminaUpgradeText != null)
            staminaUpgradeText.text = $"{staminaUpgradeAmount} / 30";

        if (powerKcalText != null)
            powerKcalText.text = curPowerUpgradeCost.ToString() + kcalSuffix;
        if (speedKcalText != null)
            speedKcalText.text = curSpeedUpgradeCost.ToString() + kcalSuffix;
        if (staminaKcalText != null)
            staminaKcalText.text = curStaminaUpgradeCost.ToString() + kcalSuffix;
    }

    public void PowerUpgrade()
    {
        if (GameManagers.Instance != null && GameManagers.Instance.Kcal >= curPowerUpgradeCost)
        {
            // kcal 소비
            GameManagers.Instance.Kcal -= curPowerUpgradeCost;
            powerUpgradeAmount += 1;

            curPowerUpgradeCost = powerUpgradeCost * powerUpgradeAmount;
        }
    }

    public void SpeedUpgrade()
    {
        if (GameManagers.Instance != null && GameManagers.Instance.Kcal >= curSpeedUpgradeCost)
        {
            // kcal 소비
            GameManagers.Instance.Kcal -= curSpeedUpgradeCost;
            speedUpgradeAmount += 1;

            curSpeedUpgradeCost = speedUpgradeCost * speedUpgradeAmount;
        }
    }

    public void DivingUpgrade()
    {
        if (GameManagers.Instance != null && GameManagers.Instance.Kcal >= curStaminaUpgradeCost)
        {
            // kcal 소비
            GameManagers.Instance.Kcal -= curStaminaUpgradeCost;
            staminaUpgradeAmount += 1;

            curStaminaUpgradeCost = staminaUpgradeCost * staminaUpgradeAmount;
        }
    }
}
