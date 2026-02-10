using System;
using Unity.Mathematics;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public int SizeGrid => _sizeGrid;
    public Cell[,] Grid => _grid;
    public GameObject[,] FlagGrid => _flagGrid;

    [Range(8f, 10f)]
    [SerializeField] int _sizeGrid;
    [SerializeField] float _sizeCells;
    [SerializeField] GameObject _invisibleBoxPrefab;
    [SerializeField] GameObject _visibleBoxPrefab;
    [SerializeField] GameObject _flagPrefab;
    [SerializeField] GameObject _numberPrefab;
    [SerializeField] Sprite[] _numbers;
    [SerializeField] Transform _gridContainer;
    [SerializeField] Transform _flagContainer;
    [SerializeField] Transform _numbersContainer;

    Cell[,] _grid;
    GameObject[,] _flagGrid;

    private void Awake()
    {
        _grid = new Cell[_sizeGrid, _sizeGrid];
        _flagGrid = new GameObject[_sizeGrid, _sizeGrid];
    }

    void Start()
    {
        CreateGrid();
    }

    private void CreateGrid()
    {
        for (int i = 0; i < _sizeGrid; i++)
        {
            for (int j = 0; j < _sizeGrid; j++)
            {
                GameObject box = Instantiate(_invisibleBoxPrefab, _gridContainer);
                box.transform.localPosition = new Vector3(i * (_sizeCells / 100), j * (_sizeCells / 100), box.transform.localPosition.z);
                box.GetComponent<Cell>().PosGridX = i;
                box.GetComponent<Cell>().PosGridY = j;
                _grid[i, j] = box.GetComponent<Cell>();
                PlaceBombOnCell(_grid[i, j]);
            }
        }
    }

    public void ChangeCellToVisible(Cell currentBox)
    {
        int posX = currentBox.PosGridX;
        int posY = currentBox.PosGridY;
        Vector3 position = currentBox.gameObject.transform.position;
        Destroy(currentBox.gameObject);
        _grid[posX, posY] = null;
        RemoveFlagOnCell(currentBox);

        GameObject box = Instantiate(_visibleBoxPrefab, _gridContainer);
        box.transform.localPosition = position;
        box.GetComponent<Cell>().PosGridX = posX;
        box.GetComponent<Cell>().PosGridY = posY;
        box.GetComponent<Cell>().IsVisible = true;
        _grid[posX, posY] = box.GetComponent<Cell>();
    }

    private void PlaceBombOnCell(Cell currentBox)
    {
        int rand = UnityEngine.Random.Range(0, 101);
        if (rand > 90)
            currentBox.HasBomb = true;
    }

    #region FLAG
    public void PutFlagOnCell(Cell currentBox)
    {
        GameObject flag = Instantiate(_flagPrefab, currentBox.gameObject.transform.position + new Vector3(0, 0, -0.05f), Quaternion.identity, _flagContainer);
        _flagGrid[currentBox.PosGridX, currentBox.PosGridY] = flag;
    }
    public void RemoveFlagOnCell(Cell currentBox)
    {
        int posX = currentBox.PosGridX;
        int posY = currentBox.PosGridY;
        Destroy(_flagGrid[posX, posY]);
        _flagGrid[posX, posY] = null;
    }
    #endregion


    public void DisplayNumberBombNearby(Cell currentBox, int nbB)
    {
        GameObject number = Instantiate(_numberPrefab, currentBox.gameObject.transform.position + new Vector3(0, 0, -0.1f), Quaternion.identity, _numbersContainer);
        number.GetComponent<SpriteRenderer>().sprite = _numbers[nbB];
    }

    public bool IsThereOnlyBombCells()
    {
        foreach (Cell box in _grid)
        {
            if (!box.IsVisible && !box.HasBomb)
            {
                return false;
            }
        }
        return true;
    }


}
