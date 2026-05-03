using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inv_UI : MonoBehaviour
{//Вешать на объект, в котором у вас сам инвентарь (Ячейки)
    private Imv_Slot[] slots;

    void Start()
    {
        // Находим все слоты внутри сетки
        slots = GetComponentsInChildren<Imv_Slot>();

        // Подписываемся на событие из менеджера
        InventoryManager.Instance.onInventoryChanged += RefreshVisuals;

        RefreshVisuals(); // Начальное обновление
    }

    void RefreshVisuals()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            // Если в списке есть предмет для этого индекса слота
            if (i < InventoryManager.Instance.items.Count)
            {
                slots[i].UpdateSlot(InventoryManager.Instance.items[i]);
            }
            else
            {
                slots[i].UpdateSlot(null); // Очищаем лишние слоты
            }
        }
    }
}
