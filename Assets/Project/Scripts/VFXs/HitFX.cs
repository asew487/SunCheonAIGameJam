using System.Collections;
using UnityEngine;

public class HitFX : MonoBehaviour
{
    [Header("Flash Effect Settings")]
    [SerializeField] private float _defaultFlashDuration = 0.2f;
    [SerializeField] private float _risePercentage = 0.3f; // 30% of duration for 0->1
    [SerializeField] private AnimationCurve _flashCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private SpriteRenderer _spriteRenderer;
    private MaterialPropertyBlock _propertyBlock;
    private Coroutine _currentFlashCoroutine;
    private static readonly int FlashAmount = Shader.PropertyToID("_FlashAmount");

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _propertyBlock = new MaterialPropertyBlock();

        // Initialize flash amount to 0
        _spriteRenderer.SetPropertyBlock(null);
    }

    void OnDisable()
    {
        // Reset flash effect when disabled
        if (_currentFlashCoroutine != null)
        {
            StopCoroutine(_currentFlashCoroutine);
            _currentFlashCoroutine = null;
        }
        _spriteRenderer.SetPropertyBlock(null);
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
            _spriteRenderer.GetPropertyBlock(_propertyBlock);
            _propertyBlock.SetFloat(FlashAmount, curvedValue);
            _spriteRenderer.SetPropertyBlock(_propertyBlock);
            
            yield return null;
        }

        // Ensure we reach exactly 1.0 at peak
        _spriteRenderer.GetPropertyBlock(_propertyBlock);
        _propertyBlock.SetFloat(FlashAmount, 1f);
        _spriteRenderer.SetPropertyBlock(_propertyBlock);

        // Fall phase (1 to 0)
        elapsedTime = 0f;
        while (elapsedTime < fallTime)
        {
            elapsedTime += Time.deltaTime;
            float normalizedTime = Mathf.Clamp01(elapsedTime / fallTime);
            float curvedValue = _flashCurve.Evaluate(1f - normalizedTime);

            // Update material property
            _spriteRenderer.GetPropertyBlock(_propertyBlock);
            _propertyBlock.SetFloat(FlashAmount, curvedValue);
            _spriteRenderer.SetPropertyBlock(_propertyBlock);
            
            yield return null;
        }

        // Ensure we end at exactly 0.0
        _spriteRenderer.SetPropertyBlock(null);

        _currentFlashCoroutine = null;
    }
}