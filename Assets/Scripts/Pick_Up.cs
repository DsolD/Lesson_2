using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pick_Up : MonoBehaviour
{
    public Transform holdPoint; // Точка перед игроком
    public float pickupDistance = 3f; // Дистанция подбора
    private GameObject heldObject; // Поднятый объект
    private Rigidbody heldObjectRB;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E)) // Клавиша взаимодействия
        {
            if (heldObject == null) // Если руки пусты - подбираем
            {
                TryPickupObject();
            }
            else // Если держим - бросаем
            {
                DropObject();
            }
        }

        if (heldObject != null)
        {
            MoveObject(); // Держим объект перед собой
        }
    }

    void TryPickupObject()
    {
        RaycastHit hit;
        // Пускаем луч из центра камеры
        if (Physics.Raycast(transform.position, transform.forward, out hit, pickupDistance))
        {
            if (hit.collider.CompareTag("PickUp"))
            {
                PickUpObject(hit.transform.gameObject);
            }
        }
    }

    void PickUpObject(GameObject obj)
    {
        heldObject = obj;
        heldObjectRB = obj.GetComponent<Rigidbody>();
        if (heldObjectRB != null)
        {
            heldObjectRB.isKinematic = true; // Отключаем физику, чтобы не дергался
            heldObjectRB.useGravity = false;
        }
        heldObject.transform.position = holdPoint.position;
        heldObject.transform.parent = holdPoint; // Привязываем к камере
    }

    void MoveObject()
    {
        // Плавное перемещение в точку удержания (можно упростить)
        heldObject.transform.position = holdPoint.position;
    }

    void DropObject()
    {
        if (heldObjectRB != null)
        {
            heldObjectRB.isKinematic = false;
            heldObjectRB.useGravity = true;
        }
        heldObject.transform.parent = null; // Отвязываем
        heldObject = null;
    }
}
