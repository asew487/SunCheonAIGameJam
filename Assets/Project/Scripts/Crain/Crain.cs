using Jo1;
using UnityEngine;

public class Crain : Singleton<Crain>
{
    public BirdData birdData;
    public CrainController Head;
    public GameObject Body;
    public GameObject Common;
    protected override void OnAwake()
    {
        
    }

    void Start()
    {
        Init();
    }

    void Update()
    {
        if (TutorialManager.Instance.isTutorial) return;

        if (!GameManagers.Instance.IsCrain)
        {
            int horizontalInput = (int)Input.GetAxisRaw("Horizontal");
            if (horizontalInput > 0)
            {
                Common.GetComponent<SpriteRenderer>().flipX = true;
            }
            else if (horizontalInput < 0)
            {
                Common.GetComponent<SpriteRenderer>().flipX = false;
            }
        }
    }

    public void Init()
    {
        Head.Hide();
        Body.SetActive(false);
        Common.SetActive(true);
        CameraManager.Instance.SetFollow(Common.transform);
    }

    public void ChangeToCrain()
    {
        Head.Show();
        Body.transform.position = new Vector2(Head.transform.position.x, Body.transform.position.y);
        Body.SetActive(true);
        Common.SetActive(false);
        CameraManager.Instance.SetFollow(Head.transform);
    }
}
