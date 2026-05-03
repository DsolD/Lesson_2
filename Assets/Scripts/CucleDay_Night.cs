using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CucleDay_Night : MonoBehaviour
{
    [Header("Настройки времени")]
    public float secondsInFullDay = 120f; // Длительность полного цикла в секундах
    [Range(0, 1)] public float currentTime = 0.5f; // 0 - полночь, 0.5 - полдень

    [Header("Свет")]
    public Transform sun; // Направленный свет (Directional Light)

    private float _timeMultiplier = 1f;

    void Update()
    {
        // Рассчитываем скорость вращения
        currentTime += Time.deltaTime / secondsInFullDay;
        if (currentTime >= 1) currentTime = 0; // Сброс цикла

        // Вращаем солнце (вокруг оси X)
        // 0.5 - полдень, 0 - полночь. Добавим -90, чтобы 12:00 было в зените.
        float sunRotation = Mathf.Lerp(-90, 270, currentTime);
        sun.rotation = Quaternion.Euler(sunRotation, -30f, 0f);
    }
}
