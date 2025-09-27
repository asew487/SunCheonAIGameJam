using System.Collections.Generic;
using Jo1;
using UnityEditor;
using UnityEngine;

public class Grap : Singleton<Grap>
{
    [Header("Grap Settings")]
    public Transform leftClaw;
    public Transform rightClaw;
    public float closeSpeed = 200f; // 회전 속도 (degree/second)
    public float maxCloseAngle = 50f; // 최대 닫힘 각도

    private float leftClawInitialRotation;
    private float rightClawInitialRotation;
    private bool isClosing = false;
    public bool IsClosing => isClosing;
    private bool leftClawBlocked = false; // 왼쪽 부리 충돌 차단
    private bool rightClawBlocked = false; // 오른쪽 부리 충돌 차단
    public bool AllClawBlocked => leftClawBlocked && rightClawBlocked;

    public CircleCollider2D grabCollider;

    protected override void OnAwake()
    {
    }

    void Start()
    {
        // 초기 부리 회전값 저장
        if (leftClaw != null)
        {
            leftClawInitialRotation = leftClaw.localRotation.eulerAngles.z;
        }
        if (rightClaw != null)
        {
            rightClawInitialRotation = rightClaw.localRotation.eulerAngles.z;
        }
    }

    public float cooltimeSpace = 0.9f;
    public float currentCooltimeSpace = 0f;
    void Update()
    {
        if (currentCooltimeSpace > 0f)
            currentCooltimeSpace -= Time.deltaTime;
        // 스페이스바 입력 처리
        if (!isClosing && currentCooltimeSpace <= 0f && Input.GetKeyDown(KeyCode.Space))
        {
            currentCooltimeSpace = cooltimeSpace;
            isClosing = true;
            Catch();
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
                // maxAngle에 도달하면 차단
                if (Mathf.Approximately(leftNewAngle, leftTargetAngle))
                    leftClawBlocked = true;
            }

            // 오른쪽 부리 회전 (차단되지 않은 경우)
            if (!rightClawBlocked)
            {
                float rightNewAngle = Mathf.MoveTowardsAngle(rightCurrentAngle, rightTargetAngle, closeSpeed * Time.deltaTime);
                rightClaw.localRotation = Quaternion.Euler(0, 0, rightNewAngle);
                // maxAngle에 도달하면 차단
                if (Mathf.Approximately(rightNewAngle, rightTargetAngle))
                    rightClawBlocked = true;
            }
        }
    }

    public void ResetClawPositions()
    {
        if (leftClaw != null && rightClaw != null)
        {
            isClosing = false;
            leftClawBlocked = false;
            rightClawBlocked = false;

            leftClaw.localRotation = Quaternion.Euler(0, 0, leftClawInitialRotation);
            rightClaw.localRotation = Quaternion.Euler(0, 0, rightClawInitialRotation);
        }
    }

    void Catch()
    {
        if (grabCollider != null)
        {
            Vector2 center = grabCollider.transform.TransformPoint(grabCollider.offset);
            float radius = grabCollider.radius * Mathf.Abs(grabCollider.transform.lossyScale.x);

            Collider2D[] hitColliders = Physics2D.OverlapCircleAll(center, radius);

            GameManagers.Instance.capturedPreyData = null;
            // hitColliders에 겹치는 오브젝트들이 저장됨
            foreach (var hitCollider in hitColliders)
            {
                // 충돌한 오브젝트가 Prey 컴포넌트를 가지고 있는지 확인
                Prey prey = hitCollider.GetComponent<Prey>();
                if (prey != null)
                {
                    GameManagers.Instance.capturedPreyData = prey.PreyData;
                    // Prey 컴포넌트가 있다면, 해당 오브젝트를 잡음
                    Destroy(prey.gameObject);
                    SoundManager.Instance.PlaySFX(SFX.SFX3_Nyah);
                }
            }
            SoundManager.Instance.PlaySFX(SFX.SFX4_Close);
        }
    }

    public HitFX hitFX;

    public void BreathOut()
    {
        isClosing = true;
        leftClawBlocked = true;
        rightClawBlocked = true;
        if (hitFX != null)
        {
            hitFX.Flash();
        }
    }
}