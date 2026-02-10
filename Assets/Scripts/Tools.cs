using UnityEngine;

public class Tools : MonoBehaviour
{

    public Vector2Int[] PositionNeighbor => _positionNeighbor;
    public Vector2Int[] PositionNeighborInLine => _positionNeighborInLine;


    Vector2Int[] _positionNeighbor = new Vector2Int[]
    {
        new Vector2Int(0, 1),
        new Vector2Int(1, 0),
        new Vector2Int(-1, 0),
        new Vector2Int(0, -1),
        new Vector2Int(1, 1),
        new Vector2Int(1, -1),
        new Vector2Int(-1, 1),
        new Vector2Int(-1, -1),
    };
    Vector2Int[] _positionNeighborInLine = new Vector2Int[]
    {
        new Vector2Int(0, 1),
        new Vector2Int(1, 0),
        new Vector2Int(-1, 0),
        new Vector2Int(0, -1),
    };
}
