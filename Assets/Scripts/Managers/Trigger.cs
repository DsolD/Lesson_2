using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Trigger : MonoBehaviour
{
    // Ссылка на коллайдер (можно оставить пустой, если скрипт на том же объекте)
    public BoxCollider boxCollider;

    // Переменные для изменения размера через инспектор
    public Vector3 newSize = new Vector3(2f, 2f, 2f);
    public Vector3 newCenter = Vector3.zero;
    private void OnTriggerEnter(Collider other)
    {
        // Проверяем, что вошел именно игрок
        if (other.CompareTag("Player"))
        {
            // Передаем управление менеджеру, указывая тег самого триггера
            TriggerManager.Instance.OnPlayerEnterTrigger(gameObject.tag);
        }
    }

    void Start()
    {
        // Если ссылка не задана, берем компонент с объекта
        if (boxCollider == null)
            boxCollider = GetComponent<BoxCollider>();
    }

    // Метод вызывается при изменении значений в инспекторе
    void OnValidate()
    {
        if (boxCollider != null)
        {
            boxCollider.size = newSize;
            boxCollider.center = newCenter;
        }
    }
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, newSize);
        string objectTag = gameObject.tag;

        // Рисуем текстовую метку над объектом
        GUIStyle style = new GUIStyle();
        style.normal.textColor = Color.green;
        style.fontSize = 14;
        style.fontStyle = FontStyle.Bold;

    


    }


}
