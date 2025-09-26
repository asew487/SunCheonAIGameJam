using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class CustomRichText : MonoBehaviour
{
    private readonly YieldInstruction WAIT_FOR_END_OF_FRAME = new WaitForEndOfFrame();

    [Flags]
    enum eRichTextType : int
    {
        None    = 1 << 0,
        Waving  = 1 << 1,
        Shaking = 1 << 2,
        Rainbow = 1 << 3,
        Jumping = 1 << 4,
    }

    public enum eRichTextAppearType : byte
    {
        None,
        Typing,
    }

    class RichTextInfo {
        public List<KeyValuePair<eRichTextType, string>> texts;

        public RichTextInfo()
        {
            texts = new List<KeyValuePair<eRichTextType, string>>();
        }

        public RichTextInfo(List<KeyValuePair<eRichTextType, string>> texts )
        {
            this.texts = texts;
        }

        public void Add( eRichTextType type, string text )
        {
            texts.Add( new KeyValuePair<eRichTextType, string>( type, text ) );
        }
    }

    [SerializeField] private bool                   onlyUseTextMeshProUGUI = false;
    [SerializeField] private eRichTextAppearType    appearType = eRichTextAppearType.None;

    [Header("Text Type Info"), Space(5)]
    [SerializeField] private WavingInfo wavingInfo;
    [SerializeField] private ShakingInfo shakingInfo;
    [SerializeField] private RainbowInfo rainbowInfo;
    [SerializeField] private JumpingInfo jumpingInfo;

    [Header("Appear Type Info"), Space(5)]
    [SerializeField] private TypingInfo typingInfo;

    #region Infos
    [Serializable]
    class WavingInfo
    {
        public float speed  = 2f;
        public float extent = 0.01f;
        public float height = 0.3f;
    }

    [Serializable]
    class ShakingInfo
    {
        public float speed  = 2f;
        public float extent = 0.01f;
        public Vector2 range = new Vector2(1f, 1f);
    }

    [Serializable]
    class RainbowInfo
    {
        public Gradient gradient = new Gradient()
        {
            colorKeys = new GradientColorKey[7]
        {
            new GradientColorKey(new Vector4(1,    0,    0,   1), 0),
            new GradientColorKey(new Vector4(1,    0.5f, 0,   1), 0.16f),
            new GradientColorKey(new Vector4(1,    1,    0,   1), 0.33f),
            new GradientColorKey(new Vector4(0.2f, 1,    0,   1), 0.50f),
            new GradientColorKey(new Vector4(0,    1,    1,   1), 0.67f),
            new GradientColorKey(new Vector4(0,    0.2f, 1,   1), 0.84f),
            new GradientColorKey(new Vector4(0.4f, 0,    1,   1), 1)
        }
        };
        public float extent = 0.003f;
        public float speed = 0.3f;
    }

    [Serializable]
    class JumpingInfo
    {
        public AnimationCurve curve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        public float height = 10f;
        public float speed = 2f;
        public float eachJumpDuration = 0.5f;
        public float eachJumpDelay = 0.5f;
    }

    // Appear Info
    [Serializable]
    class TypingInfo
    {
        public float characterDelay = 0.1f;
    }
    #endregion

    private string currentText = "";

    private Dictionary<eRichTextType, Action<int, int>> customTagAction = new Dictionary<eRichTextType, Action<int, int>>();
    private Dictionary<eRichTextAppearType, Action<List<Vector2Int>>> customAppearAction = new Dictionary<eRichTextAppearType, Action<List<Vector2Int>>>();
    private Dictionary<string, RichTextInfo> infoDict = new Dictionary<string, RichTextInfo>();

    private List<Coroutine> currentCoroutines = new List<Coroutine>();
    private Coroutine appearCoroutine = null;

    private TextMeshProUGUI textMeshProUGUI;

    private bool stopAll        = false;
    private bool isAppearEnded  = true;

    public void AddText( string text )
    {
        if(infoDict.ContainsKey(text))
            return;

        RichTextInfo info = new RichTextInfo();
        eRichTextType type = eRichTextType.None;
        string oriText = text;
        char prevChar = ' ';

        int currentTagIndex = 0;

        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] == '<' && prevChar != '\\')
            {
                if (text[i + 1] == '/' && text[i + 4] == '>')
                {
                    if(i - currentTagIndex > 0)
                        info.Add(type, text.Substring(currentTagIndex, i - currentTagIndex));

                    type &= ~String2Tag(text.Substring(i + 2, 2));
                    text.Remove(i, 5);

                    currentTagIndex = i + 5;
                    i += 4;
                }
                else if (text[i + 3] == '>')
                {
                    if(i - currentTagIndex > 0)
                        info.Add(type, text.Substring(currentTagIndex, i - currentTagIndex));

                    type |= String2Tag(text.Substring(i + 1, 2));
                    text.Remove(i, 4);

                    currentTagIndex = i + 4;
                    i += 3;
                }
            }
             
            prevChar = text[i];
        }

        if(text.Length - currentTagIndex > 0)
            info.Add(type, text.Substring(currentTagIndex, text.Length - currentTagIndex));

        infoDict.Add(oriText, info);
    }

    private eRichTextType String2Tag(string tag)
    {
        switch (tag)
        {
            case "cw": return eRichTextType.Waving;
            case "cs": return eRichTextType.Shaking;
            case "ra": return eRichTextType.Rainbow;
            case "cj": return eRichTextType.Jumping;
            default: return eRichTextType.None;
        }
    }

    public void ShowText(string text, eRichTextAppearType appear = eRichTextAppearType.None)
    {
        if(currentCoroutines.Count > 0)
        {
            stopAll = true;
            foreach (var coroutine in currentCoroutines)
            {
                StopCoroutine(coroutine);
            }

            currentCoroutines.Clear();
        }

        if(!infoDict.ContainsKey(text))
        {
            AddText(text);
        }

        stopAll = false;
        StringBuilder sb = new StringBuilder();
        List<Vector2Int> appearList = new List<Vector2Int>();
        for (int i = 0; i < infoDict[text].texts.Count; i++)
        {
            int startIndex = sb.Length;
            int endIndex = startIndex + infoDict[text].texts[i].Value.Length;

            sb.Append(infoDict[text].texts[i].Value);

            if (infoDict[text].texts[i].Key != eRichTextType.None)
                appearList.Add(new Vector2Int(startIndex, endIndex));

            ActionByTags(infoDict[text].texts[i].Key, startIndex, endIndex);
        }
        
        textMeshProUGUI.SetText(sb.ToString());
        textMeshProUGUI.ForceMeshUpdate();

        AppearByType(appear != eRichTextAppearType.None ? appear : this.appearType, appearList);
    }

    private void ActionByTags(eRichTextType type, int start, int end)
    {
        int size = Enum.GetValues(typeof(eRichTextType)).Length;

        for (int i = 1; i < size; i++)
        {
            if (type.HasFlag((eRichTextType)(1 << i)))
            {
                customTagAction[(eRichTextType)(1 << i)].Invoke(start, end);
            }
        }
    }

    private void AppearByType(eRichTextAppearType type, List<Vector2Int> list)
    {
        if (type == eRichTextAppearType.None)
            return;

        isAppearEnded = false;
        customAppearAction[type].Invoke(list);
    }

    public void ShowTextImmedietely()
    {
        StopCoroutine(appearCoroutine);
        appearCoroutine = null;

        textMeshProUGUI.maxVisibleCharacters = textMeshProUGUI.textInfo.characterCount;
    }

    #region Custom Appear Actions

    #region Typing

    private void StartTypingText(List<Vector2Int> list)
    {
        appearCoroutine = StartCoroutine( TypingTextCoroutine(list) );
    }

    private IEnumerator TypingTextCoroutine(List<Vector2Int> list)
    {
        yield return WAIT_FOR_END_OF_FRAME;

        TMP_TextInfo textInfo = textMeshProUGUI.textInfo;
        float elapsedTime = 0f;

        int index = 0;
        for (int i = 0; i <= textInfo.characterCount; i++)
        {
            if (stopAll)
                yield break;

            if(list.Count > 0 && i == list[index].x)
            {
                int range = list[index].y - list[index].x;
                index += list.Count > index + 1 ? 1 : 0;
                i += range - 1;
            }
            textMeshProUGUI.maxVisibleCharacters = i;

            while(elapsedTime < typingInfo.characterDelay)
            {
                elapsedTime += Time.unscaledDeltaTime;

                if (stopAll)
                    yield break;

                yield return null;
            }
            elapsedTime = 0f;
        }

        isAppearEnded = true;
    }

    #endregion

    #endregion

    #region Custom Tag Actions

    #region Waving

    private void StartWaveText(int start, int end)
    {
        currentCoroutines.Add( StartCoroutine( WaveTextCoroutine(start, end) ) );
    }

    private IEnumerator WaveTextCoroutine(int start, int end)
    {
        yield return WAIT_FOR_END_OF_FRAME;

        while (!stopAll)
        {
            TMP_TextInfo textInfo = textMeshProUGUI.textInfo;

            if (textInfo.characterCount < end || !isAppearEnded)
            {
                yield return null;
                continue;
            }

            for (int i = start; i < end; i++)
            {
                TMP_CharacterInfo charInfo = textInfo.characterInfo[i];

                if (!charInfo.isVisible)
                    continue;

                Vector3[] verts = textInfo.meshInfo[charInfo.materialReferenceIndex].vertices;
                TMP_MeshInfo meshInfo = textInfo.meshInfo[charInfo.materialReferenceIndex];

                for(int j = 0; j < 4; j++)
                {
                    int index = charInfo.vertexIndex + j;
                    Vector3 orig = verts[charInfo.vertexIndex + j];
                    meshInfo.vertices[index] = orig + new Vector3(0, Mathf.Sin(Time.unscaledTime * wavingInfo.speed + orig.x * wavingInfo.extent) * wavingInfo.height, 0);
                }

                yield return null;
            }

            for (int i = 0; i < textInfo.meshInfo.Length; i++)
            {
                TMP_MeshInfo meshInfo = textInfo.meshInfo[i];
                meshInfo.mesh.vertices = meshInfo.vertices;
                textMeshProUGUI.UpdateGeometry(meshInfo.mesh, i);
            }

            yield return null;
        }
    }

    #endregion

    #region Shaking

    private void StartShakeText(int start, int end)
    {
        currentCoroutines.Add(StartCoroutine(ShakeTextCoroutine(start, end)));
    }

    private IEnumerator ShakeTextCoroutine(int start, int end)
    {
        yield return WAIT_FOR_END_OF_FRAME;

        while(!isAppearEnded)
        {
            yield return null;
        }

        TMP_TextInfo textInfo = textMeshProUGUI.textInfo;

        for (int i = start; i < end; i++)
        {
            TMP_CharacterInfo charInfo = textInfo.characterInfo[i];

            if (!charInfo.isVisible)
                continue;

            currentCoroutines.Add(StartCoroutine(ShakingCoroutine(textInfo, charInfo, end)));

            yield return null;
        }
    }

    private IEnumerator ShakingCoroutine(TMP_TextInfo textInfo, TMP_CharacterInfo charInfo, int end)
    {
        Vector3[] verts = textInfo.meshInfo[charInfo.materialReferenceIndex].vertices;
        Vector3[] origVerts = new Vector3[4];
        for (int j = 0; j < 4; j++)
        {
            origVerts[j] = verts[charInfo.vertexIndex + j];
        }

        while (!stopAll)
        {
            if (textInfo.characterCount < end || !isAppearEnded || !charInfo.isVisible)
            {
                yield return null;
                continue;
            }

            verts = textInfo.meshInfo[charInfo.materialReferenceIndex].vertices;
            TMP_MeshInfo meshInfo = textInfo.meshInfo[charInfo.materialReferenceIndex];

            Vector3 shaking = (Vector3)(UnityEngine.Random.insideUnitCircle * shakingInfo.range);
            for (int j = 0; j < 4; j++)
            {
                int index = charInfo.vertexIndex + j;
                Vector3 orig = verts[index];
                meshInfo.vertices[index] = origVerts[j] + shaking;
            }

            meshInfo.mesh.vertices = meshInfo.vertices;
            textMeshProUGUI.UpdateGeometry(meshInfo.mesh, charInfo.materialReferenceIndex);

            float waitTime = 0;
            while (waitTime < (0.1f / shakingInfo.speed))
            {
                waitTime += Time.unscaledDeltaTime;
                yield return null;
            }
        }
    }

    #endregion

    #region Rainbow

    private void StartRainbowText(int start, int end)
    {
        currentCoroutines.Add(StartCoroutine(RainbowTextCoroutine(start, end)));
    }

    private IEnumerator RainbowTextCoroutine(int start, int end)
    {
        yield return WAIT_FOR_END_OF_FRAME;

        while (!stopAll)
        {
            TMP_TextInfo textInfo = textMeshProUGUI.textInfo;

            if (textInfo.characterCount < end || !isAppearEnded)
            {
                yield return null;
                continue;
            }

            for (int i = start; i < end; i++)
            {
                TMP_CharacterInfo charInfo = textInfo.characterInfo[i];

                if (!charInfo.isVisible)
                    continue;

                Vector3[] verts = textInfo.meshInfo[charInfo.materialReferenceIndex].vertices;
                TMP_MeshInfo meshInfo = textInfo.meshInfo[charInfo.materialReferenceIndex];

                for (int j = 0; j < 4; j++)
                {
                    int index = charInfo.vertexIndex + j;
                    Vector3 orig = verts[charInfo.vertexIndex + j];
                    Color32 color = rainbowInfo.gradient.Evaluate(Mathf.Abs(Mathf.Sin((Time.unscaledTime * rainbowInfo.speed + orig.x * rainbowInfo.extent))));
                    meshInfo.colors32[index] = color;
                }
            }

            for (int i = 0; i < textInfo.meshInfo.Length; i++)
            {
                TMP_MeshInfo meshInfo = textInfo.meshInfo[i];
                meshInfo.mesh.colors32 = meshInfo.colors32;
                textMeshProUGUI.UpdateGeometry(meshInfo.mesh, i);
            }

            yield return null;
        }
    }

    #endregion

    #region Jumping
    private void StartJumpText(int start, int end)
    {
        currentCoroutines.Add( StartCoroutine( JumpTextCoroutine(start, end) ) );
    }

    private IEnumerator JumpTextCoroutine(int start, int end)
    {
        yield return WAIT_FOR_END_OF_FRAME;

        TMP_TextInfo textInfo = textMeshProUGUI.textInfo;

        while (!stopAll)
        {
            if (textInfo.characterCount < end || !isAppearEnded)
            {
                yield return null;
                continue;
            }

            for (int i = start; i < end; i++)
            {
                TMP_CharacterInfo charInfo = textInfo.characterInfo[i];

                if (!charInfo.isVisible)
                    continue;

                currentCoroutines.Add(StartCoroutine(Jump(textInfo, charInfo)));

                float waitTime = 0;
                while (waitTime < jumpingInfo.eachJumpDelay)
                {
                    waitTime += Time.unscaledDeltaTime;

                    yield return null;
                }
            }

            yield return null;
        }
    }

    private IEnumerator Jump(TMP_TextInfo textInfo, TMP_CharacterInfo charInfo)
    {
        float elapsedTime = 0;
        Vector3[] verts = textInfo.meshInfo[charInfo.materialReferenceIndex].vertices;
        TMP_MeshInfo meshInfo = textInfo.meshInfo[charInfo.materialReferenceIndex];
        Vector3[] origVerts = new Vector3[4];
        for (int j = 0; j < 4; j++)
        {
            origVerts[j] = verts[charInfo.vertexIndex + j];
        }

        while (elapsedTime < jumpingInfo.eachJumpDuration)
        {
            if(stopAll)
                yield break;

            elapsedTime += Time.unscaledDeltaTime;

            for (int j = 0; j < 4; j++)
            {
                int index = charInfo.vertexIndex + j;
                meshInfo.vertices[index] = new Vector3(
                    origVerts[j].x,
                    origVerts[j].y + jumpingInfo.curve.Evaluate((elapsedTime / jumpingInfo.eachJumpDuration) * jumpingInfo.speed) * jumpingInfo.height,
                    origVerts[j].z);
            }

            for (int i = 0; i < textInfo.meshInfo.Length; i++)
            {
                meshInfo.mesh.vertices = meshInfo.vertices;
                textMeshProUGUI.UpdateGeometry(meshInfo.mesh, i);
            }

            yield return null;
        }
        
        for (int j = 0; j < 4; j++)
        {
            int index = charInfo.vertexIndex + j;
            meshInfo.vertices[index] = origVerts[j];
        }
        
        for (int i = 0; i < textInfo.meshInfo.Length; i++)
        {
            meshInfo.mesh.vertices = meshInfo.vertices;
            textMeshProUGUI.UpdateGeometry(meshInfo.mesh, i);
        }
    }

    #endregion

    #endregion

    // -- unity callbacks --

    private void Awake()
    {
        textMeshProUGUI = GetComponent<TextMeshProUGUI>();
        currentText = textMeshProUGUI.text;

        customTagAction.Add(eRichTextType.Jumping, StartJumpText);
        customTagAction.Add(eRichTextType.Waving, StartWaveText);
        customTagAction.Add(eRichTextType.Rainbow, StartRainbowText);
        customTagAction.Add(eRichTextType.Shaking, StartShakeText);

        customAppearAction.Add(eRichTextAppearType.Typing, StartTypingText);
    }

    private void OnEnable()
    {
        if (onlyUseTextMeshProUGUI)
        {
            ShowText(currentText);
        }
    }

    private void OnDisable()
    {
        stopAll = true;
        if(currentCoroutines.Count > 0)
        {
            foreach(var coroutine in currentCoroutines)
            {
                StopCoroutine(coroutine);
            }
            currentCoroutines.Clear();
        }
        stopAll = false;
    }
}
