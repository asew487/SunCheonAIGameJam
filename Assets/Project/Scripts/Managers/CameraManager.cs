using Jo1;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.VFX;

public class CameraManager : Singleton<CameraManager>
{
    CinemachineCamera cinemachineCamera;
    CinemachineConfiner2D cinemachineConfiner;
    CinemachineFollow cinemachineFollow;
    public Volume vignetteVolume;

    protected override void OnAwake()
    {
        cinemachineCamera = GetComponent<CinemachineCamera>();
        cinemachineConfiner = GetComponent<CinemachineConfiner2D>();
        cinemachineFollow = GetComponent<CinemachineFollow>();
    }

    public void SetFollow(Transform target)
    {
        if (cinemachineCamera != null)
        {
            cinemachineCamera.Follow = target;
        }
    }

    public void SetConfinement(bool active)
    {
        if (cinemachineConfiner != null)
        {
            cinemachineConfiner.enabled = active;
        }
    }

    public void VignetteIn(float duration)
    {
        StartCoroutine(VignetteIntensityRoutine(0f, 1f, duration));
    }

    public void VignetteOut(float duration)
    {
        StartCoroutine(VignetteIntensityRoutine(1f, 0f, duration));
    }

    private System.Collections.IEnumerator VignetteIntensityRoutine(float from, float to, float duration)
    {
        if (vignetteVolume == null || !vignetteVolume.profile.TryGet<Vignette>(out var vignette))
            yield break;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            float t = elapsed / duration;
            vignetteVolume.weight = Mathf.Lerp(from, to, t);
            elapsed += Time.deltaTime;
            yield return null;
        }
        vignetteVolume.weight = to;
    }

    [SerializeField] VisualEffect[] fanfareEffects;
    public void PlayFanfareEffects()
    {
        foreach (var effect in fanfareEffects)
        {
            effect.Play();
        }
        SoundManager.Instance.PlaySFX(SFX.SFX9_CheersSound);
        SoundManager.Instance.PlaySFX(SFX.SFX10_ClapSound);
    }

    public void SetFollowOffsetY(float y)
    {
        if (cinemachineFollow != null)
        {
            var offset = cinemachineFollow.FollowOffset;
            offset.y = y;
            cinemachineFollow.FollowOffset = offset;
        }
    }
}
