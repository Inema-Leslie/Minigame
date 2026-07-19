using System;
using System.Collections.Generic;

public static class GameEvents
{
    public static event Action<int> OnScoreChanged;
    public static event Action<int> OnBugCollected;
    public static event Action<int, int> OnEnergyChanged;
    public static event Action<List<int>> OnLeaderboardUpdated;
    public static event Action OnGameOver;

    public static void RaiseScoreChanged(int score) => OnScoreChanged?.Invoke(score);
    public static void RaiseBugCollected(int points) => OnBugCollected?.Invoke(points);
    public static void RaiseEnergyChanged(int current, int max) => OnEnergyChanged?.Invoke(current, max);
    public static void RaiseLeaderboardUpdated(List<int> scores) => OnLeaderboardUpdated?.Invoke(scores);
    public static void RaiseGameOver() => OnGameOver?.Invoke();
}