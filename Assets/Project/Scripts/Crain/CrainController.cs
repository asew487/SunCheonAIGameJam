using UnityEngine;

public class CrainController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private float initialYPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
        }

        // 초기 Y 좌표 저장
        initialYPosition = transform.position.y;

        // Rigidbody2D 설정
        rb.gravityScale = 0f; // 중력 비활성화
    }

    // Update is called once per frame
    void Update()
    {
        // 입력 받기
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");

        // Y 좌표 제한 확인
        if (transform.position.y >= initialYPosition && moveInput.y > 0)
        {
            moveInput.y = 0; // 위쪽 이동 차단
        }
    }

    void FixedUpdate()
    {
        // Rigidbody2D로 이동
        Vector2 velocity = moveInput.normalized * moveSpeed;
        rb.linearVelocity = velocity;

        // Y 좌표 강제 제한 (추가 안전장치)
        if (transform.position.y > initialYPosition)
        {
            Vector3 clampedPosition = transform.position;
            clampedPosition.y = initialYPosition;
            transform.position = clampedPosition;

            // Y 방향 속도 제거
            if (rb.linearVelocityY > 0)
            {
                rb.linearVelocityY = 0;
            }
        }
    }
}
