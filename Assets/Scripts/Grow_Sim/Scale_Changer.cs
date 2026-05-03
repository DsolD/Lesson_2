using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scale_Changer : MonoBehaviour
{
    [SerializeField] private Vector3 targetScale = new Vector3(2f, 2f, 2f); // Конечный размер
    [SerializeField] private float duration = 5f; // Время увеличения в секундах

    private Vector3 startScale;
    private float timer = 0f;
    private bool isScaling = false;

    void Start()
    {
        startScale = transform.localScale;
        // Начинаем увеличение через 2 секунды (пример)
        Invoke("StartScaling", 2f);
    }

    void StartScaling()
    {
        isScaling = true;
    }

    void Update()
    {
        if (isScaling && timer < duration)
        {
            timer += Time.deltaTime;
            // Плавное увеличение (интерполяция)
            transform.localScale = Vector3.Lerp(startScale, targetScale, timer / duration);
        }
    }
}
