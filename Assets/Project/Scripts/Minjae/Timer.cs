using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    [SerializeField] private Transform minuteHand;
    [SerializeField] private Transform secondHand;
    [SerializeField] private float inputSeconds = 10f; // �Է¹��� �ð�(��)

    private void Start()
    {
        StartCoroutine(StartAfterTutorial()); // Ʃ�丮�� ���� ��� �� ����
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

            // 정규화된 시간값 계산 (0~1)
            float t = Mathf.Clamp01(elapsed / duration);

            // minuteHand: 360도 * 시간 진행률
            float minuteAngle = 360f * t;

            // secondHand: 360도 * 12배 (한바퀴당 12번 회전)
            float secondAngle = 360f * 12f * t;

            // 바늘 회전 적용 (Z축 기준)
            minuteHand.localRotation = Quaternion.Euler(0, 0, minuteAngle);
            secondHand.localRotation = Quaternion.Euler(0, 0, secondAngle);

            yield return null;
        }

        // 최종값 설정 (정확히 -360도)
        minuteHand.localRotation = Quaternion.Euler(0, 0, 360f);
        secondHand.localRotation = Quaternion.Euler(0, 0, 360f * 12f);
        Debug.Log("Timer End");

        NotifyGameOver();
    }

    private void NotifyGameOver()
    {
        GameManagers.Instance.isGameOver = true;
        UIManager.Instance.fade.StartFadeOut();
    }
}
