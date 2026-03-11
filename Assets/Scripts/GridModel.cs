using UnityEngine;

public class GridModel
{
}

public struct PieceData
{
    public PieceType Type;
    public int Id;

    public PieceData(PieceType type, int id)
    {
        Type = type;
        Id = id;
    }
}

public enum PieceType
{
    Red,
    Green,
    Blue,
    Yellow,
    Purple
}
