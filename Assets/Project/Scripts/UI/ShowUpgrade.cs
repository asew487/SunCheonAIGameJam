using UnityEngine;

public class ShowUpgrade : MonoBehaviour
{
    private BoxCollider2D boxCollider;

    void Start()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        if (boxCollider == null)
        {
            Debug.LogError("BoxCollider2D component is missing on this GameObject.");
        }
    }

    void Update()
    {
        // 마우스 클릭 감지
        if (Input.GetMouseButtonDown(0))
        {
            CheckMouseClick();
        }
    }
    
    void CheckMouseClick()
    {
        // 마우스 월드 포지션 계산
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;
        
        // BoxCollider2D 범위 내에 마우스가 있는지 확인
        if (boxCollider.bounds.Contains(mouseWorldPos))
        {
            OnClick();
        }
    }
    
    void OnClick()
    {
        UIManager.Instance.SetActiveUpgradeView(true);
    }
    
    // OnMouseDown 이벤트를 사용하는 대안 방법 (Collider2D가 있을 때 작동)
    void OnMouseDown()
    {
        OnClick();
    }
}
