using UnityEngine;

public class PieceButton : MonoBehaviour
{
    private int _col;
    private int _row;
    private GridView _gridView;

    public void Initialize(int col, int row, GridView gridView)
    {
        _col = col;
        _row = row;
        _gridView = gridView;
    }

    public void OnClick()
    {
        _gridView.OnPieceClicked(_col, _row);
    }
}