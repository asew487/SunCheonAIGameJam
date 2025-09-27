using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Prey : MonoBehaviour
{
    [SerializeField] private PreyData preyData;
    public PreyData PreyData => preyData;

    public Rigidbody2D rb { get; private set; }
    public bool IsCaptured { get; private set; }
    Collider2D col;

    private SpriteRenderer sr;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        sr = GetComponent<SpriteRenderer>();

        if (preyData.worldSprite != null)
        {
            sr.sprite = preyData.worldSprite;
        }
    }

    public void AttachTo(Transform carrier, bool keepCollider = false)
    {
        IsCaptured = true;

        // 물리 영향 제거
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.freezeRotation = true;
        rb.bodyType = RigidbodyType2D.Kinematic; 

        if (!keepCollider && col) col.enabled = false; // 필요 시 충돌 끄기

        transform.SetParent(carrier, worldPositionStays: false);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    public void Detach(bool keepVelocity = false)
    {
        IsCaptured = false;

        transform.SetParent(null, true);

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.freezeRotation = false;
        if (!keepVelocity)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        if (col) col.enabled = true;
    }
}
