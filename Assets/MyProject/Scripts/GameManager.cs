using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject _playScreen;
    [SerializeField] private GameObject _menuScreen;
    [SerializeField] private GameObject _winScreen;
    [SerializeField] private GameObject _defeatScreen;
    [SerializeField] private LockLogic _lockLogic;
    [SerializeField] private Timer _timer;

    private void Start()
    {
       SwitchToMenuScreen();
    }
    public void OnGameStart()
    {
        SwitchToPlayScreen();
        _lockLogic.Reset();
        _timer.Restart();
    }
    public void OnMainMenu()
    {
        SwitchToMenuScreen();
        _timer.Stop();
    }
    public void OnLockOpened()
    {
        SwitchToWinScreen();
        _timer.Stop();
    }
    public void OnTimeOut()
    {
        SwitchToDefeatScreen();
    }
    private void SwitchToMenuScreen()
    {
        _menuScreen.SetActive(true);
        _playScreen.SetActive(false);
        _winScreen.SetActive(false);
        _defeatScreen.SetActive(false);
    }
    private void SwitchToPlayScreen()
    {
        _menuScreen.SetActive(false);
        _playScreen.SetActive(true);
        _winScreen.SetActive(false);
        _defeatScreen.SetActive(false);
    }
    private void SwitchToWinScreen()
    {
        _menuScreen.SetActive(false);
        _playScreen.SetActive(false);
        _winScreen.SetActive(true);
        _defeatScreen.SetActive(false);
    }
    private void SwitchToDefeatScreen()
    {
        _menuScreen.SetActive(false);
        _playScreen.SetActive(false);
        _winScreen.SetActive(false);
        _defeatScreen.SetActive(true);
    }
}
