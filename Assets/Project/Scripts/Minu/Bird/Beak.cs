using System;
using UnityEngine;

public class Beak : MonoBehaviour
{
    [Header("회전 세팅")]
    [SerializeField] private float closeSpeed = 180f;   // deg/sec
    [SerializeField] private float maxCloseAngle = 0f;  // 닫힐 목표 Z각

    public bool IsGrabStart { get; private set; }
    public event Action<Prey> OnHit;

    bool holdAngle;          // 닿은 순간 각도 고정
    float heldZ;             // 고정할 각도(로컬 Z)

    public void StartGrab()
    {
        IsGrabStart = true;
        holdAngle = false; // 새 시도 시작시 해제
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
            // 충돌 시점의 각도를 유지 (들뜸/덜컹 방지)
            transform.localRotation = Quaternion.Euler(0f, 0f, heldZ);
            return;
        }

        if (IsGrabStart) RotateClose();
    }

    void RotateClose()
    {
        float cur = Mathf.DeltaAngle(0f, transform.localEulerAngles.z);
        float next = Mathf.MoveTowardsAngle(cur, maxCloseAngle, closeSpeed * Time.deltaTime);
        transform.localRotation = Quaternion.Euler(0f, 0f, next);
    }

    void OnCollisionEnter2D(Collision2D c)
    {
        if (!IsGrabStart) return;
        if (c.rigidbody && c.rigidbody.TryGetComponent(out Prey prey))
        {
            // 닿는 순간: 각도 고정 + 부모에게 히트 보고
            heldZ = Mathf.DeltaAngle(0f, transform.localEulerAngles.z);
            holdAngle = true;
            OnHit?.Invoke(prey);
            // StopGrab()은 하지 않는다. (다른 쪽이 아직 닿지 않았을 수 있으니)
        }
    }
}
