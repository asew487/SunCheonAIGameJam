using System;
using Jo1;
using UnityEngine;

public class CrainAnimator : Singleton<CrainAnimator>
{
    [Header("Animation Components")]
    [SerializeField] private Animator animator;

    [Header("Animation Parameters")]
    private static readonly int IsMoving = Animator.StringToHash("IsMoving");
    private static readonly int HeadDown = Animator.StringToHash("HeadDown");
    private static readonly int HeadUp = Animator.StringToHash("HeadUp");

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 컴포넌트 자동 할당
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    protected override void OnAwake()
    {
    }

    // Update is called once per frame
    void Update()
    {
        UpdateAnimationStates();
    }

    void UpdateAnimationStates()
    {
        if (animator == null) return;

        // 이동 애니메이션
        animator.SetFloat(IsMoving, Mathf.Abs(Input.GetAxisRaw("Horizontal")));
    }

    public void HeadDownAnimation()
    {
        if (animator == null) return;
        animator.SetTrigger(HeadDown);
    }
    
    public void HeadUpAnimation()
    {
        if (animator == null) return;
        animator.SetTrigger(HeadUp);
    }
}
