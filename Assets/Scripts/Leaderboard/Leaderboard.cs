using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LootLocker.Requests;
using UnityEngine.XR;

public class Leaderboard : MonoBehaviour
{
    string leaderboardKey = "leaderboard";

    [SerializeField] private AddScoreRecord addScoreRecord;

    private void Start()
    {
        StartCoroutine(LoginRoutine());
    }

    IEnumerator LoginRoutine()
    {
        bool done = false;
        LootLockerSDKManager.StartGuestSession((response) =>
        {
            if (response.success)
            {
                PlayerPrefs.SetString("PlayerID", response.player_id.ToString());
                done = true;
            }
            else
            {
                Debug.Log("Could not start session");
            }
        });
        yield return new WaitWhile(() => done == false);
        SetPlayerName();
        StartCoroutine(GetScore());
    }

    public IEnumerator SubmitScoreRoutine(int scoreToUpload)
    {
        bool done = false;
        string playerID = PlayerPrefs.GetString("PlayerID");
        LootLockerSDKManager.SubmitScore(playerID, scoreToUpload, leaderboardKey, (response) =>
         {
            if (response.success)
            {
                done = true;
            }
            else
            {
                Debug.Log("Failed" + response.errorData.message);
                done = true;
            }
         });
        yield return new WaitWhile(() => done == false);
    }

    public IEnumerator FetchTopHighscoresRoutine()
    {
        bool done = false;
        LootLockerSDKManager.GetScoreList(leaderboardKey, 10, 0, (response) =>
        {
            if (response.success)
            {
                LootLockerLeaderboardMember[] members = response.items;

                for (int i = 0; i < members.Length; i++)
                {
                    addScoreRecord.AddRecord(members[i].player.name, members[i].score);
                }
                done = true;
            }
            else
            {
                Debug.Log("Failed" + response.errorData.message);
                done = true;
            }
        });
        yield return new WaitWhile( () => done == false);
    }

    public void ResetScores()
    {
        addScoreRecord.ClearRecords();
    }

    private void SetPlayerName()
    {
        LootLockerSDKManager.SetPlayerName(PlayerPrefs.GetString("Username"), (response) =>
        {
            if (!response.success)
            {
                Debug.Log("Failed" + response.errorData.message);
            }
        });
    }

    public IEnumerator GetScore()
    {
        int points = 0;
        bool done = false;
        LootLockerSDKManager.GetScoreList(leaderboardKey, 10, 0, (response) =>
        {
            if (response.success)
            {
                LootLockerLeaderboardMember[] members = response.items;

                foreach (LootLockerLeaderboardMember member in members)
                {
                    if (member.player.id.ToString() == PlayerPrefs.GetString("PlayerID"))
                    {
                        points = member.score;
                        done = true;
                    }
                }
                done = true;
            }
        });

        yield return new WaitWhile(() => done == false);

        PointsManager.Instance.SetPoints(points);
    }

    public IEnumerator GetRank(RewardsPageManager pageManager)
    {
        int Rank = 0;
        bool done = false;
        LootLockerSDKManager.GetScoreList(leaderboardKey, 10, 0, (response) =>
        {
            if (response.success)
            {
                LootLockerLeaderboardMember[] members = response.items;

                foreach (LootLockerLeaderboardMember member in members)
                {
                    if (member.player.id.ToString() == PlayerPrefs.GetString("PlayerID"))
                    {
                        Rank = member.rank;
                        done = true;
                    }
                }
                done = true;
            }
        });

        yield return new WaitWhile(() => done == false);

        pageManager.SetRank(Rank);
    }


}