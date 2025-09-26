using System;
using UnityEngine;

public class NeckStretcher : MonoBehaviour
{
    [Header(" ----- Stretch 세팅 -----")]
    [SerializeField] private float stretchSpeed;
    [SerializeField] private float stretchOverSpeed;
    [SerializeField] private float minStretchLen = 1f;

    [Header(" ----- 머리 부분 -----")]
    [SerializeField] private Transform headPoint;
    [SerializeField] private Transform head;
    public float StretchSpeed
    {
        get => stretchSpeed;
        set => stretchSpeed = value;
    }
    public bool IsStretchStart { get; set; }
    public bool CanMove { get; set; }


    private float curLen;           // 현재 목 길이
    private float verticalInput;
    private SpriteRenderer sr;

    private bool autoRetract = false;
    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.drawMode = SpriteDrawMode.Tiled;
        curLen = minStretchLen;

        Stretch();
    }

    private void Update()
    {
        if (Mathf.Approximately(curLen, minStretchLen))
        {
            IsStretchStart = false;
            autoRetract = false; // 자동 리트랙 종료
        }

        if (autoRetract)
            AutoRetract();
        else
            InputNeckStretch();

        Stretch();
    }

    private void InputNeckStretch()
    {
        if (!CanMove) return;

        verticalInput = -Input.GetAxis("Vertical");

        if (verticalInput > 0f)
        {
            curLen += verticalInput * stretchSpeed * Time.deltaTime;

            if(IsStretchStart == false)
            {
                IsStretchStart = true;
            }
        }
        else if (verticalInput < 0f)
        {
            curLen = Mathf.Max(
                minStretchLen,
                curLen + verticalInput * stretchSpeed * Time.deltaTime
            );
        }
    }

    private void Stretch()
    {
        var size = sr.size;
        size.y = curLen;
        sr.size = size;

        headPoint.localPosition = new Vector3(0f, -curLen * 0.5f, 0f);

        head.localPosition = new Vector3(0f, -curLen, 0f);
    }

    public void StretchOver()
    {
        autoRetract = true;
    }

    // 자동으로 위로 올라감.
    private void AutoRetract()
    {
        curLen = Mathf.MoveTowards(curLen, minStretchLen, stretchOverSpeed * Time.deltaTime);
    }
}
