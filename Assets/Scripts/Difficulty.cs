using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Difficulty : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown _dropdown;
    [SerializeField] private TMP_Text _debugText;

    private void Start()
    {
        _debugText.text = "Choose the difficulty";
    }

    public void ChangeDifficulty()
    {
        if (_dropdown.value == 0)
            _debugText.text = $"My difficulty level is {_dropdown.options[0].text}";

        if (_dropdown.value == 1)
            _debugText.text = $"My difficulty level is {_dropdown.options[1].text}";

        if (_dropdown.value == 2)
        {
            _debugText.text = $"My difficulty level is {_dropdown.options[2].text}";
            PlayerPrefs.SetInt("Difficulty", 2); //So in real projects it can set these type of options below
            //damage x output
            //health x output
            //EnemySpeed x output
        }
    }
}
