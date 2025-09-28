using Jo1;
using UnityEngine;

public class GameManagers : Singleton<GameManagers>
{
    float gameTime;
    float breathTime;
    bool isCrain = false;
    public bool IsCrain => isCrain;
    private int kcal = 0;
    private bool isDrown = false;

    public PreyData capturedPreyData = null;
    public bool isGamePaused = false;
    public bool isGameOver = false;
    public float cooldownTime = 0f;
    public int Kcal
    {
        get { return kcal; }
        set
        {
            kcal = value;
            UIManager.Instance.UpdateKcalText();
        }
    }
    protected override void OnAwake()
    {

    }

    void Start()
    {
        Kcal = Crain.Instance.birdData.kcal;
        InitBreathTime();
        BGM[] bGMs = { BGM.BGM2_InGame, BGM.BGM3_InGame };
        SoundManager.Instance.PlayRndBgm(bGMs, true);
    }

    public void InitBreathTime()
    {
        breathTime = Crain.Instance.birdData.maxStamina * (1 + UpgradeView.Instance.StaminaUpgradeAmount * 0.15f);
    }

    void Update()
    {
        cooldownTime -= Mathf.Clamp(Time.deltaTime, 0, float.MaxValue);
        if (TutorialManager.Instance.isTutorial || isGameOver) return;

        if (isCrain && breathTime > 0)
            breathTime -= Time.deltaTime;

        if (isCrain && !isDrown && breathTime <= 0)
        {
            isDrown = true;
            Grap.Instance.BreathOut();
            if (capturedPreyData != null)
            {
                capturedPreyData = null;
            }
            SoundManager.Instance.PlaySFX(SFX.SFX7_Choking);
        }

        UIManager.Instance.UpdateBreathBar(breathTime / (Crain.Instance.birdData.maxStamina * (1 + UpgradeView.Instance.StaminaUpgradeAmount * 0.15f)));

        if (!isCrain && cooldownTime <= 0 && !UIManager.Instance.IsUIPopup() && Input.GetKeyDown(KeyCode.Space))
        {
            cooldownTime = 0.7f;
            Kcal = Mathf.Max(0, Kcal - Mathf.Max(50, (int)(Kcal * 0.05f))); //5% 차감
            CrainAnimator.Instance.HeadDownAnimation();
            Invoke(nameof(CrainStart), 0.55f);
            Invoke(nameof(SoundEnter), 0.3f);
        }

        if (breathTime <= 5f)
        {
            VignetteEffect(true);
            UIManager.Instance.UpdateBreathBarColor(Color.red);
        }
        else
        {
            UIManager.Instance.UpdateBreathBarColor(Color.white);
        }
    }

    [ContextMenu("CrainStart")]
    public void CrainStart()
    {
        isCrain = true;
        Crain.Instance.ChangeToCrain();
        UIManager.Instance.ShowMeter();
        CameraManager.Instance.SetFollowOffsetY(0f);
    }

    void SoundEnter()
    {
        SoundManager.Instance.PlaySFX(SFX.SFX6_Enter);
    }

    public void CrainEnd()
    {
        isCrain = false;
        Grap.Instance.ResetClawPositions();
        Crain.Instance.Init();
        UIManager.Instance.HideMeter();
        breathTime = Crain.Instance.birdData.maxStamina * (1 + UpgradeView.Instance.StaminaUpgradeAmount * 0.15f);

        Invoke(nameof(ShowPreyData), 0.6f);
        cooldownTime = 0.7f;
        CameraManager.Instance.SetFollowOffsetY(5.5f);
        VignetteEffect(false);
        if (capturedPreyData)
        {
            CrainAnimator.Instance.HeadUpAnimation();
        }

        isDrown = false;
    }

    void ShowPreyData()
    {
        if (capturedPreyData != null)
        {
            UIManager.Instance.ShowPreyData(capturedPreyData);
        }

        if (kcal < 50)
        {
            UIManager.Instance.ShowGameOverUI();
            isGameOver = true;
        }
    }

    public float GetBreathTime()
    {
        return breathTime;
    }

    bool isVignette = false;
    void VignetteEffect(bool on)
    {
        if (on)
        {
            if (!isVignette)
            {
                isVignette = true;
                SoundManager.Instance.PlaySFX(SFX.SFX5_Warning);
                CameraManager.Instance.VignetteIn(1);
            }
        }
        else
        {
            if (isVignette)
            {
                isVignette = false;
                CameraManager.Instance.VignetteOut(1);
            }
        }
    }
}
