using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class RankingBoard : MonoBehaviour
{
    [SerializeField] List<TextMeshProUGUI> names = new List<TextMeshProUGUI>();
    [SerializeField] List<TextMeshProUGUI> scores = new List<TextMeshProUGUI>();

    private void OnEnable()
    {
        BoardUpdate();
    }

    public void BoardUpdate()
    {
        for (int i = 0; i < 9; i++)
        {
            string name = PlayerPrefs.GetString(i + "BestName");
            float score = PlayerPrefs.GetFloat(i + "BestScore");

            if (name == "")
            {
                names[i].text = "¾øÀ½";
                scores[i].text = 0 + " Ä®·Î¸®";
            }
            else
            {
                names[i].text = name;
                scores[i].text = score + " Ä®·Î¸®";
            }
        }
    }
}
