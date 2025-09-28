using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RankAdd : MonoBehaviour
{
    [SerializeField] RankingBoard board;
    [SerializeField] TMP_InputField inputName;
    [SerializeField] bool isDeleteRanking;
    private Button addButton;
    private string[] bestName = new string[9];
    private float[] bestScore = new float[9];

    void Start()
    {
        if (isDeleteRanking == true)
        {
            for (int i = 0; i < 10; i++)
            {
                PlayerPrefs.DeleteKey(i + "bestname");
                PlayerPrefs.DeleteKey(i + "bestscore");
            }
        }
        
        addButton = GetComponent<Button>();
        addButton.onClick.AddListener(AddRank);
    }

    public void AddRank()
    {
        if (inputName.text.Length == 0) { return; }

        string name = inputName.text;
        float score = GameManagers.Instance.Kcal;
        string tmpName = "";
        float tmpScore = 0;

        for (int i = 0; i < 9; i++)
        {
            bestName[i] = PlayerPrefs.GetString(i + "BestName");
            bestScore[i] = PlayerPrefs.GetFloat(i + "BestScore");

            while (bestScore[i] < score)
            {
                tmpName = bestName[i];
                tmpScore = bestScore[i];
                bestName[i] = name;
                bestScore[i] = score;

                PlayerPrefs.SetString(i.ToString() + "BestName", name);
                PlayerPrefs.SetFloat(i + "BestScore", score);

                name = tmpName;
                score = tmpScore;
            }
        }

        for (int i = 0; i < 9; i++)
        {
            PlayerPrefs.SetString(i.ToString() + "BestName", bestName[i]);
            PlayerPrefs.SetFloat(i + "BestScore", bestScore[i]);
        }

        board.BoardUpdate();
    }
}
