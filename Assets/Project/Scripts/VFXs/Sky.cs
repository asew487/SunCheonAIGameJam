using UnityEngine;

public class Sky : MonoBehaviour
{
    [SerializeField] private SpriteFadeInOut spriteFadeInOut;
    [SerializeField] private QuadFadeInOut quadFadeInOut;
    public bool isActive = false;

    void Start()
    {
        SetActive(isActive);
    }

    public void SetActive(bool active)
    {
        isActive = active;

        if (spriteFadeInOut != null)
            spriteFadeInOut.GetComponent<Renderer>().enabled = active;
        if (quadFadeInOut != null)
            quadFadeInOut.GetComponent<Renderer>().enabled = active;
    }

    public void FadeIn()
    {
        SetActive(true);
        spriteFadeInOut.StartFadeIn();
        quadFadeInOut.StartFadeIn();
    }

    public void FadeOut()
    {
        spriteFadeInOut.StartFadeOut();
        quadFadeInOut.StartFadeOut();
    }
}
