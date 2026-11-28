using UnityEngine;

public class Minimum : MonoBehaviour
{
    // Данный скрипт является лишь блокнотом для подсчета минимальных шагов и понимая сколько времени будет оптимально указать для таймера.

    void Start()
    {
        int min = 1000;            // копилка-минимум

        for (int x = 0; x <= 10; x++)
        {
            for (int y = 0; y <= 10; y++)
            {
                for (int z = 0; z <= 10; z++)
                {
                    int d1 = (x * 1 + y * 1 + z * 0 + 10) % 10;
                    int d2 = (x * (-1) + y * 0 + z * 1 + 10) % 10;
                    int d3 = (x * 2 + y * 2 + z * (-1) + 10) % 10;

                    if (d1 == 5 && d2 == 5 && d3 == 5)
                    {
                        int total = x + y + z;
                        if (total < min)
                        {
                            min = total;
                            Debug.Log("Нашёл: " + x + ", " + y + ", " + z + " = " + total);
                        }
                    }
                }
            }
        }
        Debug.Log("Минимум нажатий: " + min);
    }


}
