using System;

public class GameManager : Singleton<GameManager>
{
    public int InitialMoves = 5;

    public int Score { get; private set; }
    public int MovesRemaining { get; private set; }
    public bool IsGameOver { get; private set; }

    public event Action<int> OnScoreChanged;
    public event Action<int> OnMovesChanged;
    public event Action OnGameOver;
    public event Action OnGameRestarted;

    private void Start()
    {
        ResetGame();
    }

    public void AddScore(int points)
    {
        if (IsGameOver) return;
        Score += points;
        OnScoreChanged?.Invoke(Score);
    }

    public void UseMove()
    {
        if (IsGameOver) return;
        MovesRemaining--;
        OnMovesChanged?.Invoke(MovesRemaining);

        if (MovesRemaining <= 0)
        {
            IsGameOver = true;
            OnGameOver?.Invoke();
        }
    }

    public void ResetGame()
    {
        Score = 0;
        MovesRemaining = InitialMoves;
        IsGameOver = false;

        OnScoreChanged?.Invoke(Score);
        OnMovesChanged?.Invoke(MovesRemaining);
        OnGameRestarted?.Invoke();
    }
}