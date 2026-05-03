using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inv_Pick_Obj : MonoBehaviour
{
    //Вешать на предметы, что хотите подобрать
    public Inv_Sc_Obj item; // Ссылка на данные ScriptableObject

    private void OnTriggerEnter(Collider other) // Вот тут переделать систему подбора предмета 
    {
            Debug.Log("Взял предмет");
            Pickup();

    }

    void Pickup()
    {
        Debug.Log("Подбор отработал");
        bool wasPickedUp = InventoryManager.Instance.Add(item);
        if (wasPickedUp) Destroy(gameObject); // Удаляем из мира после подбора
    }
}
