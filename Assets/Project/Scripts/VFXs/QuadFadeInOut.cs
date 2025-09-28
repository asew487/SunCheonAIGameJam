using UnityEngine;
using System.Collections;

public class QuadFadeInOut : MonoBehaviour
{
    [Header("Fade Settings")]
    [SerializeField] private Renderer quadRenderer;
    [SerializeField] private float fadeInDuration = 1f;
    [SerializeField] private float fadeOutDuration = 1f;
    [SerializeField] private float stayDuration = 2f;
    [SerializeField] private bool autoStart = true;
    [SerializeField] private bool loop = false;
    
    [Header("Material Settings")]
    [SerializeField] private string colorPropertyName = "_BaseColor";
    
    private Material materialInstance;
    private Color originalColor;
    private Coroutine fadeCoroutine;
    
    void Start()
    {
        // Renderer가 없으면 자동으로 가져오기
        if (quadRenderer == null)
            quadRenderer = GetComponent<Renderer>();
            
        if (quadRenderer != null)
        {
            // Material 인스턴스 생성
            materialInstance = quadRenderer.material;
            
            // URP 셰이더 프로퍼티 자동 감지
            if (materialInstance.HasProperty("_BaseColor"))
                colorPropertyName = "_BaseColor"; // URP/Lit
            else if (materialInstance.HasProperty("_Color"))
                colorPropertyName = "_Color"; // Built-in
            
            originalColor = materialInstance.GetColor(colorPropertyName);
            
            if (autoStart)
                StartFadeInOut();
        }
        else
        {
            Debug.LogWarning("Renderer not found!");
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
        SetAlpha(0f);
        fadeCoroutine = StartCoroutine(FadeInCoroutine());
    }
    
    [ContextMenu("Start Fade Out")]
    public void StartFadeOut()
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);
        SetAlpha(1f);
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
        Color startColor = materialInstance.GetColor(colorPropertyName);
        Color targetColor = new Color(originalColor.r, originalColor.g, originalColor.b, originalColor.a);
        
        while (elapsedTime < fadeInDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, targetColor.a, elapsedTime / fadeInDuration);
            Color currentColor = new Color(targetColor.r, targetColor.g, targetColor.b, alpha);
            materialInstance.SetColor(colorPropertyName, currentColor);
            yield return null;
        }
        
        materialInstance.SetColor(colorPropertyName, targetColor);
    }
    
    IEnumerator FadeOutCoroutine()
    {
        float elapsedTime = 0f;
        Color startColor = materialInstance.GetColor(colorPropertyName);
        Color targetColor = new Color(originalColor.r, originalColor.g, originalColor.b, 0f);
        
        while (elapsedTime < fadeOutDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(startColor.a, 0f, elapsedTime / fadeOutDuration);
            Color currentColor = new Color(startColor.r, startColor.g, startColor.b, alpha);
            materialInstance.SetColor(colorPropertyName, currentColor);
            yield return null;
        }
        
        materialInstance.SetColor(colorPropertyName, targetColor);
    }
    
    public void SetAlpha(float alpha)
    {
        if (materialInstance != null)
        {
            Color color = materialInstance.GetColor(colorPropertyName);
            color.a = Mathf.Clamp01(alpha);
            materialInstance.SetColor(colorPropertyName, color);
        }
    }
    
    public void ResetColor()
    {
        if (materialInstance != null)
            materialInstance.SetColor(colorPropertyName, originalColor);
    }
    
    void OnDestroy()
    {
        // Material 인스턴스 정리
        if (materialInstance != null && materialInstance != quadRenderer.sharedMaterial)
        {
            Destroy(materialInstance);
        }
    }
}
