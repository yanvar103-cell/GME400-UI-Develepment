using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIGameManager : MonoBehaviour
{
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private int _score;
    [SerializeField] private GameObject[] _items;
    private GameObject _grid;

    private void Start()
    {
        _score = 0;
        _scoreText.text = _score.ToString();
        
        _grid = GameObject.Find("GridLayoutGr");
        if (_grid == null) Debug.Log("Grid is null!");

        for(int i = 0; i < 15; i++)
        {
            GameObject item = Instantiate(_items[Random.Range(0, 3)], transform.position, Quaternion.identity);
            item.transform.SetParent(_grid.transform);
        }
    }

    public void ScoreTotal(int value)
    {
        _score += value;
        _scoreText.text = _score.ToString();
    }
}
