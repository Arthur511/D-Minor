using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class MainGame : MonoBehaviour
{

    public static MainGame Instance;

    [SerializeField] GridManager _gridManager;
    [SerializeField] UIManager _uiManager;
    [SerializeField] GameplayManager _gameplayManager;
    [SerializeField] Tools _tools;

    bool _isGamePlaying;

    private void Awake()
    {
        Instance = this;
        _gameplayManager.Initialize(_gridManager, _tools);
    }

    private void Start()
    {
        _isGamePlaying = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (_isGamePlaying)
            CheckCell();
    }


    #region CLICKING
    private void CheckCell()
    {
        if (Input.GetMouseButtonDown(0))
        {
            ClickToCell();
        }
        else if (Input.GetMouseButtonDown(1))
        {
            ClickToFlag();
        }
    }
    private void ClickToCell()
    {
        RaycastHit hit;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out hit))
        {
            Cell currentBox = hit.collider.gameObject.GetComponent<Cell>();
            if (currentBox.IsVisible == false && !currentBox.HasBomb)
            {
                foreach (var pos in _gameplayManager.GetNoBombsCells(_gridManager.Grid, currentBox.PosGridX, currentBox.PosGridY))
                {
                    _gridManager.ChangeCellToVisible(_gridManager.Grid[pos.x, pos.y]);
                    int nbBomb = _gameplayManager.LookNumberOfBombNearby(_gridManager.Grid[pos.x, pos.y]);
                    if (nbBomb > 0)
                    {
                        _gridManager.DisplayNumberBombNearby(_gridManager.Grid[pos.x, pos.y], nbBomb);
                    }
                }
                bool completeGrid = _gridManager.IsThereOnlyBombCells();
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
            Cell currentBox = hit.collider.gameObject.GetComponent<Cell>();
            if (currentBox.IsVisible == false && _gridManager.FlagGrid[currentBox.PosGridX, currentBox.PosGridY] == null)
            {
                _gridManager.PutFlagOnCell(currentBox);
            }
            else if (currentBox.IsVisible == false && _gridManager.FlagGrid[currentBox.PosGridX, currentBox.PosGridY] != null)
                _gridManager.RemoveFlagOnCell(currentBox);
        }
    }
    #endregion

    

}
