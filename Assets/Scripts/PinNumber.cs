using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Web;

public class PinNumber : MonoBehaviour
{
    [SerializeField] private TMP_Text _displayText;
    private string _pinCode = "1212";
    private string _insertedPIN;

    void Start()
    {
        _displayText.text = "Insert PIN...";
    }

    public void AddDigit(string number)
    {
        _displayText.text = "";
        _insertedPIN += number;
        _displayText.text = _insertedPIN;
    }

    public void Submit()
    {
        if(_insertedPIN == _pinCode)
        {
            _displayText.text = "PIN accepted!";
            _insertedPIN = null;
        }
        else
        {
            _displayText.text = "Incorrect PIN!";
            _insertedPIN = null;
        }
    }

    public void Clear()
    {
        _displayText.text = "";
        _insertedPIN = null;
    }
}
