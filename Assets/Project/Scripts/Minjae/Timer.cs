using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    [SerializeField] private Transform minuteHand; // 분침 오브젝트
    [SerializeField] private float inputSeconds = 10f; // 입력받은 시간(초)

    private void Start()
    {
        StartCoroutine(StartAfterTutorial()); // 튜토리얼 종료 대기 → 시작
    }

    private IEnumerator StartAfterTutorial()
    {
        yield return new WaitUntil(() => TutorialManager.Instance == null || !TutorialManager.Instance.isTutorial);

        yield return RotateFullCircle(inputSeconds);
    }

    private IEnumerator RotateFullCircle(float duration)
    {
        Debug.Log("Timer Start");
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            // 현재까지 진행된 비율 (0~1)
            float t = Mathf.Clamp01(elapsed / duration);

            // 360도 * 진행 비율
            float angle = 360f * t; // 시계 방향이면 -각도

            // 분침 회전 적용 (Z축 기준)
            minuteHand.localRotation = Quaternion.Euler(0, 0, angle);

            yield return null;
        }

        // 마지막 보정 (정확히 -360도)
        minuteHand.localRotation = Quaternion.Euler(0, 0, 360f);
        Debug.Log("Timer End");

        NotifyGameOver();
    }

    private void NotifyGameOver()
    {
        GameManagers.Instance.isGameOver = true;
        UIManager.Instance.fade.StartFadeOut();
    }
}
