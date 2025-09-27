using UnityEngine;
using UnityEngine.UI;

public class CrainController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private float initialYPosition;
    CompositeCollider2D collider2D;
    SpriteRenderer spriteRenderer;
    public GameObject beak;

    public Sprite[] images = new Sprite[2];
    
    [Header("Sound Settings")]
    private float walkSoundTimer = 0f;
    private const float walkSoundCooltime = 0.7f; // 0.7초 쿨타임

    void Awake()
    {
        collider2D = GetComponent<CompositeCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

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
        if (TutorialManager.Instance.isTutorial) return;

        if (Grap.Instance.IsClosing)
        {
            if (Grap.Instance.AllClawBlocked)
            {
                ResetToPosition();
            }
            else
            {
                rb.linearVelocity = Vector2.zero; // 이동 멈춤
            }
            // 부리가 닫히는 동안 이동 불가
            return;
        }
        collider2D.isTrigger = false;

        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");

        if (moveInput.x > 0)
        {
            transform.localRotation = Quaternion.Euler(0, 180, 0);
        }
        else if (moveInput.x < 0)
        {
            transform.localRotation = Quaternion.Euler(0, 0, 0);
        }

        // Y 좌표 제한 확인
            if (transform.position.y >= initialYPosition && moveInput.y > 0)
            {
                moveInput.y = 0; // 위쪽 이동 차단
            }

        if (!GameManagers.Instance.IsCrain)
        {
            moveInput.y = 0;
        }

        moveSpeed = Crain.Instance.birdData.speed * (1 + UpgradeView.Instance.SpeedUpgradeAmount * 0.1f);
        // Rigidbody2D로 이동
        Vector2 velocity = moveInput.normalized * moveSpeed;
        rb.linearVelocity = velocity;

        // 걸음 사운드 처리
        HandleWalkSound();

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

        if (GameManagers.Instance.GetBreathTimePercent() <= 0.3f)
        {
            spriteRenderer.sprite = images[1];
        }
        else
        {
            spriteRenderer.sprite = images[0];
        }
    }
    
    void HandleWalkSound()
    {
        // 쿨타임 감소
        if (walkSoundTimer > 0)
        {
            walkSoundTimer -= Time.deltaTime;
        }
        
        // X축 움직임만 확인 (Y축 제외)
        bool isWalking = Mathf.Abs(moveInput.x) > 0.1f && Mathf.Abs(rb.linearVelocity.x) > 0.1f && !GameManagers.Instance.IsCrain;
        
        if (isWalking && walkSoundTimer <= 0)
        {
            PlayWalkSound();
            walkSoundTimer = walkSoundCooltime; // 쿨타임 설정
        }
    }
    
    void PlayWalkSound()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySFX(SFX.SFX2_Foot);
        }
    }

    void ResetToPosition()
    {
        Vector3 targetPosition = new Vector3(transform.position.x, initialYPosition, transform.position.z);
        Vector2 direction = (targetPosition - transform.position).normalized;

        float speed = Crain.Instance.birdData.power * (1 + UpgradeView.Instance.PowerUpgradeAmount * 0.2f);
        if (GameManagers.Instance.capturedPreyData != null)
            speed = Mathf.Max(10, speed - GameManagers.Instance.capturedPreyData.preyWeight);

        rb.linearVelocity = direction * speed;

        if (initialYPosition <= transform.position.y)
        {
            transform.position = targetPosition;
            rb.linearVelocity = Vector2.zero;
            Grap.Instance.ResetClawPositions();
            GameManagers.Instance.CrainEnd();
        }

        collider2D.isTrigger = true; // 충돌 비활성화
    }

    public void Hide()
    {
        collider2D.isTrigger = true; // 충돌 비활성화
        spriteRenderer.enabled = false; // 스프라이트 렌더러 비활성화
        beak.SetActive(false); // 부리 비활성화
    }

    public void Show()
    {
        collider2D.isTrigger = false; // 충돌 활성화
        spriteRenderer.enabled = true; // 스프라이트 렌더러 활성화
        beak.SetActive(true); // 부리 활성화
    }
}
