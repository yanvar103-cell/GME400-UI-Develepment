using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIGameManager : MonoBehaviour
{
    [SerializeField] private Item[] _items;

    void Start()
    {
        int _item1 = _items[0].GetValue();
        int _item2 = _items[1].GetValue();
        int _item3 = _items[2].GetValue();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ScoreTotal()
    {
        
    }
}
