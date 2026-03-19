using System;

public class GameEvent
{
    private static GameEvent m_instance;

    public static GameEvent Instance
    {
        get
        {
            if (m_instance == null)
                m_instance = new GameEvent();
            return m_instance;
        }
    }

    public event Action<int> onAddToScore;
    public event Action OnPlayerDied;
    public event Action OnGameOver;

    public void AddToScore(int amount)
    {
        onAddToScore?.Invoke(amount);
    }

    public void PlayerDied()
    {
        OnPlayerDied?.Invoke();
    }

    public void TriggerGameOver() 
    {
        OnGameOver?.Invoke();
    }
}