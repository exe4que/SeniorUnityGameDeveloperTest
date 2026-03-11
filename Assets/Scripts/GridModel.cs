using System.Collections.Generic;
using UnityEngine;

public class GridModel
{
    public const int Empty = -1;
    public const int ColorCount = 5;

    public readonly int Columns;
    public readonly int Rows;

    private int[,] _grid;

    public GridModel(int columns, int rows)
    {
        Columns = columns;
        Rows = rows;
        _grid = new int[columns, rows];
    }

    public void FillGrid()
    {
        for (int col = 0; col < Columns; col++)
            for (int row = 0; row < Rows; row++)
                _grid[col, row] = Random.Range(0, ColorCount);
    }

    public int GetPiece(int col, int row)
    {
        if (col < 0 || col >= Columns || row < 0 || row >= Rows) return Empty;
        return _grid[col, row];
    }
    
    public List<Vector2Int> GetConnectedPieces(int col, int row)
    {
        var result = new List<Vector2Int>();
        int target = GetPiece(col, row);
        if (target == Empty) return result;

        bool[,] visited = new bool[Columns, Rows];
        GetContiguousPiecesRecursive(col, row, target, visited, result);
        return result;
    }

    private void GetContiguousPiecesRecursive(int col, int row, int target, bool[,] visited, List<Vector2Int> result)
    {
        if (col < 0 || col >= Columns || row < 0 || row >= Rows) return;
        if (visited[col, row]) return;
        if (_grid[col, row] != target) return;

        visited[col, row] = true;
        result.Add(new Vector2Int(col, row));

        GetContiguousPiecesRecursive(col + 1, row, target, visited, result);
        GetContiguousPiecesRecursive(col - 1, row, target, visited, result);
        GetContiguousPiecesRecursive(col, row + 1, target, visited, result);
        GetContiguousPiecesRecursive(col, row - 1, target, visited, result);
    }

    public void RemovePieces(List<Vector2Int> positions)
    {
        foreach (var pos in positions)
            _grid[pos.x, pos.y] = Empty;
    }
    
    public void ApplyGravity()
    {
        for (int col = 0; col < Columns; col++)
        {
            int emptyRow = -1;
            for (int row = 0; row < Rows; row++)
            {
                if (_grid[col, row] == Empty)
                {
                    if (emptyRow == -1) emptyRow = row;
                }
                else if (emptyRow != -1)
                {
                    _grid[col, emptyRow] = _grid[col, row];
                    _grid[col, row] = Empty;
                    emptyRow++;
                }
            }
        }
    }
    
    public void FillEmptyCells()
    {
        for (int col = 0; col < Columns; col++)
            for (int row = 0; row < Rows; row++)
                if (_grid[col, row] == Empty)
                    _grid[col, row] = Random.Range(0, ColorCount);
    }
}