using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SellZone : MonoBehaviour
{
    public int moneyMultiplier = 10; // Цена за единицу
    public TMP_Text myTMPText; // Для TMPro компонентов
    public int _Money = 0;

    private void OnTriggerEnter(Collider other)
    {
        // Проверяем, является ли объект продаваемым (есть скрипт ItemComponent)
        if (other.CompareTag("PickUp"))
        {
            // Логика продажи: добавить валюту
            Debug.Log("Объект продан: " + other.name);


            // Здесь добавьте вызов вашего менеджера валюты:
            // GameManager.instance.AddMoney(moneyMultiplier);

            // Удаляем объект
            Destroy(other.gameObject);

            _Money = _Money + moneyMultiplier;


            PlusMoney();
        }
    }

    void PlusMoney()
    {
        myTMPText.text = _Money.ToString();
    }

}
