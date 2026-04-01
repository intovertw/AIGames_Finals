using System.Collections;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject[] teams;

    public int[] teamUnitCounts;

    public GameObject winBanner;
    public TMP_Text winText;

    void Start()
    {
        for (int teamNumber = 0; teamNumber < teams.Length; teamNumber++)
        {
            teamUnitCounts[teamNumber] = teams[teamNumber].transform.childCount;
        }
    }
    void Update()
    {
        Debug.Log($"Team1 alive unit count: {teamUnitCounts[0]}");
        Debug.Log($"Team2 alive unit count: {teamUnitCounts[1]}");
    }

    //0 is team 1, 1 is team 2
    public void ReduceNumber(int teamNumber)
    {
        Debug.Log("I'm being called!");
        teamUnitCounts[teamNumber]--;

        if (teamUnitCounts[teamNumber] <= 0)
        {
            winBanner.SetActive(true);

            switch (teamNumber)
            {
                case 0:
                    winText.SetText("Team 2 wins!");
                    break;
                case 1:
                    winText.SetText("Team 1 wins!");
                    break;
            }
        }
    }
}
