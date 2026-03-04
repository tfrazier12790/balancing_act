using LootLocker.Requests;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class LeaderboardManager : MonoBehaviour
{
    private void Start()
    {
        LootLockerSDKManager.StartGuestSession((response) =>
        {
            if (response.success)
            {
                Debug.Log("LootLocker session started");
            }
            else
            {
                Debug.Log("error starting LootLocker session" + response.errorData);
            }
        });
    }

    public void LoadLeaderboard()
    {
        string leaderboardID = "30893";
        int count = 11;

        LootLockerSDKManager.GetScoreList(leaderboardID, count, 0, (response) =>
        {
            if (response.success)
            {
                foreach (var entry in response.items)
                {
                    Debug.Log($"Player: {entry.member_id}, Score: {entry.score}");
                }
            }
            else
            {
                Debug.LogError("Failed to load leaderboard");
            }
        });
    }

    public void AddScore(string playerName, int score)
    {
        string leaderboardID = "30893";

        LootLockerSDKManager.SubmitScore(playerName, score, leaderboardID, (response) =>
        {
            if(response.success)
            {
                Debug.Log("Score submitted successfully");
            }
            else
            {
                Debug.LogError("Failed to submit score");
            }
        });
    }
}
