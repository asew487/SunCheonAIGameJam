using Jo1;
using UnityEngine;

public class GameManagers : Singleton<GameManagers>
{
    float gameTime;
    float breathTime;
    bool isCrain = false;
    public bool IsCrain => isCrain;
    private int kcal = 0;

    public PreyData capturedPreyData = null;
    public bool isGamePaused = false;
    public bool isGameOver = false;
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
        breathTime = Crain.Instance.birdData.maxStamina * (1 + UpgradeView.Instance.StaminaUpgradeAmount * 0.2f);
    }

    void Update()
    {
        if (isCrain && breathTime > 0)
            breathTime -= Time.deltaTime;

        if (isCrain && breathTime <= 0)
        {
            Grap.Instance.BreathOut();
        }

        UIManager.Instance.UpdateBreathBar(breathTime / Crain.Instance.birdData.maxStamina * (1 + UpgradeView.Instance.StaminaUpgradeAmount * 0.2f));

        if (!isCrain && Input.GetKeyDown(KeyCode.Space))
        {
            Kcal = Mathf.Max(0, Kcal - 100);
            CrainAnimator.Instance.HeadDownAnimation();
            Invoke(nameof(CrainStart), 0.55f);
        }

        if (GetBreathTimePercent() <= 0.3f)
        {
            VignetteEffect(true);
        }
    }

    [ContextMenu("CrainStart")]
    public void CrainStart()
    {
        isCrain = true;
        Crain.Instance.ChangeToCrain();
        UIManager.Instance.ShowMeter();
        CameraManager.Instance.SetConfinement(true);
    }

    public void CrainEnd()
    {
        isCrain = false;
        Grap.Instance.ResetClawPositions();
        Crain.Instance.Init();
        UIManager.Instance.HideMeter();
        breathTime = Crain.Instance.birdData.maxStamina * (1 + UpgradeView.Instance.StaminaUpgradeAmount * 0.2f);

        Invoke(nameof(ShowPreyData), 0.6f);
        CameraManager.Instance.SetConfinement(false);
        VignetteEffect(false);
        CrainAnimator.Instance.HeadUpAnimation();
    }

    void ShowPreyData()
    {
        if (capturedPreyData != null)
        {
            UIManager.Instance.ShowPreyData(capturedPreyData);
        }
    }

    public float GetBreathTimePercent()
    {
        return breathTime / Crain.Instance.birdData.maxStamina * (1 + UpgradeView.Instance.StaminaUpgradeAmount * 0.2f);
    }

    bool isVignette = false;
    void VignetteEffect(bool on)
    {
        if (on)
        {
            if (!isVignette)
            {
                isVignette = true;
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
