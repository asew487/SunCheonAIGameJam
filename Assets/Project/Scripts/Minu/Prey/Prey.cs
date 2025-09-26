using UnityEngine;

public class Prey : MonoBehaviour
{
    [SerializeField] private PreyData preyData;

    public PreyData PreyData => preyData;

    public Rigidbody2D rb { get; private set; }
    public bool IsCaptured { get; private set; }

    void Awake() => rb = GetComponent<Rigidbody2D>();

    public void OnCaptured()
    {
        IsCaptured = true;
        rb.freezeRotation = true;
        rb.angularVelocity = 0f;
    }

    public void OnReleased()
    {
        IsCaptured = false;
        rb.freezeRotation = false;
    }
}
