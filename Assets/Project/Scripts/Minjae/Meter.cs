using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Meter : MonoBehaviour
{
    [SerializeField] Transform playerTransform;
    [SerializeField] float underGroundVerticalValue;
    [SerializeField] GameObject meterSideObject;
    [SerializeField] Transform meterSideStart;
    [SerializeField] Transform meterSideEnd;
    [SerializeField] TextMeshProUGUI meterText;

    private float overGroundVerticalValue;
    private float playerVerticalValue;
    private float fillAmount;

    void Start()
    {
        overGroundVerticalValue = playerTransform.transform.position.y;
        meterSideObject.transform.position = meterSideStart.transform.position;
        underGroundVerticalValue = Mathf.Abs(underGroundVerticalValue);
    }

    void Update()
    {
        playerVerticalValue = Mathf.Abs(playerTransform.transform.position.y - overGroundVerticalValue);

        if (playerVerticalValue > underGroundVerticalValue)
        {
            playerVerticalValue = underGroundVerticalValue;
        }

        MeterBarMove();
        MeterSideObjectMove();
        MeterTextUpdate();
    }

    private void MeterBarMove()
    {
        fillAmount = playerVerticalValue / underGroundVerticalValue;
    }

    private void MeterSideObjectMove()
    {
        meterSideObject.transform.position = Vector3.Lerp(meterSideStart.position, meterSideEnd.position, fillAmount);
    }

    private void MeterTextUpdate()
    {
        meterText.text = (int)playerVerticalValue + "m";
    }
}
