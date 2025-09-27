using UnityEngine;

public class StrechNeck : MonoBehaviour
{
    SpriteRenderer spriteRenderer;
    public Transform target;
    Vector3 offset;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.drawMode = SpriteDrawMode.Tiled;
        offset = transform.position - target.position;
    }

    private void Update()
    {
        if (TutorialManager.Instance.isTutorial) return;

        if (target != null)
        {
            offset = transform.position - target.position;
            spriteRenderer.size = new Vector2(spriteRenderer.size.x, offset.magnitude);
        }
    }
}
