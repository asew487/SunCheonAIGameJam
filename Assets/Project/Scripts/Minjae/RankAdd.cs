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
    [SerializeField] private Button addButton;
    private string[] bestName = new string[9];
    private int[] bestScore = new int[9];
    private bool alreadyAdded = false;

    void Start()
    {
        addButton.onClick.AddListener(AddRank);
    }
    void OnEnable()
    {
        if (alreadyAdded)
        {
            gameObject.SetActive(false);
            return;
        }
    }

    [ContextMenu("DeleteData")]
    public void DeleteData()
    {
        for (int i = 0; i < 10; i++)
        {
            PlayerPrefs.DeleteKey(i + "BestName");
            PlayerPrefs.DeleteKey(i + "BestScore");
        }
    }

    public void AddRank()
    {
        if (inputName.text.Length == 0) { return; }

        string name = inputName.text;
        int score = GameManagers.Instance.Kcal;
        string tmpName = "";
        int tmpScore = 0;

        for (int i = 0; i < 9; i++)
        {
            bestName[i] = PlayerPrefs.GetString(i + "BestName");
            bestScore[i] = PlayerPrefs.GetInt(i + "BestScore");

            while (bestScore[i] < score)
            {
                tmpName = bestName[i];
                tmpScore = bestScore[i];
                bestName[i] = name;
                bestScore[i] = score;

                PlayerPrefs.SetString(i.ToString() + "BestName", name);
                PlayerPrefs.SetInt(i + "BestScore", score);

                name = tmpName;
                score = tmpScore;
            }
        }

        for (int i = 0; i < 9; i++)
        {
            PlayerPrefs.SetString(i.ToString() + "BestName", bestName[i]);
            PlayerPrefs.SetInt(i + "BestScore", bestScore[i]);
        }

        alreadyAdded = true;
        board.BoardUpdate();
    }
}
