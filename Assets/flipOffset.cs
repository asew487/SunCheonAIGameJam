using UnityEngine;

public class flipOffset : MonoBehaviour
{
    [Header("Target Settings")]
    [SerializeField] private SpriteRenderer targetSpriteRenderer;
    
    [Header("Position Settings")]
    [SerializeField] private Transform normalPosition = null;
    [SerializeField] private Transform flippedPosition = null;
    [SerializeField] private bool useLocalPosition = true;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private bool smoothTransition = true;
    
    private bool lastFlipState = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (targetSpriteRenderer == null)
            targetSpriteRenderer = GetComponent<SpriteRenderer>();
            
        if (targetSpriteRenderer != null)
        {
            lastFlipState = targetSpriteRenderer.flipX;
            SetPositionImmediately();
        }
    }

    // Update is called once per frame
    void Update()
    {
        CheckFlipState();
    }
    
    void CheckFlipState()
    {
        if (targetSpriteRenderer == null) return;
        
        bool currentFlipState = targetSpriteRenderer.flipX;
        
        if (currentFlipState != lastFlipState)
        {
            lastFlipState = currentFlipState;
            MoveToTargetPosition();
        }
    }
    
    void MoveToTargetPosition()
    {
        Vector3 targetPos = lastFlipState ? flippedPosition.position : normalPosition.position;
        
        if (smoothTransition)
        {
            StartCoroutine(SmoothMove(targetPos));
        }
        else
        {
            SetPosition(targetPos);
        }
    }
    
    void SetPositionImmediately()
    {
        Vector3 targetPos = lastFlipState ? flippedPosition.position : normalPosition.position;
        SetPosition(targetPos);
    }
    
    void SetPosition(Vector3 position)
    {
        if (useLocalPosition)
            transform.localPosition = position;
        else
            transform.position = position;
    }
    
    System.Collections.IEnumerator SmoothMove(Vector3 targetPosition)
    {
        Vector3 startPosition = useLocalPosition ? transform.localPosition : transform.position;
        float distance = Vector3.Distance(startPosition, targetPosition);
        float duration = distance / moveSpeed;
        float elapsedTime = 0f;
        
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;
            
            Vector3 currentPos = Vector3.Lerp(startPosition, targetPosition, t);
            SetPosition(currentPos);
            
            yield return null;
        }
        
        SetPosition(targetPosition);
    }
}
