using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private int score;
    private List<int> sessionScores = new List<int>();

    public int CurrentScore => score;
    public List<int> SessionScores => sessionScores;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void AddScore(int amount)
    {
        score += amount;
        GameEvents.RaiseScoreChanged(score);// subject is broadcasting that the score changed
    }

    public void EndRound()
    {
        sessionScores.Add(score);
        sessionScores.Sort((a, b) => b.CompareTo(a)); // descending — highest first

        GameEvents.RaiseLeaderboardUpdated(sessionScores);
        score = 0; // reset for next round
        GameEvents.RaiseScoreChanged(score);
    }
}