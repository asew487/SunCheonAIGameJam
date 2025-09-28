using UnityEngine;
using System.Collections;

public class ColorFade : MonoBehaviour
{
    [Header("Color Settings")]
    [SerializeField] Color[] colors;
    [SerializeField] SpriteRenderer spriteRenderer;
    
    [Header("Fade Settings")]
    [SerializeField] float fadeDuration = 1f;
    [SerializeField] bool autoStart = true;
    [SerializeField] bool loop = true;
    [SerializeField] float delayBetweenColors = 0.5f;
    
    private int currentColorIndex = 0;
    private Coroutine fadeCoroutine;
    private Color originalColor;
    
    void Start()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
            
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
            
            if (autoStart && colors.Length > 0)
                StartColorFade();
        }
    }

    public void StartColorFade()
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);
            
        fadeCoroutine = StartCoroutine(ColorFadeCoroutine());
    }
    
    public void StopColorFade()
    {
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
            fadeCoroutine = null;
        }
    }
    
    public void FadeToColor(int colorIndex)
    {
        if (colorIndex >= 0 && colorIndex < colors.Length)
        {
            if (fadeCoroutine != null)
                StopCoroutine(fadeCoroutine);
                
            fadeCoroutine = StartCoroutine(FadeToSpecificColor(colors[colorIndex]));
        }
    }
    
    public void FadeToColor(Color targetColor)
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);
            
        fadeCoroutine = StartCoroutine(FadeToSpecificColor(targetColor));
    }
    
    IEnumerator ColorFadeCoroutine()
    {
        do
        {
            for (int i = 0; i < colors.Length; i++)
            {
                currentColorIndex = i;
                yield return FadeToSpecificColor(colors[i]);
                
                if (delayBetweenColors > 0)
                    yield return new WaitForSeconds(delayBetweenColors);
            }
        } while (loop);
    }
    
    IEnumerator FadeToSpecificColor(Color targetColor)
    {
        Color startColor = spriteRenderer.color;
        float elapsedTime = 0f;
        
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / fadeDuration;
            
            // 부드러운 보간을 위한 easing
            t = Mathf.SmoothStep(0f, 1f, t);
            
            spriteRenderer.color = Color.Lerp(startColor, targetColor, t);
            yield return null;
        }
        
        spriteRenderer.color = targetColor;
    }
    
    public void ResetToOriginalColor()
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);
            
        fadeCoroutine = StartCoroutine(FadeToSpecificColor(originalColor));
    }
    
    public void SetFadeDuration(float duration)
    {
        fadeDuration = duration;
    }
}
