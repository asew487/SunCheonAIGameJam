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

    private void Update()
    {
        if (grabber.IsAttempting)
        {
            stretcher.CanMove = false;
            mover.CanMove = false;
        }
        else
        {
            stretcher.CanMove = true;
            mover.CanMove = true;
        }
        
    }
}
