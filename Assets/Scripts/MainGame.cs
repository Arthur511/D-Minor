using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class MainGame : MonoBehaviour
{
    GridManager _gridManager;
    UIManager _uiManager;

    bool _isGamePlaying;

    Vector2Int[] positionNeighbor = new Vector2Int[]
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
    Vector2Int[] positionNeighborInLine = new Vector2Int[]
    {
        new Vector2Int(0, 1),
        new Vector2Int(1, 0),
        new Vector2Int(-1, 0),
        new Vector2Int(0, -1),
    };

    private void Start()
    {
        _isGamePlaying = true;
        _gridManager = GetComponent<GridManager>();
        _uiManager = GetComponent<UIManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (_isGamePlaying)
            OnClick();
    }


    #region CLICKING
    private void OnClick()
    {
        if (Input.GetMouseButtonDown(0))
        {
            ClickToBox();
        }
        else if (Input.GetMouseButtonDown(1))
        {
            ClickToFlag();
        }
    }
    private void ClickToBox()
    {
        RaycastHit hit;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out hit))
        {
            Box currentBox = hit.collider.gameObject.GetComponent<Box>();
            if (currentBox.IsVisible == false && !currentBox.HasBomb)
            {
                foreach (var pos in GetNoBombsBoxes(_gridManager.Grid, currentBox.PosGridX, currentBox.PosGridY))
                {
                    _gridManager.ChangeBoxToVisible(_gridManager.Grid[pos.x, pos.y]);
                    int nbBomb = LookNumberOfBombNearby(_gridManager.Grid[pos.x, pos.y]);
                    if (nbBomb > 0)
                    {
                        _gridManager.DisplayNumberBombNearby(_gridManager.Grid[pos.x, pos.y], nbBomb);
                    }
                }
                bool completeGrid = _gridManager.IsThereOnlyBombBoxes();
                if (completeGrid)
                {
                    _uiManager.DisplayVictoryPanel();
                    _isGamePlaying = false;
                }
            }
            else if (currentBox.IsVisible == false && currentBox.HasBomb)
            {
                _uiManager.DisplayDefeatPanel();
                _isGamePlaying = false;
            }
        }
    }

    private void ClickToFlag()
    {
        RaycastHit hit;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out hit))
        {
            Box currentBox = hit.collider.gameObject.GetComponent<Box>();
            if (currentBox.IsVisible == false && _gridManager.FlagGrid[currentBox.PosGridX, currentBox.PosGridY] == null)
            {
                _gridManager.PutFlagOnBox(currentBox);
            }
            else if (currentBox.IsVisible == false && _gridManager.FlagGrid[currentBox.PosGridX, currentBox.PosGridY] != null)
                _gridManager.RemoveFlagOnBox(currentBox);
        }
    }
    #endregion

    private int LookNumberOfBombNearby(Box box)
    {
        int nbB = 0;

        foreach (var pos in positionNeighbor)
        {
            var neighborX = box.PosGridX + pos.x;
            var neighborY = box.PosGridY + pos.y;

            if (neighborX < 0 || neighborY < 0 || neighborX >= _gridManager.SizeGrid || neighborY >= _gridManager.SizeGrid)
                continue;

            if (_gridManager.Grid[neighborX, neighborY].GetComponent<Box>().HasBomb)
                nbB++;
        }
        return nbB;
    }

    private List<Vector2Int> GetNoBombsBoxes(Box[,] grid, int positionStartX, int positionStartY)
    {
        List<Vector2Int> boxes = new List<Vector2Int>();
        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        bool[,] visited = new bool[grid.Length, grid.Length];

        queue.Enqueue(new Vector2Int(positionStartX, positionStartY));
        visited[positionStartX, positionStartY] = true;
        boxes.Add(new Vector2Int(positionStartX, positionStartY));

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            foreach (var pos in positionNeighborInLine)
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
                    boxes.Add(new Vector2Int(X, Y));
                }
                else if (!grid[X, Y].HasBomb && !grid[X, Y].IsVisible && nbBomb > 0)
                {
                    boxes.Add(new Vector2Int(X, Y));
                    visited[X, Y] = true;
                }
            }
        }
        return boxes;
    }

}
