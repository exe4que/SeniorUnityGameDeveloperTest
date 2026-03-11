using UnityEngine;

public class GridView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject[] _piecePrefabs;
    [SerializeField] private RectTransform _gridParent;

    [Header("Grid Settings")] [SerializeField]
    private Vector2 _cellSize = new Vector2(128, 128);

    private int _columns;
    private int _rows;
    private GridController _controller;

    public void Initialize(int columns, int rows, GridController controller)
    {
        _columns = columns;
        _rows = rows;
        _controller = controller;
    }

    private Vector2 GridToAnchoredPosition(int col, int row)
    {
        float offsetX = (_columns - 1) * _cellSize.x * 0.5f;
        float offsetY = (_rows - 1) * _cellSize.y * 0.5f;
        return new Vector2(col * _cellSize.x - offsetX, row * _cellSize.y - offsetY);
    }

    public void OnPieceClicked(int col, int row)
    {
        _controller.HandlePieceClicked(col, row);
    }

    public void Rebuild(GridModel model)
    {
        ClearAll();

        for (int col = 0; col < model.Columns; col++)
        {
            for (int row = 0; row < model.Rows; row++)
            {
                int color = model.GetPiece(col, row);
                if (color == GridModel.Empty) continue;

                GameObject go = Instantiate(_piecePrefabs[color], _gridParent);
                RectTransform rt = go.GetComponent<RectTransform>();
                rt.anchoredPosition = GridToAnchoredPosition(col, row);
                go.GetComponent<PieceButton>().Initialize(col, row, this);
            }
        }
    }

    public void ClearAll()
    {
        for (int i = _gridParent.childCount - 1; i >= 0; i--)
            Destroy(_gridParent.GetChild(i).gameObject);
    }
}