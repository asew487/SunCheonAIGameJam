using UnityEngine;

public class Beak : MonoBehaviour
{
    public enum Side { Left, Right }
    public Side side;

    [Header("회전 세팅")]
    [SerializeField] private float closeSpeed = 180f; // 초당 회전 속도
    [SerializeField] private float maxCloseAngle = 0f; // 닫혔을 때 목표 각도 (z)

    public bool IsGrabStart = false;

    private float targetZ;

    private void Awake()
    {
        targetZ = transform.localEulerAngles.z;
    }

    private void Update()
    {
        if (IsGrabStart)
        {
            RotateClose();
        }
    }

    public void StartGrab()
    {
        IsGrabStart = true;
    }

    private void RotateClose()
    {
        // 왼쪽 → 양의 방향, 오른쪽 → 음의 방향
        float dir = (side == Side.Left) ? 1f : -1f;

        // 현재 회전값
        float z = Mathf.MoveTowardsAngle(
            transform.localEulerAngles.z,
            maxCloseAngle,
            closeSpeed * Time.deltaTime * dir
        );

        transform.localEulerAngles = new Vector3(0f, 0f, z);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Prey") && IsGrabStart)
        {
            Debug.Log($"{side} Beak Prey 충돌!");
            IsGrabStart = false;
        }
    }
}
