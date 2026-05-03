using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
public class Inv_Sc_Obj : ScriptableObject
{// Просто должен быть гдето в папках
    public string itemName = "New Item";
    public Sprite icon = null;
    public bool isStackable = false;
    public GameObject prefab; // Модель предмета для спавна в мире
}
