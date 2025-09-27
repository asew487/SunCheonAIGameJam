using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainUI : MonoBehaviour
{
    [SerializeField] Button startBtn;
    [SerializeField] Button settingBtn;
    [SerializeField] Button exitGameBtn;
    [SerializeField] float fadeTime;

    private FadeController fadeCtrl;

    void Start()
    {
        fadeCtrl = FindAnyObjectByType<FadeController>();
        startBtn.onClick.AddListener(StartGame);
        settingBtn.onClick.AddListener(SettingBtn);
        exitGameBtn.onClick.AddListener(ExitGame);
    }

    void Update()
    {
        
    }

    public void StartGame()
    {
        StartCoroutine(LoadScene());
    }

    public void SettingBtn()
    {

    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private IEnumerator LoadScene()
    {
        fadeCtrl.StartFadeOut(fadeTime);

        yield return new WaitForSeconds(fadeTime);

        SceneManager.LoadScene("Main");

        yield break;
    }
}
