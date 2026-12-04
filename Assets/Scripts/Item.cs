using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Item : MonoBehaviour
{
    [SerializeField] private int _value;
    //[SerializeField] private UIGameManager _manager;
    [SerializeField] private Image _cover;

   public int GetValue()
    {
        _cover.gameObject.SetActive(false);
        return _value;
    }
}
