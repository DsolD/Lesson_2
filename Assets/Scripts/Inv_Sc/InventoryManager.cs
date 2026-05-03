using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{// Главный скрипт, вешать на систему инвентаря
    public static InventoryManager Instance;
    public Transform playerTransform; // Ссылка на позицию игрока
    public List<Inv_Sc_Obj> items = new List<Inv_Sc_Obj>();
    public int space = 9;

    // СОБЫТИЕ: на него подпишется скрипт интерфейса
    public System.Action onInventoryChanged;

    void Awake() => Instance = this;

    public bool Add(Inv_Sc_Obj item)
    {
        if (items.Count >= space) return false;

        items.Add(item);
        Debug.Log("Предмет добавлен: " + item.itemName);

        // Вызываем обновление UI
        onInventoryChanged?.Invoke();
        return true;
    }

    public void Remove(Inv_Sc_Obj item)
    {
        items.Remove(item);
        onInventoryChanged?.Invoke();
    }
    public void Drop(Inv_Sc_Obj item)
    {
        if (item.prefab != null)
        {
            Debug.Log("Выброс на пол пути");
            // Вычисляем позицию перед игроком
            Vector3 dropPosition = playerTransform.position + playerTransform.forward * 1.5f + Vector3.up;

            // Создаем объект в мире
            GameObject droppedItem = Instantiate(item.prefab, dropPosition, Quaternion.identity);

            // Если на префабе нет скрипта ItemPickup, можно добавить его динамически
            if (!droppedItem.TryGetComponent<Inv_Pick_Obj>(out var pickup))
            {
                Debug.Log("Автозамена");
                pickup = droppedItem.AddComponent<Inv_Pick_Obj>();
                pickup.item = item;
            }
        }

        Remove(item); // Удаляем из списка
        Debug.Log($"Предмет {item.itemName} выброшен");
    }
}
