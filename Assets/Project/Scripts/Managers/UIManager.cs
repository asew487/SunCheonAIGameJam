using Jo1;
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
    }

    public GameObject Meter;
    public TextMeshProUGUI KcalText;
    public Image breathBar;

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
}
