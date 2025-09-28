using Jo1;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialManager : Singleton<TutorialManager>
{
    [Serializable]
    private struct TypeBinding
    {
        public ETutorialType type;
        public GameObject go; // 이 타입에서 켤 오브젝트
    }

    [SerializeField] private TutorialData[] steps;
    [SerializeField] private TutorialUI tutorialUI;
    [SerializeField] private TypeBinding[] bindings;

    private readonly Dictionary<ETutorialType, GameObject> _map = new();
    private int idx;
    public bool isTutorial = true;

    protected override void OnAwake()
    {

    }

    private void Start()
    {
        foreach (var b in bindings)
        {
            if (!_map.ContainsKey(b.type) && b.go) _map.Add(b.type, b.go);
        }
        StartTutorial();
    }


    public void StartTutorial()
    {
        idx = 0;
        ShowStep();
    }

    private void ShowStep()
    {
        if (idx >= steps.Length) { EndTutorial(); return; }
        StartCoroutine(RunStep(steps[idx]));
    }

    private IEnumerator RunStep(TutorialData step)
    {
        if (step.isHappy || step.isTwinkle) JudgeEmotion(step);
        else tutorialUI.InActiveEmotion();

        tutorialUI.BirdProfileDoTween(); 
        SetActiveByType(step.type); // 타입에 맞는 오브젝트만 켬
        tutorialUI.BirdProfile.sprite = step.birdProfile;

        for (int i = 0; i < step.tutorialText.Length; i++)
        {
            SoundManager.Instance.PlaySFX(step.textSfx[i]);

            yield return tutorialUI.TypeLine(step.tutorialText[i], step.typingSpeed);
            if (step.isAutoProceed) yield return new WaitForSeconds(step.waitTime);
            yield return new WaitUntil(() =>
                Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)
            );
        }

        idx++;
        ShowStep();
    }

    private void SetActiveByType(ETutorialType type)
    {
        foreach (var kv in _map) if (kv.Value) kv.Value.SetActive(false);

        if (_map.TryGetValue(type, out var go) && go) go.SetActive(true);
    }

    private void JudgeEmotion(TutorialData step)
    {
        if (step.isHappy)
        {
            tutorialUI.SetEmotion(true);
        }
        else if (step.isTwinkle)
        {
            tutorialUI.SetEmotion(false);
        }
    }

    private void EndTutorial()
    {
        tutorialUI.gameObject.SetActive(false);
        Debug.Log("튜토리얼 종료");
        isTutorial = false;
    }

    public void OnClickSkip()
    {
        isTutorial = false;
        tutorialUI.gameObject.SetActive(false);
        this.gameObject.SetActive(false);
    }
}
