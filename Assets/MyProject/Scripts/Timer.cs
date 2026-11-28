using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Timer : MonoBehaviour
{
    [SerializeField] private TimerView _view;

    [SerializeField] private float _startTime = 30f; // Исходя из подсчётов в скрипте-блокноте,а так же время на раздумья будет оптимально это время.

    [SerializeField] private float _countdownInterval = 0.1f;

    [SerializeField] private UnityEvent _timerFinished;

    private Coroutine _coroutine;

    public bool IsTimerRunning => _coroutine != null;

    public void Stop()
    {
        StopCoroutineIfActive();
    }

    public void Restart()
    {
        StopCoroutineIfActive();
        StartNewCoroutine();
    }

    private void StopCoroutineIfActive()
    {
        if (IsTimerRunning)
        {
            StopCoroutine(_coroutine);
            _coroutine = null;
        }
    }

    private void StartNewCoroutine()
    {
        _coroutine = StartCoroutine(CountdownTime(_startTime, _countdownInterval));
    }

    private IEnumerator CountdownTime(float startTime, float countdownInterval)
    {
        float remainingTime = startTime;
        DisplayTime(startTime, remainingTime);
        WaitForSeconds waitInterval = new WaitForSeconds(countdownInterval);

        do
        {
            yield return waitInterval;
            remainingTime -= countdownInterval;
            remainingTime = Mathf.Max(remainingTime, 0f);
            DisplayTime(startTime, remainingTime);
        }
        while (remainingTime > 0);
        _coroutine = null;
        _timerFinished.Invoke();
    }

    private void DisplayTime(float startTime, float remainingTime)
    {
        _view.Display(startTime, remainingTime);
    }
}
