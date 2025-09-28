using UnityEngine;

public class Tiling : MonoBehaviour
{
    [Header("Tiling Settings")]
    [SerializeField] private Material targetMaterial;
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private float scrollSpeed = 1f;
    [SerializeField] private bool scrollX = true;
    [SerializeField] private bool scrollY = false;
    [SerializeField] private bool useMainTexture = true;
    [SerializeField] private string texturePropertyName = "_BaseMap"; // URP/Lit용으로 변경
    
    private Vector2 offset;
    
    void Start()
    {
        // Renderer가 없으면 현재 오브젝트에서 가져오기
        if (targetRenderer == null)
        {
            targetRenderer = GetComponent<Renderer>();
        }
        
        // Material이 없으면 Renderer에서 가져오기 (인스턴스 생성)
        if (targetMaterial == null && targetRenderer != null)
        {
            targetMaterial = targetRenderer.material;
        }
        
        // URP 셰이더 감지 및 프로퍼티 이름 자동 설정
        if (targetMaterial != null)
        {
            if (targetMaterial.HasProperty("_BaseMap"))
                texturePropertyName = "_BaseMap"; // URP/Lit
            else if (targetMaterial.HasProperty("_MainTex"))
                texturePropertyName = "_MainTex"; // Built-in
                
            offset = targetMaterial.GetTextureOffset(texturePropertyName);
            Debug.Log($"Using texture property: {texturePropertyName}");
        }
        else
        {
            Debug.LogWarning("Target Material is null! Make sure the Renderer has a material.");
        }
    }

    void Update()
    {
        ScrollTexture();
    }
    
    void ScrollTexture()
    {
        if (targetMaterial == null) 
        {
            Debug.LogWarning("Material is null in ScrollTexture!");
            return;
        }
        
        // 시간에 따라 오프셋 계산
        float deltaTime = Time.deltaTime * scrollSpeed;
        
        if (scrollX)
            offset.x += deltaTime;
        if (scrollY)
            offset.y += deltaTime;
        
        // 0~1 범위로 래핑 (무한 스크롤)
        offset.x = offset.x % 1f;
        offset.y = offset.y % 1f;
        
        // Material에 적용
        targetMaterial.SetTextureOffset(texturePropertyName, offset);
    }
    
    public void SetScrollSpeed(float speed)
    {
        scrollSpeed = speed;
    }
    
    public void SetScrollDirection(bool x, bool y)
    {
        scrollX = x;
        scrollY = y;
    }
    
    public void ResetOffset()
    {
        offset = Vector2.zero;
        if (targetMaterial != null)
        {
            targetMaterial.SetTextureOffset(texturePropertyName, offset);
        }
    }
}
