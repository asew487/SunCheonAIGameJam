using System;
using UnityEngine;

public class Beak : MonoBehaviour
{
    [Header("회전 세팅")]
    [SerializeField] private float closeSpeed = 180f;   // deg/sec

    public bool IsGrabStart { get; private set; }
    public event Action<Prey> OnHit;

    bool holdAngle;   // 닿은 순간 각도 고정
    float heldZ;      // 고정할 각도(로컬 Z)

    public void StartGrab()
    {
        IsGrabStart = true;
        holdAngle = false;
    }

    public void StopGrab()
    {
        IsGrabStart = false;
        holdAngle = false;
    }

    void Update()
    {
        if (holdAngle)
        {
            // 닿은 각도 유지
            transform.localRotation = Quaternion.Euler(0f, 0f, heldZ);
            return;
        }

        if (IsGrabStart) RotateClose();
    }

    void RotateClose()
    {
        // 계속 0도(완전히 닫힌 상태)로 향하려는 힘
        float cur = Mathf.DeltaAngle(0f, transform.localEulerAngles.z);
        float next = Mathf.MoveTowardsAngle(cur, 0f, closeSpeed * Time.deltaTime);
        transform.localRotation = Quaternion.Euler(0f, 0f, next);
    }

    void OnCollisionEnter2D(Collision2D c)
    {
        if (!IsGrabStart) return;
        if (c.rigidbody && c.rigidbody.TryGetComponent(out Prey prey))
        {
            // 충돌한 순간 각도 고정 + 부모에게 보고
            heldZ = Mathf.DeltaAngle(0f, transform.localEulerAngles.z);
            holdAngle = true;
            OnHit?.Invoke(prey);
        }
    }
}
