using UnityEngine;

public class Grap : MonoBehaviour
{
    [Header("Grap Settings")]
    public Transform leftClaw;
    public Transform rightClaw;
    public float closeSpeed = 90f; // 회전 속도 (degree/second)
    public float maxCloseAngle = 30f; // 최대 닫힘 각도
    
    private float leftClawInitialRotation;
    private float rightClawInitialRotation;
    private bool isClosing = false;
    private bool leftClawBlocked = false; // 왼쪽 부리 충돌 차단
    private bool rightClawBlocked = false; // 오른쪽 부리 충돌 차단
    
    void Start()
    {
        // 초기 부리 회전값 저장
        if (leftClaw != null)
        {
            leftClawInitialRotation = leftClaw.localRotation.eulerAngles.z;
            // 왼쪽 부리에 충돌 감지 컴포넌트 추가
            ClawCollisionDetector leftDetector = leftClaw.GetComponent<ClawCollisionDetector>();
            if (leftDetector == null)
            {
                leftDetector = leftClaw.gameObject.AddComponent<ClawCollisionDetector>();
            }
            leftDetector.Initialize(this, true);
        }
        if (rightClaw != null)
        {
            rightClawInitialRotation = rightClaw.localRotation.eulerAngles.z;
            // 오른쪽 부리에 충돌 감지 컴포넌트 추가
            ClawCollisionDetector rightDetector = rightClaw.GetComponent<ClawCollisionDetector>();
            if (rightDetector == null)
            {
                rightDetector = rightClaw.gameObject.AddComponent<ClawCollisionDetector>();
            }
            rightDetector.Initialize(this, false);
        }
    }

    void Update()
    {
        // 스페이스바 입력 처리
        if (Input.GetKey(KeyCode.Space))
        {
            isClosing = true;
        }
        else
        {
            isClosing = false;
            // 부리 원래 위치로 복원
            ResetClawPositions();
        }
        
        // 부리 닫기
        if (isClosing)
        {
            CloseClaws();
        }
    }
    
    void CloseClaws()
    {
        if (leftClaw != null && rightClaw != null)
        {
            // 현재 로컬 회전값 기준으로 목표 각도 계산
            float leftCurrentAngle = leftClaw.localRotation.eulerAngles.z;
            float rightCurrentAngle = rightClaw.localRotation.eulerAngles.z;
            
            float leftTargetAngle = leftClawInitialRotation + maxCloseAngle;
            float rightTargetAngle = rightClawInitialRotation - maxCloseAngle;
            
            // 왼쪽 부리 회전 (차단되지 않은 경우)
            if (!leftClawBlocked)
            {
                float leftNewAngle = Mathf.MoveTowardsAngle(leftCurrentAngle, leftTargetAngle, closeSpeed * Time.deltaTime);
                leftClaw.localRotation = Quaternion.Euler(0, 0, leftNewAngle);
            }
            
            // 오른쪽 부리 회전 (차단되지 않은 경우)
            if (!rightClawBlocked)
            {
                float rightNewAngle = Mathf.MoveTowardsAngle(rightCurrentAngle, rightTargetAngle, closeSpeed * Time.deltaTime);
                rightClaw.localRotation = Quaternion.Euler(0, 0, rightNewAngle);
            }
        }
    }
    
    void ResetClawPositions()
    {
        if (leftClaw != null && rightClaw != null)
        {
            // 스페이스바를 떼면 차단 해제
            leftClawBlocked = false;
            rightClawBlocked = false;
            
            // 현재 로컬 회전값 기준으로 초기값으로 복원
            float leftCurrentAngle = leftClaw.localRotation.eulerAngles.z;
            float rightCurrentAngle = rightClaw.localRotation.eulerAngles.z;
            
            float leftNewAngle = Mathf.MoveTowardsAngle(leftCurrentAngle, leftClawInitialRotation, closeSpeed * Time.deltaTime);
            float rightNewAngle = Mathf.MoveTowardsAngle(rightCurrentAngle, rightClawInitialRotation, closeSpeed * Time.deltaTime);
            
            leftClaw.localRotation = Quaternion.Euler(0, 0, leftNewAngle);
            rightClaw.localRotation = Quaternion.Euler(0, 0, rightNewAngle);
        }
    }

    public void OnClawCollision(bool isLeftClaw, Collider2D other)
    {
        if (isClosing)
        {
            // 해당 부리 차단
            if (isLeftClaw)
                leftClawBlocked = true;
            else
                rightClawBlocked = true;

            Rigidbody2D targetRb = other.GetComponent<Rigidbody2D>();
            if (targetRb != null && targetRb.isKinematic)
            {
                targetRb.isKinematic = false;
                targetRb.bodyType = RigidbodyType2D.Dynamic;
            }
        }
    }
}

// 부리별 충돌 감지를 위한 컴포넌트
public class ClawCollisionDetector : MonoBehaviour
{
    private Grap grapController;
    private bool isLeftClaw;
    
    public void Initialize(Grap controller, bool leftClaw)
    {
        grapController = controller;
        isLeftClaw = leftClaw;
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (grapController != null)
        {
            grapController.OnClawCollision(isLeftClaw, other);
        }
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (grapController != null)
        {
            grapController.OnClawCollision(isLeftClaw, collision.collider);
        }
    }
}