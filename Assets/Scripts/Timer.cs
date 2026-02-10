using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public List<Sprite> DigitalNumber => _digitalNumber;

    [SerializeField] List<Sprite> _digitalNumber;
    [SerializeField] GameObject _unitGameObject;
    [SerializeField] GameObject _dozenGameObject;
    [SerializeField] GameObject _centuryGameObject;

    float value;
    int lastValue;

    void Start()
    {
        value = 0;
    }

    // Update is called once per frame
    void Update()
    {
        value += Time.deltaTime;
    }

    private void FixedUpdate()
    {
        if ((int)value != lastValue)
        {
            refreshDisplay();
            lastValue = (int)value;
        }
    }

    private void refreshDisplay()
    {
        int currentTime = (int)value;
        int centuries = (int)value / 100;
        int dozens = (currentTime - centuries) / 10;
        int units = currentTime - (centuries * 100 + dozens * 10);

        _unitGameObject.GetComponent<SpriteRenderer>().sprite = _digitalNumber[units];
        _dozenGameObject.GetComponent<SpriteRenderer>().sprite = _digitalNumber[dozens];
        _centuryGameObject.GetComponent<SpriteRenderer>().sprite = _digitalNumber[centuries];

    }

}
