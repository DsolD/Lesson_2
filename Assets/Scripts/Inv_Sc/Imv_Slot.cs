using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Imv_Slot : MonoBehaviour
{// Вешать на слоты в инвентаре
    public Inv_Sc_Obj currentItem;
    public Image iconDisplay; // Перетащите сюда Image из инспектора

    public void UpdateSlot(Inv_Sc_Obj item)
    {
        if (item != null && item.icon != null)
        {
            currentItem = (Inv_Sc_Obj)item;
            iconDisplay.sprite = item.icon;
            iconDisplay.enabled = true; // Показываем картинку
        }
        else
        {
            iconDisplay.enabled = false; // Прячем, если пусто
        }
    }
    // Вызывается при нажатии на кнопку "Выбросить" в UI
    public void OnDropButton()
    {
        Debug.Log("Абоба");
        if (currentItem != null)
        {
            InventoryManager.Instance.Drop(currentItem);
            ClearSlot(); // Логика очистки визуального слота
            Debug.Log("Бибоба");
        }
    }

    void ClearSlot()
    {
        currentItem = null;
        // Здесь также код для скрытия иконки
    }
}
