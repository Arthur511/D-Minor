using UnityEngine;

public class Box : MonoBehaviour
{

    int _posGridX, _posGridY;
    public int PosGridX => _posGridX;
    public int PosGridY => _posGridY;


    bool _isVisible = false;
    public bool IsVisible => _isVisible;
    bool _hasBomb = false;
    public bool HasBomb => _hasBomb;

    #region SETTERS
    public void SetPositionXInGrid(int x)
    {
        _posGridX = x;
    }
    public void SetPositionYInGrid(int y)
    {
        _posGridY = y;
    }
    public void SetIsVisible(bool value)
    {
        _isVisible = value;
    }
    public void SetBomb(bool value)
    {
        _hasBomb = value;
    }
    #endregion
}
