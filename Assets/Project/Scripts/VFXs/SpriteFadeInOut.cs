using UnityEngine;
using System.Collections;

public class SpriteFadeInOut : MonoBehaviour
{
    [Header("Fade Settings")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float fadeInDuration = 1f;
    [SerializeField] private float fadeOutDuration = 1f;
    [SerializeField] private float stayDuration = 2f;
    [SerializeField] private bool autoStart = true;
    [SerializeField] private bool loop = false;
    
    private Color originalColor;
    private Coroutine fadeCoroutine;
    
    void Start()
    {
        // SpriteRenderer가 없으면 자동으로 가져오기
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
            
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
            
            if (autoStart)
                StartFadeInOut();
        }
        else
        {
            Debug.LogWarning("SpriteRenderer not found!");
        }
    }

    public void StartFadeInOut()
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);
            
        fadeCoroutine = StartCoroutine(FadeInOutCoroutine());
    }
    
    [ContextMenu("Start Fade In")]
    public void StartFadeIn()
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(FadeInCoroutine());
    }
    
    [ContextMenu("Start Fade Out")]
    public void StartFadeOut()
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(FadeOutCoroutine());
    }
    
    public void StopFade()
    {
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
            fadeCoroutine = null;
        }
    }
    
    IEnumerator FadeInOutCoroutine()
    {
        do
        {
            // Fade In
            yield return FadeInCoroutine();
            
            // Stay visible
            if (stayDuration > 0)
                yield return new WaitForSeconds(stayDuration);
            
            // Fade Out
            yield return FadeOutCoroutine();
            
        } while (loop);
    }
    
    IEnumerator FadeInCoroutine()
    {
        float elapsedTime = 0f;
        Color startColor = spriteRenderer.color;
        Color targetColor = new Color(originalColor.r, originalColor.g, originalColor.b, originalColor.a);
        
        while (elapsedTime < fadeInDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, targetColor.a, elapsedTime / fadeInDuration);
            spriteRenderer.color = new Color(targetColor.r, targetColor.g, targetColor.b, alpha);
            yield return null;
        }
        
        spriteRenderer.color = targetColor;
    }
    
    IEnumerator FadeOutCoroutine()
    {
        float elapsedTime = 0f;
        Color startColor = spriteRenderer.color;
        Color targetColor = new Color(originalColor.r, originalColor.g, originalColor.b, 0f);
        
        while (elapsedTime < fadeOutDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(startColor.a, 0f, elapsedTime / fadeOutDuration);
            spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            yield return null;
        }
        
        spriteRenderer.color = targetColor;
    }
    
    public void SetAlpha(float alpha)
    {
        if (spriteRenderer != null)
        {
            Color color = spriteRenderer.color;
            color.a = Mathf.Clamp01(alpha);
            spriteRenderer.color = color;
        }
    }
    
    public void ResetColor()
    {
        if (spriteRenderer != null)
            spriteRenderer.color = originalColor;
    }
}
