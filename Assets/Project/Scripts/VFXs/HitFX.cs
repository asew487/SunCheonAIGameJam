using System.Collections;
using UnityEngine;

public class HitFX : MonoBehaviour
{
    [Header("Flash Effect Settings")]
    [SerializeField] private float _defaultFlashDuration = 0.2f;
    [SerializeField] private float _risePercentage = 0.3f; // 30% of duration for 0->1
    [SerializeField] private AnimationCurve _flashCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private SpriteRenderer _spriteRenderer;
    private Coroutine _currentFlashCoroutine;
    private static readonly int FlashAmount = Shader.PropertyToID("_FlashAmount");
    private Material material;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        material = _spriteRenderer.sharedMaterial;
    }

    void OnDisable()
    {
        // Reset the flash effect when the object is disabled
        if (material != null)
        {
            material.SetFloat(FlashAmount, 0f);
        }
    }

    /// <summary>
    /// Flash the sprite with default duration
    /// </summary>
    [ContextMenu("Flash with Default Duration")]
    public void Flash()
    {
        Flash(_defaultFlashDuration);
    }

    /// <summary>
    /// Flash the sprite with specified duration
    /// </summary>
    /// <param name="duration">Duration of the flash effect in seconds</param>
    public void Flash(float duration)
    {
        if (gameObject.activeInHierarchy == false)
        {
            return;
        }
        // If there's already a flash coroutine running, stop it
        if (_currentFlashCoroutine != null)
        {
            StopCoroutine(_currentFlashCoroutine);
        }

        // Start a new flash coroutine
        _currentFlashCoroutine = StartCoroutine(FlashCoroutine(duration));
    }

    private IEnumerator FlashCoroutine(float duration)
    {
        float elapsedTime = 0f;
        float riseTime = duration * _risePercentage;
        float fallTime = duration - riseTime;

        // Rise phase (0 to 1)
        while (elapsedTime < riseTime)
        {
            elapsedTime += Time.deltaTime;
            float normalizedTime = Mathf.Clamp01(elapsedTime / riseTime);
            float curvedValue = _flashCurve.Evaluate(normalizedTime);

            // Update material property
            material.SetFloat(FlashAmount, curvedValue);
            
            yield return null;
        }

        // Ensure we reach exactly 1.0 at peak
        material.SetFloat(FlashAmount, 1f);

        // Fall phase (1 to 0)
        elapsedTime = 0f;
        while (elapsedTime < fallTime)
        {
            elapsedTime += Time.deltaTime;
            float normalizedTime = Mathf.Clamp01(elapsedTime / fallTime);
            float curvedValue = _flashCurve.Evaluate(1f - normalizedTime);

            // Update material property
            material.SetFloat(FlashAmount, curvedValue);
            
            yield return null;
        }

        // Ensure we end at exactly 0.0
        material.SetFloat(FlashAmount, 0f);

        _currentFlashCoroutine = null;
    }
}