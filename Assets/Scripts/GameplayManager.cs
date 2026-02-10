using System.Collections.Generic;
using UnityEngine;

public class GameplayManager : MonoBehaviour
{

    GridManager _gridManager;
    Tools _tools;

    public void Initialize(GridManager gridManager, Tools tools)
    {
        _gridManager = gridManager;
        _tools = tools;
    }

    public int LookNumberOfBombNearby(Cell box)
    {
        int nbB = 0;

        foreach (var pos in _tools.PositionNeighbor)
        {
            var neighborX = box.PosGridX + pos.x;
            var neighborY = box.PosGridY + pos.y;

            if (neighborX < 0 || neighborY < 0 || neighborX >= _gridManager.SizeGrid || neighborY >= _gridManager.SizeGrid)
                continue;

            if (_gridManager.Grid[neighborX, neighborY].GetComponent<Cell>().HasBomb)
                nbB++;
        }
        return nbB;
    }

    public List<Vector2Int> GetNoBombsCells(Cell[,] grid, int positionStartX, int positionStartY)
    {
        List<Vector2Int> cells = new List<Vector2Int>();
        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        bool[,] visited = new bool[grid.Length, grid.Length];

        queue.Enqueue(new Vector2Int(positionStartX, positionStartY));
        visited[positionStartX, positionStartY] = true;
        cells.Add(new Vector2Int(positionStartX, positionStartY));

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            foreach (var pos in _tools.PositionNeighborInLine)
            {
                int X = current.x + pos.x;
                int Y = current.y + pos.y;

                if (X < 0 || Y < 0 || X >= _gridManager.SizeGrid || Y >= _gridManager.SizeGrid) continue;
                if (visited[X, Y]) continue;


                int nbBomb = LookNumberOfBombNearby(grid[X, Y]);
                if (!grid[X, Y].HasBomb && !grid[X, Y].IsVisible && nbBomb == 0)
                {
                    queue.Enqueue(new Vector2Int(X, Y));
                    visited[X, Y] = true;
                    cells.Add(new Vector2Int(X, Y));
                }
                else if (!grid[X, Y].HasBomb && !grid[X, Y].IsVisible && nbBomb > 0)
                {
                    cells.Add(new Vector2Int(X, Y));
                    visited[X, Y] = true;
                }
            }
        }
        return cells;
    }

}
