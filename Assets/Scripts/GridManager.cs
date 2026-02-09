using System;
using Unity.Mathematics;
using UnityEngine;

public class GridManager : MonoBehaviour
{

    [Range(8f, 10f)]
    [SerializeField] int _sizeGrid;
    public int SizeGrid => _sizeGrid;
    [SerializeField] GameObject _invisibleBoxPrefab;
    [SerializeField] GameObject _visibleBoxPrefab;
    [SerializeField] GameObject _flagPrefab;
    [SerializeField] GameObject _numberPrefab;

    [SerializeField] Sprite[] _numbers;


    Box[,] _grid;
    public Box[,] Grid => _grid;
    GameObject[,] _flagGrid;
    public GameObject[,] FlagGrid => _flagGrid;
    [SerializeField] Transform _gridContainer;


    void Start()
    {
        _grid = new Box[_sizeGrid, _sizeGrid];
        _flagGrid = new GameObject[_sizeGrid, _sizeGrid];

        CreateGrid();
    }

    private void CreateGrid()
    {
        for (int i = 0; i < _sizeGrid; i++)
        {
            for (int j = 0; j < _sizeGrid; j++)
            {
                GameObject box = Instantiate(_invisibleBoxPrefab, _gridContainer);
                box.transform.localPosition = new Vector3(i * box.transform.localPosition.x * 2, j * box.transform.localPosition.x * 2, box.transform.localPosition.z);
                box.GetComponent<Box>().SetPositionXInGrid(i);
                box.GetComponent<Box>().SetPositionYInGrid(j);
                _grid[i, j] = box.GetComponent<Box>();
                PlaceBombOnBox(_grid[i, j]);
            }
        }
    }

    public void ChangeBoxToVisible(Box currentBox)
    {
        int posX = currentBox.PosGridX;
        int posY = currentBox.PosGridY;
        Vector3 position = currentBox.gameObject.transform.position;
        Destroy(currentBox.gameObject);
        _grid[posX, posY] = null;
        RemoveFlagOnBox(currentBox);

        GameObject box = Instantiate(_visibleBoxPrefab, _gridContainer);
        box.transform.localPosition = position;
        box.GetComponent<Box>().SetPositionXInGrid(posX);
        box.GetComponent<Box>().SetPositionYInGrid(posY);
        box.GetComponent<Box>().SetIsVisible(true);
        _grid[posX, posY] = box.GetComponent<Box>();
    }

    private void PlaceBombOnBox(Box currentBox)
    {
        int rand = UnityEngine.Random.Range(0, 101);
        if (rand > 90)
            currentBox.SetBomb(true);
    }

    #region FLAG
    public void PutFlagOnBox(Box currentBox)
    {
        GameObject flag = Instantiate(_flagPrefab, currentBox.gameObject.transform.position, Quaternion.identity);
        _flagGrid[currentBox.PosGridX, currentBox.PosGridY] = flag;
    }
    public void RemoveFlagOnBox(Box currentBox)
    {
        int posX = currentBox.PosGridX;
        int posY = currentBox.PosGridY;
        Destroy(_flagGrid[posX, posY]);
        _flagGrid[posX, posY] = null;
    }
    #endregion


    public void DisplayNumberBombNearby(Box currentBox, int nbB)
    {
        GameObject number = Instantiate(_numberPrefab, currentBox.gameObject.transform.position, Quaternion.identity);
        number.GetComponent<SpriteRenderer>().sprite = _numbers[nbB];
    }

    public bool IsThereOnlyBombBoxes()
    {
        foreach (Box box in _grid)
        {
            if (!box.IsVisible && !box.HasBomb)
            {
                return false;
            }
        }
        return true;
    }


}
