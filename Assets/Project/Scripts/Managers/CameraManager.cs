using Jo1;
using Unity.Cinemachine;
using UnityEngine;

public class CameraManager : Singleton<CameraManager>
{
    CinemachineCamera cinemachineCamera;

    protected override void OnAwake()
    {
        cinemachineCamera = GetComponent<CinemachineCamera>();
    }

    public void SetFollow(Transform target)
    {
        if (cinemachineCamera != null)
        {
            cinemachineCamera.Follow = target;
        }
    }
}
