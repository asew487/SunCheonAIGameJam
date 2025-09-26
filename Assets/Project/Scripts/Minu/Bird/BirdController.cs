using UnityEditor.Tilemaps;
using UnityEngine;

public class BirdController : MonoBehaviour
{
    [Header(" ----- 새의 데이터 -----")]
    [SerializeField] private BirdData birdData;

    [Header("----- 움직임, 목늘림, 그랩 컴포넌트 -----")]
    [SerializeField] private BodyMover mover;
    [SerializeField] private NeckStretcher stretcher;
    [SerializeField] private Grabber grabber;

    private Prey prey;

    private void OnEnable()
    {
        grabber.OnGrabbed += HandleGrabbed;
    }

    private void OnDisable()
    {
        grabber.OnGrabbed -= HandleGrabbed;
    }

    private void HandleGrabbed(Prey prey)
    {
        Debug.Log(" 적 감지");
        stretcher.StretchOver();
    }
}
