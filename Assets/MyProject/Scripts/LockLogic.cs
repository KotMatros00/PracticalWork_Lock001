using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;

public class LockLogic : MonoBehaviour
{
    [SerializeField] private LockView _view;
    [SerializeField] private UnityEvent _lockOpened;
    private int _firstDisk;
    private int _secondDisk;
    private int _thirdDisk;

    private const int TargetValue = 5;
   
    public void OnFirstButtonClick() { ChangeDisks(+1, -1, +2); }
    public void OnSecondButtonClick() { ChangeDisks(+1, 0, +2); }
    public void OnThirdButtonClick() { ChangeDisks(0, +1, -1); }

    private void ChangeDisks(int d1, int d2, int d3)
    {
        _firstDisk = (_firstDisk + d1 + 10) % 10;
        _secondDisk = (_secondDisk + d2 + 10) % 10;
        _thirdDisk = (_thirdDisk + d3 + 10) % 10;

        _view.Display(_firstDisk, _secondDisk, _thirdDisk);
        CheckWin();
    }

    private void CheckWin()
    {
        if(_firstDisk == TargetValue && _secondDisk == TargetValue && _thirdDisk == TargetValue)
        {
            _lockOpened.Invoke();
        }
        
    }

    public void Reset()
    {
        _firstDisk = 0;
        _secondDisk = 0;
        _thirdDisk = 0;

        _view.Display(_firstDisk, _secondDisk, _thirdDisk);
    }
}