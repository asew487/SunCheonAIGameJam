using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Grabber : MonoBehaviour
{
    public Action<Prey> OnGrabbed;

    [Header("Refs")]
    [SerializeField] private Beak leftBeak;
    [SerializeField] private Beak rightBeak;
    [SerializeField] private Transform carryAnchor;
    [SerializeField] private NeckStretcher neck;

    [Header("Options")]
    [SerializeField] private bool cancelIfTargetLeavesTrigger = true;
    [SerializeField] private float captureGrace = 0.35f;

    private Prey target;              // 트리거 안의 현재 타깃 후보
    private Prey capturedPrey;
    private bool isAttempting;        // 스페이스로 ‘잡기 시도’ 중인지
    public bool IsAttempting => isAttempting;

    // 폴링용
    private Collider2D leftCol, rightCol;
    private readonly List<Collider2D> preyCols = new();

    // 유예시간
    private bool anyBeakTouched;
    private float firstTouchTime;

    void Awake()
    {
        var trig = GetComponent<Collider2D>();
        trig.isTrigger = true;

        if (!carryAnchor) carryAnchor = transform;

        leftCol = leftBeak.GetComponent<Collider2D>();
        rightCol = rightBeak.GetComponent<Collider2D>();
        if (!leftCol || !rightCol)
            Debug.LogError("Left/Right Beak에 Collider2D가 필요합니다 (isTrigger=false).");
    }

    void Update()
    {
        // 1) 스페이스로 ‘잡기 시도’ 시작
        if (!isAttempting && target && Input.GetKeyDown(KeyCode.Space))
        {
            isAttempting = true;
            anyBeakTouched = false;
            firstTouchTime = 0f;

            leftBeak.StartGrab();
            rightBeak.StartGrab();          
        }

        // 2) 시도 중일 때만 접촉 폴링
        if (!(isAttempting && target)) return;

        CollectPreyColliders(target, preyCols);

        bool leftTouch = IsAnyTouching(leftCol, preyCols);
        bool rightTouch = IsAnyTouching(rightCol, preyCols);

        if (!anyBeakTouched && (leftTouch || rightTouch))
        {
            anyBeakTouched = true;
            firstTouchTime = Time.time;
        }

        if (leftTouch && rightTouch)
        {
            Capture(target);
            return;
        }

        if (anyBeakTouched && (Time.time - firstTouchTime) > captureGrace)
        {
            CancelCurrentAttempt();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // 트리거는 ‘후보 설정’만 담당
        if (target != null || capturedPrey != null) return;
        if (!other.GetComponentInParent<Prey>(out var prey)) return;
        target = prey;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!cancelIfTargetLeavesTrigger || target == null) return;
        if (!other.GetComponentInParent<Prey>(out var prey)) return;
        if (prey != target) return;

        // 후보가 영역을 떠나면 시도 취소
        CancelCurrentAttempt();
        target = null;
    }

    void Capture(Prey prey)
    {
        prey.AttachTo(carryAnchor);
        capturedPrey = prey;
        OnGrabbed?.Invoke(prey);

        neck?.StretchOver();

        leftBeak.StopGrab();
        rightBeak.StopGrab();

        // 상태 초기화
        isAttempting = false;
        target = null;
        anyBeakTouched = false;
    }

    public void Release(bool keepVelocity = false)
    {
        if (capturedPrey)
        {
            capturedPrey.Detach(keepVelocity);
            capturedPrey = null;
        }
        leftBeak.StopGrab();
        rightBeak.StopGrab();
        CancelCurrentAttempt();
        target = null;
    }

    void CancelCurrentAttempt()
    {
        isAttempting = false;
        anyBeakTouched = false;
        leftBeak.StopGrab();
        rightBeak.StopGrab();
    }

    // ===== Helpers =====
    static void CollectPreyColliders(Prey prey, List<Collider2D> buffer)
    {
        buffer.Clear();
        prey.GetComponentsInChildren(true, buffer);
        buffer.RemoveAll(c => c == null || !c.enabled);
    }

    static bool IsAnyTouching(Collider2D beak, List<Collider2D> preyCols)
    {
        if (!beak || !beak.enabled) return false;
        for (int i = 0; i < preyCols.Count; i++)
        {
            var pc = preyCols[i];
            if (pc && beak.IsTouching(pc)) return true;
        }
        return false;
    }
}

static class ColliderExt
{
    public static bool GetComponentInParent<T>(this Component c, out T comp) where T : Component
    {
        comp = c.GetComponentInParent<T>();
        return comp != null;
    }
}
