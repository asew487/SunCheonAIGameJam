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
        breathTime = Crain.Instance.birdData.maxStamina * Crain.Instance.birdData.staminaUpgradeAmount;
    }

    void Update()
    {
        if (isCrain && breathTime > 0)
            breathTime -= Time.deltaTime;

        if (isCrain && breathTime <= 0)
        {
            Grap.Instance.BreathOut();
        }

        UIManager.Instance.UpdateBreathBar(breathTime / (Crain.Instance.birdData.maxStamina * Crain.Instance.birdData.staminaUpgradeAmount));

        if (!isCrain && Input.GetKeyDown(KeyCode.Space))
        {
            Kcal = Mathf.Max(0, Kcal - 100);
            Invoke(nameof(CrainStart), 0.3f);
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
        breathTime = Crain.Instance.birdData.maxStamina * Crain.Instance.birdData.staminaUpgradeAmount;

        if (capturedPreyData != null)
        {
            UIManager.Instance.ShowPreyData(capturedPreyData);
        }
        CameraManager.Instance.SetConfinement(false);
        VignetteEffect(false);
    }

    public float GetBreathTimePercent()
    {
        return breathTime / (Crain.Instance.birdData.maxStamina * Crain.Instance.birdData.staminaUpgradeAmount);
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
