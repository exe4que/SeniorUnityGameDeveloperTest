using UnityEngine;

public class GridController
{
    [Header("Grid Dimensions")]
    [SerializeField] private int _columns = 6;
    [SerializeField] private int _rows = 5;

    [Header("References")]
    [SerializeField] private GridView _gridView;
    [SerializeField] private Camera _mainCamera;
    
    private bool _isProcessing = false;
    private GridModel _gridModel;
    
    private void Update()
    {
        if (_isProcessing) return;

    }

    private void HandlePieceClicked(int col, int row)
    {

    }
}
