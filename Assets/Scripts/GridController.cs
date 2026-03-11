using UnityEngine;

public class GridController : MonoBehaviour
{
    [Header("Grid Dimensions")]
    [SerializeField] private int _columns = 6;
    [SerializeField] private int _rows = 5;

    [Header("References")]
    [SerializeField] private GridView _gridView;

    private bool _isProcessing = false;
    private GridModel _gridModel;

    private void Start()
    {
        if (_gridView == null)
            _gridView = GetComponent<GridView>();

        InitializeGame();
    }

    public void InitializeGame()
    {
        _gridModel = new GridModel(_columns, _rows);
        _gridView.Initialize(_columns, _rows, this);

        _gridModel.FillGrid();
        _gridView.Rebuild(_gridModel);
    }

    public void HandlePieceClicked(int col, int row)
    {
        if (_isProcessing) return;
        if (GameManager.Instance.IsGameOver) return;

        int color = _gridModel.GetPiece(col, row);
        if (color == GridModel.Empty) return;

        var connected = _gridModel.GetConnectedPieces(col, row);
        if (connected.Count < 1) return;
        _isProcessing = true;
        
        _gridModel.RemovePieces(connected);
        _gridView.Rebuild(_gridModel);
        
        this.DelayedCallInSeconds(1f, () =>
        {
            _gridModel.ApplyGravity();
            _gridModel.FillEmptyCells();
        
            _gridView.Rebuild(_gridModel);
            
            GameManager.Instance.AddScore(connected.Count);
            GameManager.Instance.UseMove();
            _isProcessing = false;
        });
        
    }
}