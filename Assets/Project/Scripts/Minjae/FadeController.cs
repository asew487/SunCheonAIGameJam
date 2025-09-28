using System.Collections;
using UnityEngine;

public class FadeController : MonoBehaviour
{
    [SerializeField] Material material;
    [SerializeField] float fadeDuration = 3f;

    void Start()
    {
        material.SetFloat("_Radius", 1f);
    }

    void OnDestroy()
    {
        material.SetFloat("_Radius", 1f);
    }

    public void StartFadeIn()
    {
        StopCoroutine(FadeIn(fadeDuration));
        StartCoroutine(FadeIn(fadeDuration));
    }

    public void StartFadeOut()
    {
        StopCoroutine(FadeOut(fadeDuration));
        StartCoroutine(FadeOut(fadeDuration));
    }

    public void StartFadeOutScene()
    {
        StartCoroutine(FadeOutScene(fadeDuration));
    }

    private IEnumerator FadeIn(float duration)
    {
        float elapsed = 0f;
        material.SetFloat("_Radius", elapsed);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            material.SetFloat("_Radius", t);
            yield return null;
        }

        yield break;
    }

    private IEnumerator FadeOutScene(float duration)
    {
        float elapsed = duration;
        material.SetFloat("_Radius", elapsed);

        while (elapsed > 0)
        {
            elapsed -= Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            material.SetFloat("_Radius", t);
            yield return null;
        }

        yield break;
    }

    private IEnumerator FadeOut(float duration)
    {
        float elapsed = duration;
        material.SetFloat("_Radius", elapsed);

        while (elapsed > 0)
        {
            elapsed -= Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            material.SetFloat("_Radius", t);
            yield return null;
        }

        if (GameManagers.Instance.isGameOver)
        {
            UIManager.Instance.ShowGameOverPanel();
        }

        yield break;
    }
}
