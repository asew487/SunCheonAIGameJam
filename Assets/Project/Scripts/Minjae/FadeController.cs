using System.Collections;
using UnityEngine;

public class FadeController : MonoBehaviour
{
    [SerializeField] Material material;

    void Start()
    {
        material.SetFloat("_Radius", 1f);
    }

    public void StartFadeIn(float duration)
    {
        StopCoroutine(FadeIn(duration));
        StartCoroutine(FadeIn(duration));
    }

    public void StartFadeOut(float duration)
    {
        StopCoroutine(FadeOut(duration));
        StartCoroutine(FadeOut(duration));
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

        yield break;
    }
}
