using UnityEngine;
using UnityEngine.UI;

public class SettingView : MonoBehaviour
{
    [Header(" ----- Setting UI -----")]
    [SerializeField] private Slider masterVolume;
    [SerializeField] private Slider bgmVolume;
    [SerializeField] private Slider sfxVolume;
    [SerializeField] private GameObject settingPanel;
    private bool isOn;

    void Start()
    {
        SoundManager.Instance.PlayBgm(BGM.BGM1_Main, true);
        masterVolume.SetValueWithoutNotify(SoundManager.Instance.MasterSoundVolume);
        bgmVolume.SetValueWithoutNotify(SoundManager.Instance.BGMSoundVolume);
        sfxVolume.SetValueWithoutNotify(SoundManager.Instance.SFXSoundVolume);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            isOn = !isOn;
            settingPanel.SetActive(isOn);
        }
    }

    public void HandleMasterVolume()
    {
        SoundManager.Instance.MasterSoundVolume = masterVolume.value;
    }

    public void HandleBgmVolume()
    {
        SoundManager.Instance.BGMSoundVolume = bgmVolume.value;
    }

    public void HandleSfxVolume()
    {
        SoundManager.Instance.SFXSoundVolume = sfxVolume.value;
    }

    public void OnClickQuitBtn()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; 
#else
    Application.Quit(); // ����� ���� ���� ����
#endif
    }
}
