using UnityEngine;

public class BodyMover : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    public bool CanMove { get; set; }
    public float MoveSpeed
    {
        get => moveSpeed;
        set => moveSpeed = value;
    }

    private float horizontalInput;
    private Rigidbody2D rb;

    private void Awake() => rb = GetComponent<Rigidbody2D>();

    private void Update()
    {
        if (!CanMove) return;

        horizontalInput = Input.GetAxisRaw("Horizontal");
    }

    private void FixedUpdate()
    {
        if (!CanMove) return;
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
    }
}
