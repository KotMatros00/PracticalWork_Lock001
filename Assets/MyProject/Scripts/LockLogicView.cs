using UnityEngine;
using TMPro;

public class LockView : MonoBehaviour
{
    [SerializeField] private TMP_Text _firstDiskText;
    [SerializeField] private TMP_Text _secondDiskText;
    [SerializeField] private TMP_Text _thirdDiskText;

    public void Display(int first, int second, int third)
    {
        _firstDiskText.text = first.ToString();
        _secondDiskText.text = second.ToString();
        _thirdDiskText.text = third.ToString();
    }
}
