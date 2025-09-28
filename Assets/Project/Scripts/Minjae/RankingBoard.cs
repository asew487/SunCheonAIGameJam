using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class RankingBoard : MonoBehaviour
{
    [SerializeField] List<TextMeshProUGUI> names = new List<TextMeshProUGUI>();
    [SerializeField] List<TextMeshProUGUI> scores = new List<TextMeshProUGUI>();
    [SerializeField] RankAdd rankAdd;

    private void OnEnable()
    {
        BoardUpdate();
        if (GameManagers.Instance != null)
        {
            for (int i = 0; i < 9; i++)
            {
                int score = PlayerPrefs.GetInt(i + "BestScore");
                if (GameManagers.Instance.Kcal > score)
                {
                    rankAdd.gameObject.SetActive(true);
                    break;
                }
            }
        }
    }

    public void BoardUpdate()
    {
        for (int i = 0; i < 9; i++)
        {
            string name = PlayerPrefs.GetString(i + "BestName");
            float score = PlayerPrefs.GetInt(i + "BestScore");

            if (name == "")
            {
                names[i].text = "없음";
                scores[i].text = 0 + " Kcal";
            }
            else
            {
                names[i].text = name;
                scores[i].text = score + " Kcal";
            }
        }
    }
}
