using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Text;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI energyText;
    [SerializeField] private TextMeshProUGUI leaderboardText;
    [SerializeField] private Slider energyBar;
    [SerializeField] private GameObject gameOverPanel;

    private void OnEnable()
    {
        GameEvents.OnScoreChanged += HandleScoreChanged;
        GameEvents.OnEnergyChanged += HandleEnergyChanged;
        GameEvents.OnLeaderboardUpdated += HandleLeaderboardUpdated;
        GameEvents.OnGameOver += HandleGameOver;
    }

    private void OnDisable()
    {
        GameEvents.OnScoreChanged -= HandleScoreChanged;
        GameEvents.OnEnergyChanged -= HandleEnergyChanged;
        GameEvents.OnLeaderboardUpdated -= HandleLeaderboardUpdated;
        GameEvents.OnGameOver -= HandleGameOver;
    }

    private void HandleScoreChanged(int score)
    {
        if (scoreText != null) scoreText.text = $"Score: {score}"; //subscriber listens and reacts
    }

    private void HandleEnergyChanged(int cur, int max)
    {
        if (energyText != null) energyText.text = $"Energy: {cur}/{max}";
        if (energyBar != null)
        {
            energyBar.maxValue = max;
            energyBar.value = cur;
        }
    }

    private void HandleLeaderboardUpdated(List<int> scores)
    {
        if (leaderboardText == null) return;

        StringBuilder sb = new StringBuilder("Top Scores:\n");
        int count = Mathf.Min(5, scores.Count);
        for (int i = 0; i < count; i++)
            sb.AppendLine($"#{i + 1}: {scores[i]}");

        leaderboardText.text = sb.ToString();
    }

    private void HandleGameOver()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }
}