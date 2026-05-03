using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerManager : MonoBehaviour
{
    [Header("Запуск шарика")]
     public Rigidbody Test;
    // Синглтон для удобного доступа из других скриптов
    public static TriggerManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    // Централизованный метод для обработки событий
    public void OnPlayerEnterTrigger(string triggerTag)
    {
        switch (triggerTag)
        {
            case "Test":
                Test.AddForce(Vector3.up * 100, ForceMode.Force);
                break;
            case "Aboba":
                Test.AddForce(Vector3.up * 100, ForceMode.Force);
                break;
            case "Finish":
                Debug.Log("Уровень завершен!");
                break;
            default:
                Debug.Log("Активирован неизвестный триггер: " + triggerTag);
                break;
        }
    }
}