using UnityEngine;
using TMPro;

public class RewardsPageManager : MonoBehaviour
{
    [SerializeField] private Leaderboard leaderboard;

    [SerializeField] private TMP_Text rank_txt;

    private void OnEnable()
    {
        StartCoroutine(leaderboard.FetchTopHighscoresRoutine());
        StartCoroutine(leaderboard.GetRank(this));
    }

    public void SetRank(int rank)
    {
        rank_txt.text = "Rank: " + rank.ToString();
    }

    private void OnDisable()
    {
        leaderboard.ResetScores();
    }
}