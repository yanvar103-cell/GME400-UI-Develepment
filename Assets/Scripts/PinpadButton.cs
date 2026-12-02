using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PinpadButton : MonoBehaviour
{
    [SerializeField] private int _buttonValue; //set in inspector for each number
    [SerializeField] private PinNumber _pinNumber; //reference to PinNumber class
    
    public void DisplayButtonValue()
    {
        _pinNumber.AddDigit(_buttonValue.ToString());
    }
}
