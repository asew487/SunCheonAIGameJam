using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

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
        // UI가 마우스를 차단하고 있는지 확인
        if (IsPointerOverUIElement())
        {
            return; // UI가 위에 있으면 클릭 무시
        }
        
        // 마우스 월드 포지션 계산
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;
        
        // BoxCollider2D 범위 내에 마우스가 있는지 확인
        if (boxCollider.bounds.Contains(mouseWorldPos))
        {
            OnClick();
        }
    }
    
    bool IsPointerOverUIElement()
    {
        // EventSystem이 없으면 false 반환
        if (EventSystem.current == null)
            return false;
            
        // 마우스 포인터 데이터 생성
        PointerEventData eventData = new PointerEventData(EventSystem.current);
        eventData.position = Input.mousePosition;
        
        // UI 요소 감지
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);
        
        return results.Count > 0;
    }
    
    void OnClick()
    {
        UIManager.Instance.SetActiveUpgradeView(true);
    }
    
    // OnMouseDown 이벤트를 사용하는 대안 방법 (Collider2D가 있을 때 작동)
    void OnMouseDown()
    {
        // UI 차단 확인 후 실행
        if (!IsPointerOverUIElement())
        {
            OnClick();
        }
    }
}
