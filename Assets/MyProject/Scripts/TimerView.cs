using TMPro;
using UnityEngine;

public class TimerView : MonoBehaviour
{
    [SerializeField] private TMP_Text _timeText;

    public void Display(float startTime, float remainingTime)
    {
       _timeText.text = Mathf.CeilToInt(remainingTime).ToString();
    }
}
