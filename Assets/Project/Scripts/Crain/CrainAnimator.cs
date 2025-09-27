using UnityEngine;

public class CrainAnimator : MonoBehaviour
{
    [Header("Animation Components")]
    [SerializeField] private Animator animator;
    
    [Header("Animation Parameters")]
    private static readonly int IsMoving = Animator.StringToHash("IsMoving");
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 컴포넌트 자동 할당
        if (animator == null)
            animator = GetComponent<Animator>();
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
}
