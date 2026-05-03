using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hoe_Interact : MonoBehaviour
{
    // Префаб, который появится при ударе
    public GameObject objectToSpawn;
    public int _Times = 10;
    public int i = 0;

    public void Hoe_Collis() 
    {
        i++;
    }


    // Метод срабатывает при начале столкновения
    private void OnCollisionEnter(Collision collision)
    {
        
            // Получаем точку первого контакта

        if (collision.gameObject.CompareTag("garden")) 
        {
            Hoe_Collis();
            ContactPoint contact = collision.contacts[0];

            if (i >= _Times)
            {
                i = 0;
                 // Создаем объект в точке удара с поворотом по умолчанию
                 Instantiate(objectToSpawn, contact.point, Quaternion.identity);
            }
          
        }

        
    }
}
