using UnityEngine;

public class Cell : MonoBehaviour
{

    public int PosGridX
    {
        get => _posGridX;
        set => _posGridX = value;
    }
    public int PosGridY
    {
        get => _posGridY;
        set => _posGridY = value;
    }
    public bool IsVisible
    {
        get => _isVisible;
        set => _isVisible = value;
    }
    public bool HasBomb
    {
        get => _hasBomb;
        set => _hasBomb = value;
    }

    bool _isVisible = false;
    int _posGridX, _posGridY;
    bool _hasBomb = false;
}
