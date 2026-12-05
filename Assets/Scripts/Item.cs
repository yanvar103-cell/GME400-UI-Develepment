using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Item : MonoBehaviour
{
    [SerializeField] private int _value;
    [SerializeField] private UIGameManager _manager;
    [SerializeField] private Image _cover;

    private void Start()
    {
        _manager = GameObject.Find("Manager").GetComponent<UIGameManager>();
        if (_manager == null) Debug.Log("Manager is null!");
    }

    public void RevealCover()
    {
        _cover.gameObject.SetActive(false);
        _manager.ScoreTotal(_value);
    }
}
