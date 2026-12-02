using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject _ballPrefab;
    [SerializeField] private Transform _spawnPoint;
    private bool _isSpawning = true;
    [SerializeField] private GameObject _settingsMenu;
    private bool _showMenu = false;

    [SerializeField] private AudioMixer _audioMixer;
    [SerializeField] private Slider _soundSlider;

    [SerializeField] Image _blackOverlay;
    [SerializeField] private Slider _brightnessSlider;

    void Start()
    {
        ShowHideMenu(); //check the settingsMenu at start
        StartCoroutine(SpawnBall()); //run the game activity
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            PausePlayGame();
        }
    }

    public void AdjustVolume()
    {
        _audioMixer.SetFloat("BackgroundMusicVolume", _soundSlider.value);
    }

    public void AdjustBrightness()
    {
        var tempColor = _blackOverlay.color; //get the color
        tempColor.a = 1f - _brightnessSlider.value; //set it's alpha
        _blackOverlay.color = tempColor; //set the overlay color
    }

    public void PausePlayGame()
    {
        _showMenu = !_showMenu; //reverse it
        if(_showMenu == true)
        {
            Time.timeScale = 0; //set the game speed to 0(pause it)
            ShowHideMenu(); //set it after timeScale, so pause will not affect your settingMenu
        }

        if(_showMenu == false)
        {
            Time.timeScale = 1; //back to normal game speed(resume the game)
            ShowHideMenu();
        }
    }
    
    public void ShowHideMenu()
    {
        if (_showMenu == true)
            _settingsMenu.SetActive(true);
        else
            _settingsMenu.SetActive(false);
    }

    IEnumerator SpawnBall()
    {
        while(_isSpawning == true)
        {
            GameObject _ball = Instantiate(_ballPrefab, _spawnPoint.position, _spawnPoint.rotation);
            yield return new WaitForSeconds(1f);
            Destroy(_ball, 2f);
        }
    }
}
