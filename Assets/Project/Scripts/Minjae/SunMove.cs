using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SunMove : MonoBehaviour
{
    [SerializeField] private Sky[] skies;
    [SerializeField] private ColorFade colorFade;
    [SerializeField] private Transform target;   // ��ǥ ����
    [SerializeField] private float duration = 2f; // �̵� �ð� (��)
    [SerializeField] private float arcHeight = 3f; // ������ ����

    private Vector3 startPos;

    private void Start()
    {
        startPos = transform.position;
        StartCoroutine(MoveParabola(target.position, duration));
    }
    
    bool isMidNight = false;
    bool isNight = false;

    private IEnumerator MoveParabola(Vector3 endPos, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            if (t >= 0.5f)
            {
                if (!isMidNight)
                {
                    isMidNight = true;
                    skies[0].FadeOut();
                    skies[1].FadeIn();
                    colorFade.FadeToColor(0);
                }
            }
            if (t >= 1f)
            {
                if (!isNight)
                {
                    isNight = true;
                    skies[1].FadeOut();
                    skies[2].FadeIn();
                    colorFade.FadeToColor(1);
                }
            }

            // �⺻ ��ġ (���� ����)
            Vector3 currentPos = Vector3.Lerp(startPos, endPos, t);

            // ������ ȿ�� (���� ������ �)
            float height = arcHeight * Mathf.Sin(Mathf.PI * t);

            // �߰� ��ġ + ���� ����
            currentPos.y += height;

            // ������Ʈ ��ġ ����
            transform.position = currentPos;

            yield return null;
        }

        // ������ ����
        transform.position = endPos;
    }
}
