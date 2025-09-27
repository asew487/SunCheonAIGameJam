using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SunMove : MonoBehaviour
{
    [SerializeField] List<GameObject> skys = new List<GameObject>();
    [SerializeField] private Transform target;   // 목표 지점
    [SerializeField] private float duration = 2f; // 이동 시간 (초)
    [SerializeField] private float arcHeight = 3f; // 포물선 높이

    private Vector3 startPos;

    private void Start()
    {
        startPos = transform.position;
        StartCoroutine(MoveParabola(target.position, duration));
    }

    private IEnumerator MoveParabola(Vector3 endPos, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            if (t >= 0.75f)
            {
                skys[3].SetActive(true);
            }
            else if (t >= 0.5f)
            {
                skys[2].SetActive(true);
            }
            else if (t >= 0.25f)
            {
                skys[1].SetActive(true);
            }
            else
            {
                skys[0].SetActive(true);
            }

            // 기본 위치 (직선 보간)
            Vector3 currentPos = Vector3.Lerp(startPos, endPos, t);

            // 포물선 효과 (위로 볼록한 곡선)
            float height = arcHeight * Mathf.Sin(Mathf.PI * t);

            // 중간 위치 + 높이 보정
            currentPos.y += height;

            // 오브젝트 위치 갱신
            transform.position = currentPos;

            yield return null;
        }

        // 마지막 보정
        transform.position = endPos;
    }
}
