using Jo1;
using UnityEngine;

public class GameManagers : Singleton<GameManagers>
{
    float gameTime;
    float breathTime;
    bool isCrain = false;
    protected override void OnAwake()
    {

    }

    void Start()
    {

    }

    void Update()
    {
        if (isCrain && breathTime > 0)
            breathTime -= Time.deltaTime;
        
    }

    public void CrainStart()
    {
        breathTime = Crain.Instance.birdData.maxStamina;
        isCrain = true;
    }
}
