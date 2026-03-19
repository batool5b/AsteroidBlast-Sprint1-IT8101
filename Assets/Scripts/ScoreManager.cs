using UnityEngine;
using System;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private int score;
    [SerializeField] private int topScore;
    [SerializeField] private int currentLives;
    [SerializeField] private int maxLives = 3;

    public event Action<int> OnLivesChanged;

    public int CurrentLives => currentLives;

    private void Awake()
    {
        score = 0;
    }

    private void OnEnable()
    {
        GameEvent.Instance.onAddToScore += AddScore;
        GameEvent.Instance.OnPlayerDied += OnPlayerDid;
    }

    private void OnDisable()
    {
        GameEvent.Instance.onAddToScore -= AddScore;
        GameEvent.Instance.OnPlayerDied -= OnPlayerDid; 
    }

    public void AddScore(int amount = 1)
    {
        score += amount;
        if (score > topScore)
            topScore = score;
    }

    public void ResetScore()
    {
        score = 0;
        currentLives = maxLives;
    }

    private void OnPlayerDid()
    {
        if (currentLives > 0)
        {
            currentLives--;
            OnLivesChanged?.Invoke(currentLives);
        }

        if (currentLives <= 0)
        {
            currentLives = 0; 
            GameEvent.Instance.TriggerGameOver();
            Time.timeScale = 0;
        }
    }

    public int GetScore() => score;
}