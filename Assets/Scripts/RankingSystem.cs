using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RankingSystem : MonoBehaviour
{
    [SerializeField] SO_UniveralManager univeralManager;
    [SerializeField] SO_UniveralManager[] Rank;
    [SerializeField] SO_UniveralManager RankRecent;
    [SerializeField] Text[] Names;
    [SerializeField] Text[] Credits;
    [SerializeField] Text[] Scores;



    // Start is called before the first frame update
    void Start()
    {
        RankRecent.Score = univeralManager.Score;
        RankRecent.StudentName = univeralManager.StudentName;
        RankRecent.Credit = univeralManager.Credit;
        if(RankRecent.Credit > Rank[0].Credit)
        {
            Rank[0].Credit = RankRecent.Credit;
            Rank[0].StudentName = RankRecent.StudentName;
            Rank[0].Score = RankRecent.Score;
        }else if(RankRecent.Credit == Rank[0].Credit && RankRecent.Score > Rank[0].Score)
        {
            Rank[0].Credit = RankRecent.Credit;
            Rank[0].StudentName = RankRecent.StudentName;
            Rank[0].Score = RankRecent.Score;
        }

        for(int j = 0; j < 3; j++)
        {
            for (int i = 0; i < 3; i++)
            {
                if (Rank[i + 1].Credit < Rank[i].Credit)
                {
                    var TempCredit = Rank[i].Credit;
                    var TempScore = Rank[i].Score;
                    var TempName = Rank[i].StudentName;
                    Rank[i].Credit = Rank[i + 1].Credit;
                    Rank[i].Score = Rank[i + 1].Score;
                    Rank[i].StudentName = Rank[i + 1].StudentName;
                    Rank[i + 1].Credit = TempCredit;
                    Rank[i + 1].Score = TempScore;
                    Rank[i + 1].StudentName = TempName;

                }
                else if (Rank[i + 1].Credit == Rank[i].Credit && Rank[i + 1].Score < Rank[i].Score)
                {
                    var TempCredit = Rank[i].Credit;
                    var TempScore = Rank[i].Score;
                    var TempName = Rank[i].StudentName;
                    Rank[i].Credit = Rank[i + 1].Credit;
                    Rank[i].Score = Rank[i + 1].Score;
                    Rank[i].StudentName = Rank[i + 1].StudentName;
                    Rank[i + 1].Credit = TempCredit;
                    Rank[i + 1].Score = TempScore;
                    Rank[i + 1].StudentName = TempName;
                }

            }
        }

        UpdateTheRankboard();
    }

    void UpdateTheRankboard()
    {
        Names[0].text = RankRecent.StudentName;
        Scores[0].text = RankRecent.Score.ToString()+"•ª";
        Credits[0].text = RankRecent.Credit.ToString()+"›{•ª";
        for(int i = 0; i < 4; i++)
        {
            Names[i+1].text = Rank[i].StudentName;
            Scores[i+1].text = Rank[i].Score.ToString() + "•ª";
            Credits[i+1].text = Rank[i].Credit.ToString() + "›{•ª";
        }

    }

}
