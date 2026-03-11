using UnityEngine;

public class GridModel : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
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
