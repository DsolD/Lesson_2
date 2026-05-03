using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Move_Side : MonoBehaviour
{

    public RectTransform rectTransform; // Элемент, который скрываем
    public Vector2 hiddenPosition;    // Конечная позиция (напр., 0, -1000)
    public Vector2 shownPosition;     // Начальная позиция (напр., 0, 0)
    public float duration = 0.5f;     // Длительность анимации

    private bool isHidden = false;


    public void Awake()
    {
        TogglePanel();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            TogglePanel();
        } 
    }

    // Метод вызывается при нажатии на кнопку
    public void TogglePanel()
    {
        if (isHidden)
        {
            StartCoroutine(MovePanel(shownPosition));
        }
        else
        {
            StartCoroutine(MovePanel(hiddenPosition));
        }
        isHidden = !isHidden;
    }

    private IEnumerator MovePanel(Vector2 targetPosition)
    {
        float time = 0;
        Vector2 startPos = rectTransform.anchoredPosition;

        while (time < duration)
        {
            rectTransform.anchoredPosition = Vector2.Lerp(startPos, targetPosition, time / duration);
            time += Time.deltaTime;
            yield return null;
        }

        rectTransform.anchoredPosition = targetPosition; // Установка точной позиции
    }
}
