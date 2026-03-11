using UnityEngine;
using TMPro;

public class UIManager : Singleton<UIManager>
{
    [Header("HUD")]
    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private TextMeshProUGUI _movesText;

    [Header("Game Over")]
    [SerializeField] private GameObject _gameOverPanel;

    [Header("References")]
    [SerializeField] private GridController _gridController;

    private void OnEnable()
    {
        GameManager.Instance.OnScoreChanged += UpdateScoreText;
        GameManager.Instance.OnMovesChanged += UpdateMovesText;
        GameManager.Instance.OnGameOver += ShowGameOverPanel;
        GameManager.Instance.OnGameRestarted += OnGameRestarted;
    }

    private void OnDisable()
    {
        GameManager.Instance.OnScoreChanged -= UpdateScoreText;
        GameManager.Instance.OnMovesChanged -= UpdateMovesText;
        GameManager.Instance.OnGameOver -= ShowGameOverPanel;
        GameManager.Instance.OnGameRestarted -= OnGameRestarted;
    }

    private void UpdateScoreText(int score)
    {
        if (_scoreText != null)
            _scoreText.text = score.ToString();
    }

    private void UpdateMovesText(int moves)
    {
        if (_movesText != null)
            _movesText.text = moves.ToString();
    }

    private void ShowGameOverPanel()
    {
        if (_gameOverPanel != null)
            _gameOverPanel.SetActive(true);
    }

    public void OnReplayButtonClicked()
    {
        GameManager.Instance.ResetGame();
        _gridController.InitializeGame();
    }

    private void OnGameRestarted()
    {
        if (_gameOverPanel != null)
            _gameOverPanel.SetActive(false);
    }
    
    //this is temporary
    public void OnMakeMoveButtonClicked()
    {
        GameManager.Instance.AddScore(10);
        GameManager.Instance.UseMove();
    }
}